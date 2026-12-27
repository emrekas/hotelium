#!/usr/bin/env python3
"""Build a compact, graph-linked lookup layer from raw Swagger 2 / OpenAPI 3 specs.

    python tools/build_api_docs.py [--specs specs] [--out docs/api]

Reads  ./specs/*.{json,yaml,yml}   (read-only; one file per service)
Writes ./docs/api/index.md, errors.md, graph.json, ops/<svc>/<opId>.md, schemas/<svc>/<Name>.md

Stdlib only (PyYAML is used for .yaml/.yml specs if it is installed).
Deterministic: all output is sorted, no timestamps.
The CLI (tools/spec) imports this module for `--depth` re-rendering.
"""
import argparse
import collections
import json
import os
import re
import shutil
import sys
from pathlib import Path

HTTP_METHODS = ["get", "put", "post", "delete", "patch", "head", "options"]
METHOD_RANK = {m: i for i, m in enumerate(HTTP_METHODS)}
DESTRUCTIVE_ACTIONS = {"cancel", "archive", "reset", "suspend", "delete", "void", "revoke", "purge"}
OP_DEPTH = 1          # default expansion depth in op files
SCHEMA_DEPTH = 1      # default expansion depth in schema files
HUB_SCHEMA_USERS = 15  # schemas used by more ops than this are not listed under "also used by"
STANDARD_ERROR_MIN = 10  # (code, text, schema) seen on >= this many ops counts as boilerplate
INT_MAXES = {2147483647, -2147483648, 9223372036854775807}

# ----------------------------------------------------------------------------- helpers


def safe_name(s):
    """File-system safe name; deterministic. `A[B,C]` -> `A_B_C`, `X$count` -> `X_count`."""
    s = re.sub(r"[\[\],$]+", "_", s)
    s = re.sub(r"[^A-Za-z0-9_.-]", "_", s)
    s = re.sub(r"_+", "_", s).strip("_")
    return s or "_"


def camel_words(s):
    return re.findall(r"[A-Z]+(?![a-z])|[A-Z]?[a-z]+|\d+", s)


def est_tokens(text):
    return (len(text) + 3) // 4


def one_line(text, n=160):
    """HTML-free single-line description. Keeps all text except the repeated ISO8601 boilerplate."""
    if not text:
        return ""
    segs = [x for x in re.split(r"<br\s*/?>", str(text)) if x.strip() and "ISO8601" not in x]
    t = " ".join(segs)
    t = re.sub(r"<[^>]+>", "", t)
    t = " ".join(t.split())
    if len(t) > n:
        t = t[: n - 1].rstrip() + "…"
    return t


AUTH_SENTENCE = re.compile(r"^\s*(You (must|need)|For fine-grained clients)", re.I)


def op_description(text, cap=3000):
    """Operation description without the auth boilerplate; newlines (bullet lists) kept."""
    if not text:
        return ""
    parts = re.split(r"<br\s*/?>", str(text))
    keep = [p for p in parts if p.strip() and not AUTH_SENTENCE.match(p)]
    t = "\n".join(p.strip() for p in keep)
    t = re.sub(r"<[^>]+>", "", t)
    t = "\n".join(" ".join(line.split()) for line in t.splitlines() if line.strip())
    if len(t) > cap:
        t = t[: cap - 1].rstrip() + "…"
    return t


def cap_list(items, n):
    items = list(items)
    if len(items) <= n:
        return ", ".join(items)
    return ", ".join(items[:n]) + f", +{len(items) - n} more"


# ----------------------------------------------------------------------------- entities (data-flow matching)

SCHEMA_PREFIXES = ("Embedded", "Slim", "Available", "Create", "Replace", "Simple", "Bulk")
SCHEMA_SUFFIXES = ("CreatedModel", "ItemModel", "ListModel", "ResponseModel", "RequestModel",
                   "Model", "Response", "Request", "Dto")
ENTITY_STOP = {"", "v1", "v2", "current", "type", "types", "id", "ids"}


def sing(w):
    if w.endswith("ies") and len(w) > 4:
        return w[:-3] + "y"
    if w.endswith("sses"):
        return w[:-2]
    if w.endswith(("xes", "ches", "shes")):
        return w[:-2]
    if w.endswith("s") and not w.endswith(("ss", "us", "is")):
        return w[:-1]
    return w


def norm_entity(s):
    return sing(re.sub(r"[^a-z0-9]", "", s.lower()))


def entity_from_schema_name(name):
    base = re.sub(r"\[.*", "", name)
    for p in SCHEMA_PREFIXES:
        if base.startswith(p) and len(base) > len(p) and base[len(p)].isupper():
            base = base[len(p):]
            break
    for s in SCHEMA_SUFFIXES:
        if base.endswith(s) and len(base) > len(s):
            base = base[: -len(s)]
            break
    return norm_entity(base)


ID_SUFFIX = re.compile(r"^(.+?)(Ids?|_ids?)$")


def entity_from_idname(name):
    m = ID_SUFFIX.match(name)
    if m:
        e = norm_entity(m.group(1))
        return e if e not in ENTITY_STOP else None
    return None


def entity_from_path(path, placeholder):
    segs = path.strip("/").split("/")
    ph = "{" + placeholder + "}"
    if ph not in segs:
        return None
    prior = [s for s in segs[: segs.index(ph)] if not s.startswith("{")]
    if not prior:
        return None
    seg = re.sub(r"[^a-z0-9]", "", prior[-1].lower())
    seg = re.sub(r"actions?$", "", seg)
    e = sing(seg)
    return e if e not in ENTITY_STOP else None


# ----------------------------------------------------------------------------- loading


def load_spec_file(path):
    text = Path(path).read_text(encoding="utf-8")
    if Path(path).suffix.lower() in (".yaml", ".yml"):
        import yaml  # optional dependency
        return yaml.safe_load(text)
    return json.loads(text)


def service_name(filename):
    stem = re.sub(r"\.(json|ya?ml)$", "", filename, flags=re.I)
    stem = re.sub(r"[-_.]?(swagger|openapi)$", "", stem, flags=re.I)
    stem = re.sub(r"[-_.]v\d+(\.\d+)*$", "", stem, flags=re.I)
    return stem.lower() or "api"


