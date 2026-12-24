<!-- api-docs:start -->
## API spec

API spec: never open anything in ./specs/. Start with docs/api/index.md.
Use `tools/spec search <term>`, then `tools/spec op <id>` or `tools/spec schema <Name>`.
Follow `Related:` links instead of searching blindly.
Rebuild with `python tools/build_api_docs.py` if the specs change.

Other lookups: `tools/spec uses <Schema>`, `tools/spec needs <opId>` (which ops supply its required ids),
`tools/spec path <opA> <opB>` (call chain). `--depth N` on `op`/`schema` expands nested models further.
<!-- api-docs:end -->
