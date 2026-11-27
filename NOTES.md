# Project Notes (HIK Today)

## Decisions Made
- Created standalone project in `/Users/eqeu/Desktop/HIKToday` (`slowmotionsoundz/hik-today`, private GitHub repo) so `MVC1` stays clean and separate.
- Set up clean Git structure: `main` (production, untouched), `dev` (development integration), and feature branches (`feat/*`).
- Merged PR #1 (`feat/today-weather-api`), PR #11 (`feat/search-filter`), PR #12 (`feat/xps-import`), and PR #13 (`feat/teams-and-roster`).
- PR #14 merged `dev` into `main` (2026-11-27), so production now has Teams and Session Details.
- Switched seeded squads to **HIK U14 T1** (`HIK U14 Drenge T1`) and **HIK U14 T2** (`HIK U14 Drenge T2`).
- Attendance RSVP buttons start neutral gray. When clicked, "Going" turns green and "Can't make it" turns red, with unselected options remaining neutral gray.

## Current Status
- `main` and `dev` hold the same features (`dev` gets the PR #14 merge commit via a small notes PR). They contain all Phase 1 and Phase 2 features:
  - Open-Meteo live Hellerup weather cache and API endpoint.
  - Search and filter bar with compact summary pill.
  - XPS schedule import and sync (.ics and plain text).
  - Teams management with HIK U14 T1/T2 squads and green "My team" indicator.
  - Session Details view with attendance roster (Going / Can't make it).
  - Clean three-state RSVP buttons.
  - 26 of 26 tests passing.

## Open Questions & Next Steps
- Submit the Dec 1 Pre-Project Planning Template (Issue #8).
- Next feature branch: Week 3 polish (Issue #9: `Attendance.UserId` FK migration, role removal in `UsersController`, and custom `Privacy.cshtml`).
