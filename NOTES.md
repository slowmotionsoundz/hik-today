# Project Notes (HIK Today)

## Decisions Made
- Created standalone project in `/Users/eqeu/Desktop/HIKToday` (`slowmotionsoundz/hik-today`, private GitHub repo) so `MVC1` stays clean and separate.
- Set up clean Git structure: `main` (production), `dev` (development integration), and small single-purpose PRs.
- Merged PR #16 (`feat/privacy-policy`), PR #17 (`feat/remove-role`), and PR #18 (`feat/attendance-user-fk`) into `dev` (2026-11-30).
- Split `Attendance` identifiers cleanly into nullable `UserId` (FK to `AspNetUsers`, `OnDelete SetNull`) for logged-in users and `VisitorId` for phone guests and starter players.
- Chose Option 3 card date layout (`Today, 30 Nov · 17:00 - 18:30` / `Sat 5 Dec · 10:00 - 11:30` above bold session title).

## Current Status
- All Week 3 polish items (Issue #9) implemented:
  - Plain-language HIK family privacy policy (PR #16, merged to `dev`).
  - Role removal (`RemoveRole`) with last-Admin guard, confirmation dialog, and clean Users header layout (PR #17, merged to `dev`).
  - `Attendance.UserId` foreign key + `VisitorId` migration (PR #18, merged to `dev`).
  - Shared `ScheduleDateFormatter` and Option 3 card date display (PR #19, open against `dev`).
  - `.gitignore` updated for `graphify-out/` and `.agent/` caches.

## Open Questions & Next Steps
- Review and merge PR #19 (`feat/card-date-display`) and the `.gitignore` cleanup PR into `dev`.
- Submit the Dec 1 Pre-Project Planning Template (Issue #8).
- Prepare final presentation slides and README/documentation (Issue #10), then merge `dev` to `main` when ready for release.
