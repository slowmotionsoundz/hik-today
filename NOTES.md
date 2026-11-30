# Project Notes (HIK Today)

## Decisions Made
- Created standalone project in `/Users/eqeu/Desktop/HIKToday` (`slowmotionsoundz/hik-today`, private GitHub repo) so `MVC1` stays clean and separate.
- Set up clean Git structure: `main` (production), `dev` (development integration), and small single-purpose PRs.
- Merged Week 3 polish (PRs #16, #17, #18, #19, #20) and Presentation & README package (PR #21) into `dev`.
- Tracked lightweight Graphify knowledge graph (`graph.json`, `GRAPH_REPORT.md`, `graph.html`) and `.agent/` rules in git so Cloud sessions and remote environments have full codebase context out of the box.
- Ignored only `graphify-out/cache/` to keep git commits fast and small.

## Current Status
- Dec 1 Pre-Project Plan committed in `docs/pre-project-plan-dec1.md` (Issue #8).
- Graphify graph (237 KB) and agent rules tracked for Antigravity Cloud sessions and Codespaces.
- 31 of 31 automated tests passing.

## Open Questions & Next Steps
- Merge `docs/pre-project-plan-and-graph` PR into `dev`.
- Launch a new Antigravity Cloud session or local chat to verify clean load.
- Merge `dev` into `main` when ready for production release.
