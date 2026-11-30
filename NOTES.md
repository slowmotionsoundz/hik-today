# Project Notes (HIK Today)

## Decisions Made
- Standalone project in `/Users/eqeu/Desktop/HIKToday` (`slowmotionsoundz/hik-today`, public GitHub repo).
- Git model: `main` is production, `dev` is integration, small single-purpose branches and PRs.
- Visual changes are mocked up first, reviewed, then coded.
- HIK colors are royal blue and white. Green is kept only for "Going" (attendance). Amber is for schedule changes.
- "Going" shows green by default because players are assumed to attend unless they tap "Can't make it".
- Added `XpsDailyAutoSyncHostedService` (`BackgroundService`) that checks the HIK U14 weekly XPS schedule once a day without overwriting changes posted from WhatsApp.
- Created the Dec 1 Pre-Project Planning Document in Markdown (`docs/pre-project-plan-dec1.md`) and styled HIK Royal Blue & White 4-page PDF (`docs/HIK-Today-Project-Plan.pdf` and `/Users/eqeu/Desktop/HIK-Today-Project-Plan.pdf`).
- Added global rule to `~/.gemini/AGENTS.md` to avoid hyphenated compound words that sound like AI copy.

## Current Status
- Merged into `dev` and `main`: PRs #23 (Today card), #24 (Register), #25 (Login), #26 (Royal Blue theme), #27 (Notes), #28 (Team scoped Today counts), #29 (Daily XPS auto sync & Dec 1 Project Plan PDF).
- 32 of 32 automated xUnit tests passing.
- `main` and `dev` are in sync and public on GitHub.

## Open Questions and Next Steps
- Submit `HIK-Today-Project-Plan.pdf` for the Dec 1 deadline.
- Optional future items: live XPS `.ics` calendar URL in `appsettings.json`, bottom tab bar on mobile, and live 15 to 20 minute presentation demo.