class Spec:
    def __init__(self, svc, doc, filename):
        self.svc, self.doc, self.filename = svc, doc, filename
        self.oas3 = "openapi" in doc
        if self.oas3:
            self.schemas = (doc.get("components") or {}).get("schemas") or {}
        else:
            self.schemas = doc.get("definitions") or {}


class Op:
    """Normalised operation."""

    def __init__(self):
        self.svc = self.id = self.method = self.path = ""
        self.summary = self.desc = self.tag = ""
        self.tags = []
        self.scopes = []
        self.perms = []
        self.auth_declared = True
        self.params = []        # dicts: name,in,required,node,svc,desc,default
        self.body = None        # dict: svc,node,required
        self.responses = {}     # code -> dict(desc, node|None, svc, headers)
        self.kind = "read"

    @property
    def key(self):
        return f"{self.svc}/{self.id}"


class Model:
    def __init__(self):
        self.specs = {}            # svc -> Spec
        self.ops = {}              # "svc/opId" -> Op
        self.warnings = []
        self.edges = set()         # (from, to, kind, via, conf)
        self.ref_cache = {}
        self.unresolved = set()

    # -- refs ---------------------------------------------------------------
    def resolve_ref(self, svc, ref):
        """-> (svc, kind, name, node) or None. kind in schema|parameter|response|requestBody."""
        ck = (svc, ref)
        if ck in self.ref_cache:
            return self.ref_cache[ck]
        res = None
        fpart, _, ptr = ref.partition("#")
        tsvc = svc
        if fpart:
            base = os.path.basename(fpart)
            tsvc = next((s for s, sp in self.specs.items() if sp.filename == base), None)
        if tsvc and ptr.startswith("/"):
            parts = [re.sub(r"~1", "/", re.sub(r"~0", "~", p)) for p in ptr.strip("/").split("/")]
            from urllib.parse import unquote
            parts = [unquote(p) for p in parts]
            doc = self.specs[tsvc].doc
            kind = None
            if len(parts) == 2 and parts[0] == "definitions":
                kind, name = "schema", parts[1]
            elif len(parts) == 3 and parts[:2] == ["components", "schemas"]:
                kind, name = "schema", parts[2]
            elif len(parts) == 2 and parts[0] == "parameters":
                kind, name = "parameter", parts[1]
            elif len(parts) == 3 and parts[:2] == ["components", "parameters"]:
                kind, name = "parameter", parts[2]
            elif len(parts) == 2 and parts[0] == "responses":
                kind, name = "response", parts[1]
            elif len(parts) == 3 and parts[:2] == ["components", "responses"]:
                kind, name = "response", parts[2]
            elif len(parts) == 3 and parts[:2] == ["components", "requestBodies"]:
                kind, name = "requestBody", parts[2]
            if kind:
                node = doc
                try:
                    for p in parts:
                        node = node[p]
                    res = (tsvc, kind, name, node)
                except (KeyError, TypeError):
                    res = None
        if res is None:
            self.unresolved.add(f"{svc}: {ref}")
        self.ref_cache[ck] = res
        return res

    def schema_ref(self, svc, node):
        """If node is a $ref to a schema -> (svc, name, node) else None."""
        if isinstance(node, dict) and "$ref" in node:
            r = self.resolve_ref(svc, node["$ref"])
            if r and r[1] == "schema":
                return r[0], r[2], r[3]
        return None

    # -- schema introspection ---------------------------------------------------
    def effective(self, svc, node, _seen=None):
        """-> (props {name:(svc,node)}, required set). Flattens allOf."""
        _seen = _seen or set()
        props, req = {}, set()
        if not isinstance(node, dict):
            return props, req
        r = self.schema_ref(svc, node)
        if r:
            if (r[0], r[1]) in _seen:
                return props, req
            return self.effective(r[0], r[2], _seen | {(r[0], r[1])})
        for part in node.get("allOf") or []:
            p2, r2 = self.effective(svc, part, _seen)
            props.update(p2)
            req |= r2
        for k, v in (node.get("properties") or {}).items():
            props[k] = (svc, v)
        req |= set(node.get("required") or [])
        return props, req

    def unwrap(self, svc, node):
        """Strip arrays. -> (svc, node, is_array)."""
        arr = False
        while isinstance(node, dict) and node.get("type") == "array" and "$ref" not in node:
            node = node.get("items") or {}
            arr = True
        return svc, node, arr

    def type_text(self, svc, node, linker):
        if not isinstance(node, dict):
            return "any"
        r = self.schema_ref(svc, node)
        if r:
            return linker.schema(r[0], r[1])
        if "$ref" in node:
            return "?unresolved"
        if node.get("allOf"):
            if len(node["allOf"]) == 1:
                return self.type_text(svc, node["allOf"][0], linker)
            return "object(allOf)"
        for k in ("oneOf", "anyOf"):
            if node.get(k):
                return f"{k}<" + "|".join(self.type_text(svc, n, linker) for n in node[k]) + ">"
        t = node.get("type")
        if t == "array":
            return f"array<{self.type_text(svc, node.get('items') or {}, linker)}>"
        if t == "object" or node.get("properties") or "additionalProperties" in node:
            ap = node.get("additionalProperties")
            if not node.get("properties") and ap not in (None, False):
                inner = self.type_text(svc, ap, linker) if isinstance(ap, dict) else "any"
                return f"map<string,{inner}>"
            return "object"
        if t is None:
            return "any"
        fmt = node.get("format")
        if fmt and fmt != "Enumeration":
            return f"{t}({fmt})"
        return t

    @staticmethod
    def enum_of(node):
        if not isinstance(node, dict):
            return None
        if node.get("enum"):
            return node["enum"]
        it = node.get("items")
        if isinstance(it, dict) and it.get("enum"):
            return it["enum"]
        return None

    @staticmethod
    def fmt_enum(vals):
        return "|".join(str(v) for v in vals)

    @staticmethod
    def constraints(node):
        if not isinstance(node, dict):
            return ""
        out = []
        lo, hi = node.get("minLength"), node.get("maxLength")
        if lo is not None or hi is not None:
            out.append(f"len {lo if lo is not None else ''}..{hi if hi is not None else ''}")
        lo, hi = node.get("minimum"), node.get("maximum")
        if hi in INT_MAXES:
            hi = None
        if lo in INT_MAXES:
            lo = None
        if lo is not None or hi is not None:
            out.append(f"range {lo if lo is not None else ''}..{hi if hi is not None else ''}")
        if node.get("pattern"):
            out.append(f"pattern {node['pattern']}")
        if node.get("minItems") is not None or node.get("maxItems") is not None:
            out.append(f"items {node.get('minItems', '')}..{node.get('maxItems', '')}")
        if "default" in node:
            out.append(f"default {json.dumps(node['default'])}")
        return ", ".join(out)

    def field_line(self, name, svc, node, required, linker, dlen, indent):
        flags = [self.type_text(svc, node, linker)]
        if required:
            flags.append("req")
        if isinstance(node, dict) and node.get("readOnly"):
            flags.append("ro")
        if isinstance(node, dict) and node.get("x-nullable"):
            flags.append("null")
        s = f"{indent}- {name} ({', '.join(flags)})"
        en = self.enum_of(node)
        if en:
            s += f" enum: {self.fmt_enum(en)}"
        c = self.constraints(node)
        if c:
            s += f" [{c}]"
        d = one_line(node.get("description"), dlen) if isinstance(node, dict) else ""
        if d:
            s += f" - {d}"
        return s

    def render_fields(self, svc, node, levels, linker, dlen=160, indent="", stack=()):
        """Field list for the object `node`, expanding nested models while levels > 1."""
        lines = []
        svc, node, _ = self.unwrap(svc, node)
        r = self.schema_ref(svc, node)
        key = None
        if r:
            key = f"{r[0]}/{r[1]}"
            if key in stack:
                return [f"{indent}- (circular reference to {linker.schema(r[0], r[1])})"]
        props, req = self.effective(svc, node)
        for name, (psvc, pnode) in props.items():
            line = self.field_line(name, psvc, pnode, name in req, linker, dlen, indent)
            csvc, cnode, _ = self.unwrap(psvc, pnode)
            cref = self.schema_ref(csvc, cnode)
            nested_props = None
            if cref:
                nested_props, _r = self.effective(csvc, cnode)
            elif isinstance(cnode, dict) and cnode.get("properties"):
                nested_props = cnode["properties"]
            if nested_props:
                ckey = f"{cref[0]}/{cref[1]}" if cref else None
                new_stack = stack + ((key,) if key else ())
                if ckey and (ckey in new_stack or ckey == key):
                    line += " (circular)"
                    lines.append(line)
                    continue
                lines.append(line)
                if levels > 1:
                    lines.extend(self.render_fields(csvc, cnode, levels - 1, linker, dlen,
                                                    indent + "  ", new_stack))
                continue
            lines.append(line)
        if not props:
            lines.append(f"{indent}- (no properties; type {self.type_text(svc, node, linker)})")
        return lines


