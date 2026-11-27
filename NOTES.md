# Project Notes (HIK Today)

## Decisions Made
- Created standalone project in `/Users/eqeu/Desktop/HIKToday` (`slowmotionsoundz/hik-today`, private GitHub repo) so `MVC1` stays clean and separate.
- Kept `main` unused; pushed base scaffold to `feat/project-setup` and built Phase 1 on `feat/today-weather-api`.
- Cloud hosting runs through GitHub: `.devcontainer/devcontainer.json` gives a 1-click live preview URL on your phone via GitHub Codespaces, and `.github/workflows/ci.yml` runs build and tests on every branch and PR.
- Used ASP.NET Core MVC + EF Core SQLite + ASP.NET Core Identity with roles (`Admin`, `Coach`, `Parent`) and Open-Meteo for live Hellerup weather (no API key required).
- Approved Phase 2 enhancement: `.ics` calendar import or paste-sync helper to load baseline XPS events so coaches only edit exceptions.

## Current Status
- Phase 1 complete on branch `feat/today-weather-api` (15 of 15 tests passing, 0 build warnings):
  - Normalized schema (`Team`, `Pitch`, `ClubEvent`, `Attendance`, `AspNetUsers`) with migration `AddHikScheduleSchema`.
  - Live Hellerup Open-Meteo weather service (`HellerupWeatherService`) with 30-minute memory cache and `GET /api/schedule/today` returning typed `ScheduleEventDto` / `WeatherSummaryDto` JSON.
  - Reusable Razor partial components in `Views/Shared/` (`_StatusBadge`, `_WeatherPill`, `_EventCard`, `_EventFormFields`, `_PitchFormFields`) shared across Today, Events, and Pitches views.
  - Parent `Today` screen (`Home/Index`) with `Changed from XPS` badges, coach notes, live weather pills, and `Going` / `Can't make it` buttons.
  - Coach `Update Event`, `New Event`, `Pitches` full CRUD (including `Edit`), and `Users/Roles` screens protected by `[Authorize]`, with `UsersController` Admin RBAC hardening and first-admin bootstrap when zero Admins exist.
  - Presentation assets saved in `docs/presentation/` (`database-erd.svg`, `database-erd.md`, `parent-today-mockup.jpg`, `coach-update-mockup.jpg`).

## Open Questions & Next Steps
- Review the GitHub PR preview in Codespaces on your phone.
- Next feature branch: add Phase 2 `.ics` calendar import / XPS paste-sync helper, and fill out the Dec 1 Pre-Project Planning Template using `docs/presentation/database-erd.md`.
