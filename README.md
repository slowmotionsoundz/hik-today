# HIK Today

A mobile-friendly ASP.NET Core MVC web app for HIK (Hellerup Idræts Klub) youth football parents, coaches, and club admins. It fixes last-minute pitch mismatches between XPS and actual pitch updates, pulls live Hellerup weather for outdoor sessions, and tracks player attendance.

## Quick Start (Local)

```bash
dotnet run --project HIKToday.Web
```

On first launch, `DbInitializer.SeedAsync` automatically runs Entity Framework Core migrations, creates the `Admin`, `Coach`, and `Parent` roles, and seeds sample HIK U14 T1/T2 squads, Hellerup pitches, upcoming sessions, and starter attendance rosters into `app.db`.

To open from a phone on the same Wi-Fi network:

```bash
dotnet run --project HIKToday.Web --urls "http://0.0.0.0:5050"
```

## Cloud Preview with GitHub Codespaces

1. Open `slowmotionsoundz/hik-today` on GitHub.
2. Click **Code**, switch to the **Codespaces** tab, and click **Create codespace** on `dev` or `main`.
3. Run `dotnet run --project HIKToday.Web` in the terminal.
4. Open the forwarded port `5000` / `5001` URL on your phone or browser.

## Core Features

- **Today Schedule (`/`)**: Shows upcoming sessions with clear calendar dates (`Today, 30 Nov`, `Sat 5 Dec`), live Open-Meteo weather pills, coach pitch alerts, and a compact summary pill (`Upcoming` and `Changed`).
- **Search & Filters**: Filter sessions by keyword, team dropdown, or status (`All`, `Changed`, `Confirmed`).
- **One-Tap RSVP**: Neutral gray `Going` and `Can't make it` buttons that light up green or red when selected. Works for both logged-in parents (`UserId` foreign key) and phone guests (`VisitorId` cookie).
- **Teams & "My Team" (`/Teams`)**: Manage HIK U14 T1 and T2 squads and mark a favorite team with a green highlight so `/` opens filtered to that squad.
- **Session Details & Roster (`/Events/Details/{id}`)**: View pitch surface details, live weather, and the categorized `Going` / `Can't make it` player list.
- **Sync from XPS (`/Events/Import`)**: Upload `.ics` calendars or paste schedule lines with a preview that preserves coach pitch overrides.
- **Users and Roles (`/Users`)**: Manage `Admin`, `Coach`, and `Parent` roles (`AddNewRole`, `AssignRole`, `RemoveRole` with confirmation prompts and last-Admin protection).
- **HIK Family Privacy Notice (`/Home/Privacy`)**: Plain-language GDPR and data handling summary.

## Live API Endpoint

- `GET /api/schedule/today` returns upcoming HIK events in JSON alongside cached Hellerup weather from Open-Meteo (30-minute memory cache at `55.7311, 12.5676`).

## Tests

Run all automated tests across the solution:

```bash
dotnet test
```

Current test suite: **31 of 31 passing** (`ScheduleAndEventsTests`, `TeamsAndRosterTests`, `XpsImportTests`, `HellerupWeatherServiceTests`).

## Presentation & Architecture Docs

- [Final Presentation Deck & Live Demo Script](docs/presentation/presentation-deck.md)
- [Database ERD & Schema Diagrams](docs/presentation/database-erd.md)
- [Database ERD Illustration (SVG)](docs/presentation/database-erd.svg)
