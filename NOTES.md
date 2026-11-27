# Project Notes (HIK Today)

## Decisions Made
- Created standalone project in `/Users/eqeu/Desktop/HIKToday` (`slowmotionsoundz/hik-today`, private GitHub repo) so `MVC1` stays clean and separate.
- Set up clean Git structure: `main` (production, untouched), `dev` (development integration), and feature branches (`feat/*`).
- Merged PR #1 (`feat/today-weather-api`) and PR #11 (`feat/search-filter`) and PR #12 (`feat/xps-import`).
- Created GitHub labels, 3 milestones (`Week 1`, `Week 2`, `Week 3`), and Issues #2 to #10 (`https://github.com/slowmotionsoundz/hik-today/issues`).
- Switched seeded squads to **HIK U14 T1** (`HIK U14 Drenge T1`) and **HIK U14 T2** (`HIK U14 Drenge T2`).

## Current Status
- Working on branch `feat/teams-and-roster` (Issue #7):
  - Added `TeamsController` (full CRUD for coaches/admins + `SetMyTeam` cookie highlight with green border glow and `My team` badge for parents).
  - Updated `HomeController.Index` to default to the selected `My team` when set.
  - Added `EventsController.Details(int id)` and `Views/Events/Details.cshtml` with Session Details, live weather, and Attendance Roster (`Going` / `Can't make it` lists + coach remove button).
  - Linked event card headings to `Events/Details` and added `Teams` to `_Layout.cshtml`.
  - Added `TeamsAndRosterTests.cs` covering Teams CRUD, My Team cookie highlight, Session Details roster, and role authorization.

## Open Questions & Next Steps
- Review PR #13 (`feat/teams-and-roster` into `dev`) and test `Teams` and `Events/Details` at `http://localhost:5050` or in GitHub Codespaces.
- Submit the Dec 1 Pre-Project Planning Template with your name, email, and GitHub Issues link.
- Next branch: Week 3 polish (Issue #9: `Attendance.UserId` FK migration, role removal in `UsersController`, and updated `Privacy.cshtml`).