# ----------------------------------------------------------------------------- linkers


class Linker:
    """Markdown links relative to ctx_dir (e.g. 'ops/inventory'); plain mode prints svc/Name."""

    def __init__(self, ctx_dir=None):
        self.ctx_dir = ctx_dir

    def schema(self, svc, name):
        if self.ctx_dir is None:
            return f"{svc}/{name}"
        target = f"schemas/{svc}/{safe_name(name)}.md"
        return f"[{name}]({os.path.relpath(target, self.ctx_dir)})"

    def op(self, svc, opid):
        if self.ctx_dir is None:
            return f"{svc}/{opid}"
        target = f"ops/{svc}/{safe_name(opid)}.md"
        return f"[{opid}]({os.path.relpath(target, self.ctx_dir)})"


# ----------------------------------------------------------------------------- extraction


def load_model(specs_dir):
    m = Model()
    files = sorted(p for p in Path(specs_dir).iterdir()
                   if p.suffix.lower() in (".json", ".yaml", ".yml") and p.is_file())
    for p in files:
        try:
            doc = load_spec_file(p)
        except ImportError:
            m.warnings.append(f"{p.name}: PyYAML not installed, skipped")
            continue
        except Exception as e:  # noqa
            m.warnings.append(f"{p.name}: cannot parse ({e}), skipped")
            continue
        if not isinstance(doc, dict) or not ("swagger" in doc or "openapi" in doc):
            m.warnings.append(f"{p.name}: not a Swagger/OpenAPI document, skipped")
            continue
        svc = service_name(p.name)
        base, i = svc, 2
        while svc in m.specs:
            svc = f"{base}{i}"
            i += 1
        if svc != base:
            m.warnings.append(f"{p.name}: service name '{base}' already used, renamed '{svc}'")
        m.specs[svc] = Spec(svc, doc, p.name)
    for svc in sorted(m.specs):
        extract_ops(m, m.specs[svc])
    return m


def resolve_param(m, svc, p):
    if isinstance(p, dict) and "$ref" in p:
        r = m.resolve_ref(svc, p["$ref"])
        return (r[0], r[3]) if r and r[1] == "parameter" else (svc, None)
    return svc, p


def pick_media(content):
    if not content:
        return None
    for mt in ("application/json", "application/*+json", "text/json"):
        if mt in content:
            return content[mt]
    return content[sorted(content)[0]]


