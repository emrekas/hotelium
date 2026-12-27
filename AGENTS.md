<!-- api-docs:start -->
## API spec

API spec: never open anything in ./specs/. Start with docs/api/index.md (12-service TOC) or tools/spec services / search <term>; never bulk-read docs/api/ops/.
Use `tools/spec list <svc>`, `op <id> [--brief]`, `schema <Name> [--brief]`, `uses <Schema>`, `needs <opId>`, `path <opA> <opB>`. `--depth N` expands nested models; follow `Related:` links.
Rebuild with `python tools/build_api_docs.py` if specs change.
<!-- api-docs:end -->

## Code navigation (Serena)
- Start: activate `hotelium`, read `initial_instructions`.
- `.cs`: use `get_symbols_overview`, `find_symbol`, `find_referencing_symbols`. Never `read_file` `.cs` or text-search symbol usages; on Serena error, stop and report.
- Read <=5 files before planning. Serena edits for existing C#; built-in tools for Markdown/config/new files.

## Token & Tool Efficiency
- Docs: start at Documentation/00-project-management/00-documentation-index.md; read only target doc; delegate multi-file scans to flash research subagents.
- No `find_symbol(depth=1)` on `UiTheme`, `UiIcons`, `UiFactory`, `HoteliumAudioManager`, `BuildToolController`; query exact members.
- Never `read_file` full `.system_generated/steps/*/output.txt` dumps.
- Verify namespaces/accessibility via Serena before new `.cs`; keep plans terse.
- Skills: `using-unity` (Unity arch/render/UI/perf), `context7` (unfamiliar libs), `swarm` (only `/swarm`).
- Run Unity batchmode with `BypassSandbox: true` (see `mem:suggested_commands`).

## Git Workflow
- After completing and verifying a task, stage, commit (Conventional Commits, terse subject <=50 chars), and `git push` the current branch automatically.
- Never stage or commit excluded artifacts (`Unity/Assets/Captures/`, `Unity/Builds/`, `.solomd-sync/`, `*.local.json`, `apaleo.local.json`).
- Never force-push or push unverified/failing builds; stop and report if pre-commit hooks or push fail.

## Game Dev Mentorship & Direction
- Treat the user as new to game development: proactively challenge risky, unbalanced, scope-bloating, or fun-killing requests instead of blindly implementing them.
- Explain trade-offs briefly in plain language (pacing, player loop, retention, UX clarity, Unity/sim complexity) and propose concrete, better-scoped alternatives with a clear recommendation.
- Ask targeted clarifying questions before major design changes when intent or player experience is ambiguous, and proactively suggest high-impact next steps to make the game feel real and fun.
- Take initiative and think beyond the literal ask: anticipate downstream player-feel gaps, UI/feedback cues, audio/juice, and system synergies rather than implementing bare minimums.
- Think like a creative director: proactively brainstorm high-leverage features, surface blind spots, and log compelling future-wave ideas in docs while keeping current implementation focused and shippable.
