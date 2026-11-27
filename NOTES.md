# Project Notes (HIK Today)

## Decisions Made
- Created standalone project in `/Users/eqeu/Desktop/HIKToday` (`slowmotionsoundz/hik-today`, private GitHub repo) so `MVC1` stays clean and separate.
- Kept `main` unused; `feat/project-setup` is the base branch.
- Merged PR #1 (`feat/today-weather-api` into `feat/project-setup`, commit `677b350`) and PR #11 (`feat/search-filter` into `feat/project-setup`, commit `78b1007`).
- Created GitHub labels, 3 milestones (`Week 1`, `Week 2`, `Week 3`), and Issues #2 to #10 (`https://github.com/slowmotionsoundz/hik-today/issues`).
- Selected plain-language button label `Sync from XPS` and subtitle `Bring in sessions from XPS` for Phase 2 schedule import (Issue #6).

## Current Status
- Working on branch `feat/xps-import` (Issue #6):
  - Added `IXpsScheduleSyncService` and `XpsScheduleSyncService` supporting `.ics` calendar uploads and pasted XPS schedule text.
  - Added `EventsController.Import` (GET/POST, protected by `[Authorize(Roles = "Coach,Admin")]`), `ImportScheduleViewModel`, `Views/Events/Import.cshtml`, and `Sync XPS` nav link.
  - Sync preserves existing `Changed` and `Cancelled` coach edits (`Keep change`), skips duplicates, and creates missing pitches automatically.
  - Added `XpsImportTests.cs` alongside `HellerupWeatherServiceTests.cs` and `ScheduleAndEventsTests.cs`.

## Open Questions & Next Steps
- Review the PR for `feat/xps-import` and test `Events/Import` in your browser or GitHub Codespaces.
- Submit the Dec 1 Pre-Project Planning Template with your name, email, and GitHub Issues link.
- Next feature branch: `TeamsController` CRUD and Event Details roster view (Issue #7).