def extract_ops(m, spec):
    doc, svc = spec.doc, spec.svc
    seen_ids = set()
    for path in sorted((doc.get("paths") or {})):
        item = doc["paths"][path] or {}
        for meth in sorted((k for k in item if k in HTTP_METHODS), key=lambda k: METHOD_RANK[k]):
            o = item[meth] or {}
            op = Op()
            op.svc, op.method, op.path = svc, meth.upper(), path
            oid = o.get("operationId")
            if not oid:
                oid = safe_name(f"{meth}_{path}")
                m.warnings.append(f"{svc}: {meth.upper()} {path} has no operationId, synthesised '{oid}'")
            if oid in seen_ids:
                m.warnings.append(f"{svc}: duplicate operationId '{oid}', suffixed")
                oid = f"{oid}_{meth}"
            seen_ids.add(oid)
            op.id = oid
            op.summary = " ".join(str(o.get("summary") or "").split())
            op.desc = op_description(o.get("description"))
            op.tags = list(o.get("tags") or ["(untagged)"])
            op.tag = op.tags[0]
            # auth
            sec = o.get("security", doc.get("security"))
            if sec is None:
                op.auth_declared = False
            else:
                for req in sec:
                    for _scheme, scopes in (req or {}).items():
                        for s in scopes or []:
                            if s not in op.scopes:
                                op.scopes.append(s)
            for mm in re.finditer(r"fine-grained clients, you must have (?:this permission|at least one of these permissions): '([^']+)'",
                                  str(o.get("description") or "")):
                op.perms = [x.strip() for x in mm.group(1).split(",")]
            # params (path-level first, operation-level overrides)
            merged = {}
            for raw in list(item.get("parameters") or []) + list(o.get("parameters") or []):
                psvc, p = resolve_param(m, svc, raw)
                if not p:
                    continue
                merged[(p.get("name"), p.get("in"))] = (psvc, p)
            for (name, where), (psvc, p) in merged.items():
                if where == "body":
                    op.body = {"svc": psvc, "node": p.get("schema") or {}, "required": bool(p.get("required"))}
                    continue
                node = p.get("schema") if isinstance(p.get("schema"), dict) else p
                op.params.append({"name": name, "in": where, "required": bool(p.get("required")) or where == "path",
                                  "svc": psvc, "node": node, "desc": p.get("description") or ""})
            order = {"path": 0, "query": 1, "header": 2, "cookie": 3, "formData": 4}
            op.params.sort(key=lambda x: order.get(x["in"], 9))  # stable: keeps spec order inside a group
            rb = o.get("requestBody")
            if rb:
                if "$ref" in rb:
                    r = m.resolve_ref(svc, rb["$ref"])
                    rb = r[3] if r else {}
                mt = pick_media(rb.get("content"))
                if mt:
                    op.body = {"svc": svc, "node": mt.get("schema") or {}, "required": bool(rb.get("required"))}
            for code, resp in (o.get("responses") or {}).items():
                code = str(code)
                resp = resp or {}
                rsvc = svc
                if "$ref" in resp:
                    r = m.resolve_ref(svc, resp["$ref"])
                    if r:
                        rsvc, resp = r[0], r[3]
                node = resp.get("schema")
                if node is None and resp.get("content"):
                    mt = pick_media(resp["content"])
                    node = (mt or {}).get("schema")
                op.responses[code] = {"desc": " ".join(str(resp.get("description") or "").split()),
                                      "node": node, "svc": rsvc, "headers": sorted(resp.get("headers") or {})}
            # kind
            last = [s for s in path.strip("/").split("/") if not s.startswith("{")][-1:] or [""]
            if meth in ("get", "head", "options"):
                op.kind = "read"
            elif meth == "delete" or last[0].lower() in DESTRUCTIVE_ACTIONS:
                op.kind = "destructive"
            else:
                op.kind = "write"
            m.ops[op.key] = op


# ----------------------------------------------------------------------------- analysis


def success_schemas(m, op):
    """[(svc,node)] of 2xx bodies."""
    out = []
    for code in sorted(op.responses):
        if code.startswith("2") and op.responses[code]["node"] is not None:
            out.append((op.responses[code]["svc"], op.responses[code]["node"]))
    return out


def direct_schema_keys(m, svc, node):
    """Schema keys referenced by this (possibly inline/array) node, without following into them."""
    out = set()

    def walk(s, n):
        if not isinstance(n, dict):
            return
        r = m.schema_ref(s, n)
        if r:
            out.add(f"{r[0]}/{r[1]}")
            return
        if "$ref" in n:
            return
        walk(s, n.get("items"))
        if isinstance(n.get("additionalProperties"), dict):
            walk(s, n["additionalProperties"])
        for k in ("allOf", "oneOf", "anyOf"):
            for x in n.get(k) or []:
                walk(s, x)
        for v in (n.get("properties") or {}).values():
            walk(s, v)

    walk(svc, node)
    return out


def standard_errors(m):
    cnt = collections.Counter()
    for op in m.ops.values():
        for code, r in op.responses.items():
            if not code.startswith("2"):
                cnt[error_sig(m, op, code)] += 1
    return {sig for sig, c in cnt.items() if c >= STANDARD_ERROR_MIN}


def error_sig(m, op, code):
    r = op.responses[code]
    sk = ""
    if r["node"] is not None:
        ks = sorted(direct_schema_keys(m, r["svc"], r["node"]))
        sk = ks[0].split("/", 1)[1] if ks else ""
    return (code, r["desc"], sk)


def compute_producers(m):
    """op.key -> {entity: (conf, via)}  ; and op.key -> set(required entities)."""
    produces = {}
    needs_own = {}

    def scan(svc, node, hops, via_wrapper, out, stack):
        svc, node, _arr = m.unwrap(svc, node)
        r = m.schema_ref(svc, node)
        if r:
            if f"{r[0]}/{r[1]}" in stack:
                return
            ent_schema = entity_from_schema_name(r[1])
            stack = stack | {f"{r[0]}/{r[1]}"}
            svc2, node2 = r[0], r[2]
        else:
            ent_schema, svc2, node2 = None, svc, node
        props, _req = m.effective(svc2, node2)
        is_wrapper = len(props) <= 3 and any(
            isinstance(pn, dict) and pn.get("type") == "array" for _s, pn in props.values())
        strong_here = hops == 0 or (hops == 1 and via_wrapper)
        for pname, (psvc, pnode) in props.items():
            ptype = pnode.get("type") if isinstance(pnode, dict) else None
            if pname == "id" and ptype in ("string", "integer") and ent_schema and ent_schema not in ENTITY_STOP:
                conf = "strong" if strong_here else "weak"
                if out.get(ent_schema, ("", ""))[0] != "strong":
                    out[ent_schema] = (conf, "id")
            else:
                e = entity_from_idname(pname)
                if e and ptype in ("string", "integer", "array"):
                    if e not in out:  # name-only evidence is always "weak"
                        out[e] = ("weak", pname)
        if hops < 3:
            for pname, (psvc, pnode) in props.items():
                csvc, cnode, arr = m.unwrap(psvc, pnode)
                if m.schema_ref(csvc, cnode) or (isinstance(cnode, dict) and cnode.get("properties")):
                    scan(csvc, cnode, hops + 1, is_wrapper and arr, out, stack)

    for key, op in m.ops.items():
        out = {}
        for svc, node in success_schemas(m, op):
            scan(svc, node, 0, False, out, frozenset())
        produces[key] = out
        ents = set()
        for p in op.params:
            if p["required"] and p["in"] in ("path", "query"):
                e = param_entity(op, p["name"])
                if e:
                    ents.add(e)
        needs_own[key] = ents
    return produces, needs_own


