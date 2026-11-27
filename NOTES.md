# Project Notes (HIK Today)

## Decisions Made
- Created standalone project in `/Users/eqeu/Desktop/HIKToday` (`slowmotionsoundz/hik-today`, private GitHub repo) so `MVC1` stays clean and separate.
- Kept `main` unused; `feat/project-setup` is the base branch.
- Merged PR #1 (`feat/today-weather-api` into `feat/project-setup`, commit `677b350`).
- Created GitHub labels, 3 milestones (`Week 1`, `Week 2`, `Week 3`), and Issues #2 to #10 (`https://github.com/slowmotionsoundz/hik-today/issues`).
- Selected Option A for the Search and Filter redesign: compact summary pill in the navy header plus 2 aligned filter rows (`_ScheduleFilterBar.cshtml`).
- Approved Phase 2 enhancement: `.ics` calendar import or paste-sync helper to load baseline XPS events so coaches only edit exceptions.

## Current Status
- Working on branch `feat/search-filter` (Issue #5):
  - Added header summary pill (`Upcoming` and `Changed` counts).
  - Added `_ScheduleFilterBar.cshtml` with search input (`q`), team selector (`teamId`), and 3-part segmented status bar (`All`, `Changed`, `Confirmed`).
  - Added EF Core LINQ filtering in `HomeController.Index` and expanded `ScheduleAndEventsTests.cs`.
- Phase 1 items already merged in `feat/project-setup`:
  - Normalized schema (`Team`, `Pitch`, `ClubEvent`, `Attendance`, `AspNetUsers`) with migration `AddHikScheduleSchema`.
  - Live Hellerup Open-Meteo weather service (`HellerupWeatherService`) with 30-minute memory cache and `GET /api/schedule/today` typed JSON DTO endpoint.
  - Reusable Razor partial components (`_EventCard`, `_StatusBadge`, `_WeatherPill`, `_EventFormFields`, `_PitchFormFields`).
  - Coach `EventsController` CRUD, `PitchesController` full CRUD, and `UsersController` Admin bootstrap + `Forbid()` role guard.
  - Presentation assets saved in `docs/presentation/` (`database-erd.svg`, `database-erd.md`, `parent-today-mockup.jpg`, `coach-update-mockup.jpg`).

## Open Questions & Next Steps
- Review PR #2 (`feat/search-filter` into `feat/project-setup`) and test at `http://localhost:5050` or in GitHub Codespaces.
- Submit Dec 1 Pre-Project Planning Template with your name, email, and GitHub Issues link.
- Next feature branch: Phase 2 `.ics` calendar import / XPS paste-sync helper (Issue #6) and `TeamsController` CRUD (Issue #7).
