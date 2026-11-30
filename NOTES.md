# Project Notes (HIK Today)

## Decisions Made
- Standalone project in `/Users/eqeu/Desktop/HIKToday` (`slowmotionsoundz/hik-today`, private GitHub repo).
- Git model: `main` is production, `dev` is integration, small single-purpose branches and PRs.
- Visual changes are mocked up first, reviewed, then coded.
- HIK colors are royal blue and white. Green is kept only for "Going" (attendance). Amber is for pitch changes.
- "Going" shows green by default. Parents tap "Can't make it" to change. Only the color changed, the Going count still counts real taps.
- Vercel does not run .NET. For now, review changes with screenshots in PRs or the local app.

## Current Status
- Merged into `dev`: PR #23 (Today card), #24 (Register), #25 (Login), #26 (royal blue theme).
- 31 of 31 tests passing on `dev`.
- `main` has none of this yet.

## Open Questions and Next Steps
- Check the "3 Upcoming" badge. Only 2 cards showed on the Today screen.
- Training count went 14 to 15 in local test data. Likely a local tap, not confirmed.
- Real sign-up and log-in not tested end to end.
- Phone preview on Pixel over Wi-Fi did not connect. Options: USB cable forwarding or a temporary tunnel.
- Optional: bottom tab bar from the mockup, ForgotPassword page wording.
- Merge `dev` into `main` when you say so.