def param_entity(op, name):
    if name.lower() in ("id", "ids"):
        return entity_from_path(op.path, name)
    return entity_from_idname(name)


def consumer_params(m, op):
    """[(label, entity)] for required id-like inputs."""
    out = []
    for p in op.params:
        if not p["required"] or p["in"] not in ("path", "query"):
            continue
        e = param_entity(op, p["name"])
        if e:
            out.append((p["name"], e))
    if op.body:
        props, req = m.effective(op.body["svc"], op.body["node"])
        for name in sorted(req):
            if name in props and re.search(r"Ids?$", name):
                e = entity_from_idname(name)
                if e:
                    out.append((f"body.{name}", e))
    return out


def build_graph(m):
    """Fill m.edges and return helper indexes."""
    produces, needs_own = compute_producers(m)
    m.produces = produces
    m.consumes = {k: consumer_params(m, op) for k, op in m.ops.items()}
    idx = {"uses_req": collections.defaultdict(set), "uses_resp": collections.defaultdict(set),
           "refs": collections.defaultdict(set)}
    for key, op in sorted(m.ops.items()):
        if op.body:
            for sk in direct_schema_keys(m, op.body["svc"], op.body["node"]):
                m.edges.add((f"op:{key}", f"schema:{sk}", "uses_request", "", ""))
                idx["uses_req"][sk].add(key)
        for svc, node in success_schemas(m, op):
            for sk in direct_schema_keys(m, svc, node):
                m.edges.add((f"op:{key}", f"schema:{sk}", "uses_response", "", ""))
                idx["uses_resp"][sk].add(key)
        m.edges.add((f"op:{key}", f"tag:{op.svc}/{op.tag}", "same_tag", "", ""))
    for svc, spec in sorted(m.specs.items()):
        for name, node in spec.schemas.items():
            for sk in direct_schema_keys(m, svc, node):
                if sk != f"{svc}/{name}" or True:
                    m.edges.add((f"schema:{svc}/{name}", f"schema:{sk}", "refs", "", ""))
                    idx["refs"][f"{svc}/{name}"].add(sk)
    tags = {(op.svc, op.tag) for op in m.ops.values()}
    for svc, tag in tags:
        m.edges.add((f"tag:{svc}/{tag}", f"service:{svc}", "same_tag", "in_service", ""))
    # data flow
    by_entity = collections.defaultdict(list)
    for key, ents in produces.items():
        for e, (conf, via) in ents.items():
            by_entity[e].append((key, conf, via))
    for bkey, plist in sorted(m.consumes.items()):
        b = m.ops[bkey]
        for label, ent in plist:
            cands = [(a, conf, via) for a, conf, via in by_entity.get(ent, [])
                     if a != bkey and ent not in needs_own[a]]
            for want in ("strong", "weak"):
                sel = [c for c in cands if c[1] == want]
                if not sel:
                    continue

                def rank(c):
                    a = m.ops[c[0]]
                    nreq = sum(1 for p in a.params if p["required"] and p["in"] in ("path", "query"))
                    lit = [x for x in a.path.strip("/").split("/") if not x.startswith("{")]
                    path_match = bool(lit) and norm_entity(re.sub(r"actions?$", "", lit[-1])) == ent
                    return (0 if c[2] == "id" else 1, 0 if path_match else 1,
                            METHOD_RANK.get(a.method.lower(), 9) if a.method in ("GET", "POST") else 5,
                            nreq, 0 if a.svc == b.svc else 1, a.id)

                sel.sort(key=rank)
                for a, conf, via in sel[:3]:
                    m.edges.add((f"op:{a}", f"op:{bkey}", "produces_id_for", label, conf))
                break
    m.idx = idx
    return idx


# ----------------------------------------------------------------------------- rendering


def render_op(m, op, depth=OP_DEPTH, linker=None, std=None, related=None):
    lk = linker or Linker(f"ops/{op.svc}")
    L = [f"# {op.method} {op.path}",
         f"{op.id} | service: {op.svc} | tag: {op.tag} | kind: {op.kind}"]
    L.append(f"Summary: {op.summary}" if op.summary else "Summary: (none)")
    if op.desc:
        L.append(op.desc)
    if not op.auth_declared:
        auth = "Auth: none declared"
    elif op.scopes:
        auth = "Auth: oauth2, any of scopes: " + ", ".join(op.scopes)
    else:
        auth = "Auth: oauth2, any authenticated client (no scope required)"
    if op.perms:
        auth += " | fine-grained permission: " + ", ".join(op.perms)
    L.append(auth)
    if op.params:
        L.append("")
        L.append("## Parameters")
        for p in op.params:
            flags = [m.type_text(p["svc"], p["node"], lk)]
            flags.insert(0, p["in"])
            flags.append("req" if p["required"] else "opt")
            if isinstance(p["node"], dict) and p["node"].get("x-nullable"):
                flags.append("null")
            s = f"- {p['name']} ({', '.join(flags)})"
            en = m.enum_of(p["node"])
            if en:
                s += f" enum: {m.fmt_enum(en)}"
            c = m.constraints(p["node"])
            if c:
                s += f" [{c}]"
            d = one_line(p["desc"])
            if d:
                s += f" - {d}"
            L.append(s)
    if op.body:
        L.append("")
        t = m.type_text(op.body["svc"], op.body["node"], lk)
        L.append(f"## Request body ({'required' if op.body['required'] else 'optional'}): {t}")
        L.extend(m.render_fields(op.body["svc"], op.body["node"], depth, lk))
    L.append("")
    L.append("## Responses")
    std_codes, custom = [], []
    for code in sorted(op.responses):
        r = op.responses[code]
        if code.startswith("2"):
            t = m.type_text(r["svc"], r["node"], lk) if r["node"] is not None else ""
            line = (f"{code} {r['desc']}".rstrip()) + (f" -> {t}" if t else "")
            if r["headers"]:
                line += f" [headers: {', '.join(r['headers'])}]"
            L.append(line)
            if r["node"] is not None:
                sv, nd, _a = m.unwrap(r["svc"], r["node"])
                if m.schema_ref(sv, nd) or (isinstance(nd, dict) and nd.get("properties")):
                    L.extend(m.render_fields(r["svc"], r["node"], depth, lk))
        else:
            if std is not None and error_sig(m, op, code) in std:
                std_codes.append(code)
            else:
                t = m.type_text(r["svc"], r["node"], lk) if r["node"] is not None else ""
                custom.append(f"{code} {r['desc']}" + (f" -> {t}" if t else ""))
    L.append("")
    L.append("## Errors")
    if std_codes:
        L.append("standard: " + " ".join(std_codes) + f" (see {os.path.relpath('errors.md', f'ops/{op.svc}')})"
                 if lk.ctx_dir else "standard: " + " ".join(std_codes) + " (see errors.md)")
    for c in custom:
        L.append(f"custom: {c}")
    if related:
        L.append("")
        L.append(related)
    return "\n".join(L) + "\n"


