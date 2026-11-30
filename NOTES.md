# Project Notes (HIK Today)

## Decisions Made
- Created standalone project in `/Users/eqeu/Desktop/HIKToday` (`slowmotionsoundz/hik-today`, private GitHub repo).
- Maintained clean Git branching model: `main` (production), `dev` (development integration), and small single-purpose feature branches.
- Visual redesigns created and reviewed before coding using visual mockups:
  - Redesigned Today cards with high-visibility orange pitch change callouts and green-by-default RSVP state (PR #23).
  - Redesigned Register screen with friendly copy, green branding badge, Show/Hide password toggle, and removed external auth clutter (PR #24).
  - Redesigned Login screen to align with Register screen styling, colors, and Show/Hide password interaction (PR #25).

## Current Status
- 3 active feature PRs open targeting `dev`:
  - PR #23: `feat/today-redesign` (Pitch change highlighting & green Going RSVP default)
  - PR #24: `feat/register-redesign` (Friendly Join HIK Today registration screen)
  - PR #25: `feat/login-redesign` (Matching Welcome back login screen)
- Build clean, 31 of 31 automated tests passing across all changes.
- Local instance running on port 5080.

## Open Questions & Next Steps
- Review and merge PRs #23, #24, and #25 into `dev` when ready.
- Merge `dev` into `main` when ready for production release.
- Optional: Add mobile tab bar or bottom navigation in a future iteration.
