# Project Notes (HIK Today)

## Decisions Made
- Standalone project in `/Users/eqeu/Desktop/HIKToday` (`slowmotionsoundz/hik-today`, public GitHub repo).
- Git model: `main` is production, `dev` is integration, small single-purpose branches and PRs.
- Visual changes are mocked up first, reviewed, then coded.
- HIK colors are dark navy (`#0f2a4a`) and white. Green (`#0d8f68`) is only for "Going", amber (`#d9820f`) is for schedule changes, and red (`#c62828`) is for "Can't make it".
- "Going" shows green by default because players are assumed to attend unless they tap "Can't make it".
- Added `XpsDailyAutoSyncHostedService` (`BackgroundService`) that checks the HIK U14 weekly XPS schedule once a day without overwriting coach changes.
- Added `AppText` + ASP.NET `RequestLocalization` (`en` / `da` cookie) with a 50/50 English/Dansk switch on the **Me** page.
- Added global rule to `~/.gemini/AGENTS.md` to avoid hyphenated compound words that sound like AI copy.

## Current Status
- Merged into `dev` (PRs #31 through #44):
  - `feat/load-demo-week` (#31)
  - `style/design-tokens` (#32), `feat/tactile-touch` (#33), `feat/event-card-refresh` (#34)
  - `feat/going-switch` (#35) + `fix/going-switch-smoothing` (#42)
  - `feat/day-groups` (#36), `feat/filter-chips` (#37), `feat/next-up-hero` (#38)
  - `feat/bottom-tab-bar` (#39) + `feat/desktop-me-link` (#43)
  - `feat/forms-polish` (#40), `feat/language-picker` (#41) + `fix/language-switch-balance` (#44)
- 33 of 33 automated xUnit tests passing on `dev`.
- `main` is still at PR #30 until `dev` is merged into `main`.

## Open Questions and Next Steps
- Add son's highlight videos to `docs/presentation/index.html` for the Teams online presentation.
- Have a Danish speaker review the Danish wording in `HIKToday.Web/Services/AppText.cs`.
- Merge `dev` into `main` when ready to ship.
- Optional future items: live XPS `.ics` calendar URL in `appsettings.json` and team squad size setting.