def schema_example(spec_node):
    ex = spec_node.get("example") if isinstance(spec_node, dict) else None
    if ex is None:
        return None
    s = json.dumps(ex, ensure_ascii=False, separators=(",", ":"), sort_keys=True)
    return s if len(s) <= 400 else None


def render_schema(m, svc, name, depth=SCHEMA_DEPTH, linker=None, usage=None):
    spec = m.specs[svc]
    node = spec.schemas[name]
    lk = linker or Linker(f"schemas/{svc}")
    L = [f"# {svc}/{name}"]
    props, req = m.effective(svc, node)
    kind = node.get("type") or ("object" if props else "any")
    head = f"type: {kind}"
    if node.get("format"):
        head += f"({node['format']})" if node["format"] != "Enumeration" else ""
    if usage:
        head += f" | {usage['summary']}"
    L.append(head)
    d = one_line(node.get("description"))
    if d:
        L.append(d)
    en = m.enum_of(node) if kind != "object" else None
    if en:
        L.append(f"enum: {m.fmt_enum(en)}")
    if props or kind == "object":
        L.append("")
        L.append("## Fields")
        L.extend(m.render_fields(svc, {"$ref": f"#/definitions/{name}"} if not spec.oas3
                                 else {"$ref": f"#/components/schemas/{name}"}, depth, lk, dlen=160))
    ex = schema_example(node)
    if ex:
        L.append("")
        L.append(f"Example: {ex}")
    if usage:
        L.append("")
        L.extend(usage["lines"])
    return "\n".join(L) + "\n"


def schema_signature(m, svc, name):
    props, req = m.effective(svc, m.specs[svc].schemas[name])
    sig = []
    for k in sorted(props):
        sv, n = props[k]
        sig.append((k, m.type_text(sv, n, Linker(None)).split("/")[-1], k in req))
    return json.dumps(sig)


# ----------------------------------------------------------------------------- build


