<!-- api-docs:start -->
## API spec

API spec: never open anything in ./specs/. Start with docs/api/index.md.
Use `tools/spec search <term>`, then `tools/spec op <id>` or `tools/spec schema <Name>`.
Follow `Related:` links instead of searching blindly.
Rebuild with `python tools/build_api_docs.py` if the specs change.

Other lookups: `tools/spec uses <Schema>`, `tools/spec needs <opId>` (which ops supply its required ids),
`tools/spec path <opA> <opB>` (call chain). `--depth N` on `op`/`schema` expands nested models further.
<!-- api-docs:end -->

## Code navigation: use Serena
- At the start of each chat, activate `hotelium` with Serena and read `initial_instructions`.
- For `.cs` files, use Serena first: `get_symbols_overview`, `find_symbol`, `find_referencing_symbols`.
- Never open a `.cs` file from line 1 to "get context", and do not `read_file` `.cs` files even for `using` headers. Use Serena symbol calls only.
- Do not text-search for symbol usages. Use `find_referencing_symbols`.
- If a Serena call fails, stop and tell me the error. Do not fall back to reading files.
- Read at most 5 files before proposing a plan.
- Prefer Serena's symbol editing tools for changes to existing C# code.
- Built-in tools are fine for Markdown, config, and new files.

## Token & Tool Efficiency
- Never call `find_symbol(depth=1)` on large utility classes (`UiTheme`, `UiIcons`, `UiFactory`, `HoteliumAudioManager`, `BuildToolController`); query exact member names only.
- Never `read_file` full `.system_generated/steps/*/output.txt` dumps; filter or query narrower symbols instead.
- Verify namespaces and member accessibility via Serena before writing new `.cs` files to keep Unity at 1 compile pass.
- Keep `exit_plan_mode` plans terse (contracts + exact edits, no prose duplication).
- Load `using-unity` for Unity architecture, rendering, UI, or perf work; use `context7` only for unfamiliar external libraries; use `swarm` only when `/swarm` is explicitly invoked.
- Run Unity batchmode directly with `BypassSandbox: true` (Licensing IPC pipe is blocked in sandbox and causes 3m+ timeouts that expire prompt cache).
