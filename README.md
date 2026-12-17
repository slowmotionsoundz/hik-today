# HIK Today

A mobile-friendly ASP.NET Core MVC (.NET 10) web app for HIK (Hellerup Idræts Klub) youth football players, parents, coaches, and club admins. It gives families one source of truth for training and match schedules, live Hellerup weather, pitch changes, and instant attendance.

## Quick Start (Local)

```bash
dotnet run --project HIKToday.Web --urls "http://0.0.0.0:5123"
```

On first launch, `DbInitializer.SeedAsync` automatically runs Entity Framework Core migrations, creates the `Admin`, `Coach`, and `Parent` roles, and seeds sample HIK U14 T1/T2 squads, Hellerup pitches, upcoming sessions, and starter attendance rosters into `app.db`.

- **Local app:** `http://localhost:5123`
- **Interactive presentation deck:** `http://localhost:5123/presentation/index.html`
- **Synced speaker script:** `http://localhost:5123/presentation/notes.html`

## Hosting & Live Preview

- **Free temporary class/demo link:** `cloudflared tunnel --url http://localhost:5123`
- **Live production app (Fly.io):** https://hik-today.fly.dev (Frankfurt `fra` region with a persistent 1 GB `/data` volume for SQLite, configured via [Dockerfile](Dockerfile) and [fly.toml](fly.toml)).

## Core Features

- **Next Up Hero & Today Schedule (`/`)**: Countdown to the next session (`in 2 h 15 min`, `Tomorrow`, `in 2 days`), day headings, left-aligned calendar times, colored status stripes (navy, amber, red), and live Open-Meteo Hellerup weather pills.
- **Single-Row Filter Chips & Search**: Filter by status (`All`, `Changed` with amber badge, `Confirmed`), team dropdown, and collapsible search bar.
- **Sliding Going Switch & Live Sync**: Smooth one-tap **Going / Can't make it** switch that saves in the background with a toast message, updates both the card and **Next up** hero immediately, and polls `/api/schedule/today` every 3 seconds for real-time updates. Works for both logged-in members (`UserId`) and phone guests (`VisitorId`).
- **Mobile Bottom Tab Bar & Me Page (`/Home/Me`)**: Frosted-glass bottom navigation (`Today`, `Teams`, `Add` for coaches, `Me`) plus a desktop **Me** link, account summary, default team, coach tools, and a 50/50 **English / Dansk** language picker.
- **Dual Admin + Parent Sign-Up**: The first account to register automatically receives `Admin`, `Coach`, and `Parent` roles; subsequent sign-ups automatically receive `Parent`.
- **Teams & "My Team" (`/Teams`)**: Manage HIK U14 T1 and T2 squads and mark a default team so `/` opens filtered to that squad.
- **Sync from XPS (`/Events/Import`) & Daily Auto-Sync**: Upload `.ics` calendars, paste schedule text, or click **Load Demo Week**, plus `XpsDailyAutoSyncHostedService` daily background sync that never overwrites coach pitch changes.
- **Users and Roles (`/Users`)**: Manage `Admin`, `Coach`, and `Parent` roles with confirmation prompts and last-Admin protection.
- **HIK Family Privacy Notice (`/Home/Privacy`)**: Plain-language GDPR and data handling summary.

## Live API Endpoint

- `GET /api/schedule/today` returns upcoming HIK events in JSON alongside cached Hellerup weather from Open-Meteo (30-minute memory cache at `55.7311, 12.5676`).

## Tests

Run all automated tests across the solution:

```bash
dotnet test
```

Current test suite: **34 of 34 passing** (`ScheduleAndEventsTests`, `TeamsAndRosterTests`, `XpsImportTests`, `HellerupWeatherServiceTests`).

## Presentation & Architecture Docs

- [Interactive Presentation Deck](docs/presentation/index.html) & [Synced Speaker Script](docs/presentation/notes.html)
- [Final Presentation Outline & Live Demo Script](docs/presentation/presentation-deck.md)
- [Database ERD & Schema Diagrams](docs/presentation/database-erd.md)
- [Database ERD Illustration (SVG)](docs/presentation/database-erd.svg)