def build(specs_dir, out_dir):
    m = load_model(specs_dir)
    build_graph(m)
    std = standard_errors(m)
    out = Path(out_dir)
    for sub in ("ops", "schemas", "index"):
        shutil.rmtree(out / sub, ignore_errors=True)
    for f in ("index.md", "errors.md", "graph.json"):
        if (out / f).exists():
            (out / f).unlink()
    out.mkdir(parents=True, exist_ok=True)
    written = []

    def write(rel, text):
        p = out / rel
        p.parent.mkdir(parents=True, exist_ok=True)
        p.write_text(text, encoding="utf-8", newline="\n")
        written.append(rel)

    # --- filenames, collisions
    used_files = {}
    for key, op in m.ops.items():
        f = f"ops/{op.svc}/{safe_name(op.id)}.md"
        if f in used_files:
            m.warnings.append(f"file name collision: {key} vs {used_files[f]} ({f})")
        used_files[f] = key
    for svc, spec in m.specs.items():
        for name in spec.schemas:
            f = f"schemas/{svc}/{safe_name(name)}.md"
            if f in used_files:
                m.warnings.append(f"file name collision: {svc}/{name} vs {used_files[f]} ({f})")
            used_files[f] = f"{svc}/{name}"

    idx = m.idx
    # --- reverse indexes
    parents = collections.defaultdict(set)
    for sk, targets in idx["refs"].items():
        for t in targets:
            if t != sk:
                parents[t].add(sk)

    def transitive_ops(sk):
        seen, stack, ops = {sk}, [sk], set()
        while stack:
            cur = stack.pop()
            ops |= idx["uses_req"].get(cur, set()) | idx["uses_resp"].get(cur, set())
            for p in parents.get(cur, ()):
                if p not in seen:
                    seen.add(p)
                    stack.append(p)
        return ops

    produces_for = collections.defaultdict(lambda: collections.defaultdict(list))  # b -> label -> [a]
    feeds = collections.defaultdict(list)
    for (a, b, kind, via, conf) in sorted(m.edges):
        if kind == "produces_id_for":
            produces_for[b[3:]][via].append(a[3:])
            feeds[a[3:]].append(b[3:])

    def direct_users(sk):
        return idx["uses_req"].get(sk, set()) | idx["uses_resp"].get(sk, set())

    # --- op files
    for key, op in sorted(m.ops.items()):
        lk = Linker(f"ops/{op.svc}")
        schema_keys = set()
        if op.body:
            schema_keys |= direct_schema_keys(m, op.body["svc"], op.body["node"])
        for svc, node in success_schemas(m, op):
            schema_keys |= direct_schema_keys(m, svc, node)
        parts = []
        if schema_keys:
            parts.append("schemas: " + ", ".join(lk.schema(*k.split("/", 1)) for k in sorted(schema_keys)))
        also = []
        for sk in sorted(schema_keys):
            users = direct_users(sk)
            if len(users) > HUB_SCHEMA_USERS:
                continue
            others = sorted(u for u in users if u != key)
            if others:
                also.append(f"{sk.split('/', 1)[1]}: " + cap_list([lk.op(*u.split('/', 1)) for u in others], 5))
        if also:
            parts.append("also used by: " + " | ".join(also))
        need = []
        for label, srcs in sorted(produces_for.get(key, {}).items()):
            need.append(f"{label} <- " + cap_list([lk.op(*s.split('/', 1)) for s in srcs], 3))
        if need:
            parts.append("needs: " + "; ".join(need))
        fd = sorted(set(feeds.get(key, [])))
        if fd:
            parts.append("feeds: " + cap_list([lk.op(*s.split('/', 1)) for s in fd], 3))
        related = "Related: " + " ; ".join(parts) if parts else "Related: (none)"
        write(f"ops/{op.svc}/{safe_name(op.id)}.md", render_op(m, op, OP_DEPTH, lk, std, related))

    # --- schema files
    schema_info = {}
    for svc, spec in sorted(m.specs.items()):
        for name in sorted(spec.schemas):
            sk = f"{svc}/{name}"
            lk = Linker(f"schemas/{svc}")
            req_ops = sorted(idx["uses_req"].get(sk, set()))
            resp_ops = sorted(idx["uses_resp"].get(sk, set()))
            par = sorted(parents.get(sk, set()))
            tr = transitive_ops(sk)
            lines = []
            if req_ops:
                lines.append("Used by (request): " + cap_list([lk.op(*o.split("/", 1)) for o in req_ops], 12))
            if resp_ops:
                lines.append("Used by (response): " + cap_list([lk.op(*o.split("/", 1)) for o in resp_ops], 12))
            if par:
                lines.append("Nested in: " + cap_list([lk.schema(*p.split("/", 1)) for p in par], 10))
            if not (req_ops or resp_ops or par):
                if name == "MessageItemCollection" or not tr:
                    lines.append("Used by: only error responses (see errors.md)" if name == "MessageItemCollection"
                                 else "Used by: (no operation)")
            if tr and (par or not (req_ops or resp_ops)):
                lines.append(f"Reaches {len(tr)} operation(s) through nesting; run `tools/spec uses {sk}`")
            summary = f"{len(tr)} op{'s' if len(tr) != 1 else ''}" if tr else "no ops"
            schema_info[sk] = {"ops_direct": len(req_ops) + len(resp_ops), "ops_total": len(tr)}
            write(f"schemas/{svc}/{safe_name(name)}.md",
                  render_schema(m, svc, name, SCHEMA_DEPTH, lk, {"summary": summary, "lines": lines}))

    # --- errors.md
    codes = collections.defaultdict(set)
    for op in m.ops.values():
        for code in op.responses:
            if not code.startswith("2"):
                sig = error_sig(m, op, code)
                if sig in std:
                    codes[code].add(sig)
    E = ["# Standard error responses (generated)",
         "Listed once; op files only name the codes. Non-standard responses are shown per op under `custom:`.", ""]
    for code in sorted(codes):
        for (c, desc, sk) in sorted(codes[code]):
            E.append(f"{c} {desc}" + (f" -> body: MessageItemCollection (`messages`: string[])" if sk else " (no body)"))
    E.append("")
    n_idem = sum(1 for o in m.ops.values() if any(p["name"] == "Idempotency-Key" for p in o.params))
    if n_idem:
        E.append(f"Idempotency-Key (header, optional, {n_idem} ops): lets you retry safely; same key => same response; keys expire after 24h.")
    write("errors.md", "\n".join(E) + "\n")

    # --- index.md (TOC) + index/<service>.md
    by_svc = collections.defaultdict(lambda: collections.defaultdict(list))
    for op in m.ops.values():
        by_svc[op.svc][op.tag].append(op)

    def resp_name(op):
        for code in sorted(op.responses):
            r = op.responses[code]
            if code.startswith("2") and r["node"] is not None:
                svc, node, arr = m.unwrap(r["svc"], r["node"])
                ref = m.schema_ref(svc, node)
                if ref:
                    return ref[1] + ("[]" if arr else "")
                t = node.get("type") if isinstance(node, dict) else None
                return (t or "object") + ("[]" if arr else "")
        succ = sorted(c for c in op.responses if c.startswith("2"))
        return succ[0] if succ else "-"

    def scope_summary(svc):
        scopes = sorted({x for ops in by_svc[svc].values() for op in ops for x in op.scopes if x != "admin"})
        if not scopes:
            return "(authenticated)"
        prefixes = []
        for sc in scopes:
            p = sc.split(".", 1)[0]
            if p not in prefixes:
                prefixes.append(p)
        return ", ".join(prefixes[:4]) + (f", +{len(prefixes) - 4}" if len(prefixes) > 4 else "")

    I = ["# API index (generated by tools/build_api_docs.py - do not edit)",
         "",
         "| Service | Ops | File | Scope summary |",
         "| --- | ---: | --- | --- |"]
    for svc in sorted(by_svc):
        n_ops = sum(len(v) for v in by_svc[svc].values())
        I.append(f"| {svc} | {n_ops} | [index/{svc}.md](index/{svc}.md) | {scope_summary(svc)} |")
        S = [f"# {svc} ({n_ops} ops)",
             f"Back: [index.md](../index.md) | Op files: `../ops/{svc}/<opId>.md` | Schemas: `../schemas/{svc}/<Name>.md`",
             "Line: `METHOD /path - summary [operationId] -> ResponseSchema | kind | req: params | body: Schema (?=optional)`",
             ""]
        for tag in sorted(by_svc[svc], key=lambda t: (t.lower(), t)):
            S.append(f"### {tag}")
            for op in sorted(by_svc[svc][tag], key=lambda o: (o.path, METHOD_RANK[o.method.lower()])):
                s = f" - {one_line(op.summary, 120)}" if op.summary else ""
                extra = [{"read": "R", "write": "W", "destructive": "D"}[op.kind]]
                reqp = [q["name"] for q in op.params if q["required"] and q["name"] != "Idempotency-Key"]
                if reqp:
                    extra.append("req: " + ",".join(reqp))
                if op.body:
                    bs, bn, barr = m.unwrap(op.body["svc"], op.body["node"])
                    br = m.schema_ref(bs, bn)
                    bt = (br[1] if br else ((bn.get("type") if isinstance(bn, dict) else None) or "object")) + ("[]" if barr else "")
                    extra.append("body: " + bt + ("" if op.body["required"] else "?"))
                S.append(f"{op.method} {op.path}{s} [{op.id}] -> {resp_name(op)} | " + " | ".join(extra))
        write(f"index/{svc}.md", "\n".join(S) + "\n")
    I.extend([
        "",
        "## `tools/spec` Cheat-Sheet",
        "- `tools/spec services` — list services and op counts",
        "- `tools/spec list <svc>` — list ops for one service",
        "- `tools/spec search <terms> [--ops|--schemas] [-n N]` — ranked lookup",
        "- `tools/spec op <id> [--brief] [--depth N]` — op card (`--brief` drops prose)",
        "- `tools/spec schema <Name> [--brief] [--depth N]` — schema card",
        "- `tools/spec uses <Schema>` | `needs <opId>` | `path <opA> <opB>`",
        "- Files: `ops/<svc>/<opId>.md`, `schemas/<svc>/<Name>.md`, `errors.md`, `graph.json`.",
    ])
    index_text = "\n".join(I) + "\n"
    write("index.md", index_text)

    # --- graph.json
    nodes = {}
    for svc, spec in m.specs.items():
        nodes[f"service:{svc}"] = {"type": "service", "name": svc, "file": spec.filename}
    for key, op in m.ops.items():
        nodes[f"op:{key}"] = {"type": "operation", "service": op.svc, "name": op.id, "method": op.method,
                              "path": op.path, "summary": op.summary, "tag": op.tag, "kind": op.kind,
                              "file": f"ops/{op.svc}/{safe_name(op.id)}.md",
                              "required": [lbl for lbl, _e in m.consumes[key]]}
        nodes[f"tag:{op.svc}/{op.tag}"] = {"type": "tag", "service": op.svc, "name": op.tag}
    sigs = {}
    for svc, spec in m.specs.items():
        for name in spec.schemas:
            props, req = m.effective(svc, spec.schemas[name])
            sk = f"{svc}/{name}"
            sigs[sk] = schema_signature(m, svc, name)
            nodes[f"schema:{sk}"] = {"type": "schema", "service": svc, "name": name,
                                     "file": f"schemas/{svc}/{safe_name(name)}.md",
                                     "fields": sorted(props), "sig": str(abs(hash_str(sigs[sk])))}
    edges = sorted(m.edges)
    G = ['{', ' "nodes": {']
    nk = sorted(nodes)
    for i, k in enumerate(nk):
        G.append(f'  {json.dumps(k)}: {json.dumps(nodes[k], sort_keys=True, ensure_ascii=False)}' + ("," if i < len(nk) - 1 else ""))
    G.append(" },")
    G.append(' "edge_fields": ["from", "to", "kind", "via", "confidence"],')
    G.append(' "edges": [')
    for i, e in enumerate(edges):
        G.append("  " + json.dumps(list(e), ensure_ascii=False) + ("," if i < len(edges) - 1 else ""))
    G.append(" ]")
    G.append("}")
    write("graph.json", "\n".join(G) + "\n")

    return m, written, index_text, edges


