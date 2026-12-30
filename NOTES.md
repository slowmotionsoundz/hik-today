# Project Notes (HIK Today)

## Decisions Made
- Standalone project in `/Users/eqeu/Desktop/HIKToday` (`slowmotionsoundz/hik-today`, public GitHub repo).
- Git model: `main` is production, `dev` is integration, small single-purpose branches and PRs.
- Visual changes are mocked up first, reviewed, then coded.
- HIK colors are dark navy (`#0f2a4a`) and white. Green (`#0d8f68`) is only for "Going", amber (`#d9820f`) is for schedule changes, and red (`#c62828`) is for "Can't make it".
- First registered user automatically receives `Admin`, `Coach`, and `Parent` roles (dual parent-run admin account); subsequent sign-ups receive `Parent`.
- Added `XpsDailyAutoSyncHostedService` (`BackgroundService`) that checks the HIK U14 weekly XPS schedule once a day without overwriting coach changes.
- Added `AppText` + ASP.NET `RequestLocalization` (`en` / `da` cookie) with a balanced 50/50 English/Dansk switch on the **Me** page.
- Built a 9-slide animated Teams presentation (`docs/presentation/index.html`) with a synced Speaker Script window (`docs/presentation/notes.html`), opening highlight reel (`parham-hik-highlights.mp4` mixed with *Turn On The Lights*), live QR code, and embedded live iPhone preview served on `/presentation`.

## Current Status
- Merged into `dev`: PRs #31 through #49 (all UI modernization branches, dual Admin+Parent signup, Fly.io hosting files, presentation deck, highlight video wiring, QR code, synced speaker script, and real-time Going sync).
- 34 of 34 automated xUnit tests passing.
- `app.db` reset cleanly for the live class presentation; `README.md` and `NOTES.md` updated on `docs/update-readme-for-presentation`.
- `main` is waiting for final merge approval after presentation.

## Open Questions and Next Steps
- **Portfolio follow-up (when `lexicon-classes` is pulled down):** Remove AI-sounding phrasing and repetitive card rhythms across `lexicon-classes` (`project1-cv/index.html`, `project-4-dashboard/src/components/HeroIntro.jsx`, `project-4-dashboard/src/data.json`, `project-3-portfolio/src/components/About.jsx`, and `Experience.jsx`).
- Finish swapping `XpsAutoSync__CalendarIcsUrl` on Fly.io to a football-only `.ics` calendar link (so personal events stop syncing), then remove **Ingmar Zonterapi** and **Rose Birthday** from the live app.
- Review Danish text in `HIKToday.Web/Services/AppText.cs`.