def hash_str(s):
    """Stable (process-independent) small hash."""
    h = 1469598103934665603
    for ch in s.encode("utf-8"):
        h = ((h ^ ch) * 1099511628211) & 0xFFFFFFFFFFFFFFFF
    return h % (10 ** 12)


def report(m, written, index_text, edges):
    L = ["", "=== build report ==="]
    kinds = collections.Counter(e[2] for e in edges)
    per_svc_edges = collections.Counter()
    for e in edges:
        src = e[0].split(":", 1)[1]
        per_svc_edges[src.split("/", 1)[0]] += 1
    L.append(f"{'service':<14}{'ops':>5}{'schemas':>9}{'edges(src)':>12}")
    tot = [0, 0, 0]
    for svc in sorted(m.specs):
        n_ops = sum(1 for o in m.ops.values() if o.svc == svc)
        n_sc = len(m.specs[svc].schemas)
        ne = per_svc_edges[svc]
        L.append(f"{svc:<14}{n_ops:>5}{n_sc:>9}{ne:>12}")
        tot[0] += n_ops
        tot[1] += n_sc
        tot[2] += ne
    L.append(f"{'TOTAL':<14}{tot[0]:>5}{tot[1]:>9}{tot[2]:>12}")
    L.append("edges by kind: " + ", ".join(f"{k}={v}" for k, v in sorted(kinds.items())))
    conf = collections.Counter(e[4] for e in edges if e[2] == "produces_id_for")
    L.append("data-flow confidence: " + ", ".join(f"{k}={v}" for k, v in sorted(conf.items())))
    n_ops_f = sum(1 for w in written if w.startswith("ops/"))
    n_sc_f = sum(1 for w in written if w.startswith("schemas/"))
    n_idx_f = sum(1 for w in written if w.startswith("index/"))
    L.append(f"files written: {len(written)} (ops={n_ops_f}, schemas={n_sc_f}, index={n_idx_f}, + index.md errors.md graph.json)")
    L.append(f"index.md: {len(index_text)} chars, ~{est_tokens(index_text)} tokens (chars/4)")
    warns = sorted(m.warnings) + [f"unresolved $ref: {u}" for u in sorted(m.unresolved)]
    nosum = sorted(o.key for o in m.ops.values() if not o.summary)
    if nosum:
        warns.append(f"{len(nosum)} operation(s) without summary (index line omits it): " + ", ".join(nosum[:3]) + ("..." if len(nosum) > 3 else ""))
    L.append(f"warnings: {len(warns)}")
    for w in warns:
        L.append(f"  - {w}")
    return "\n".join(L)


def main(argv=None):
    ap = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    root = Path(__file__).resolve().parent.parent
    ap.add_argument("--specs", default=str(root / "specs"))
    ap.add_argument("--out", default=str(root / "docs" / "api"))
    a = ap.parse_args(argv)
    m, written, index_text, edges = build(a.specs, a.out)
    print(report(m, written, index_text, edges))


if __name__ == "__main__":
    main()
