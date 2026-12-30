# HIK Today

I built this mobile web app for our HIK (Hellerup Idræts Klub) U14 football team so families stop juggling XPS, Google Calendar, and WhatsApp just to know if practice is still on. It runs on ASP.NET Core MVC (.NET 10) and puts schedules, Hellerup weather, pitch changes, and quick RSVPs in one place.

## Quick Start (Local)

```bash
dotnet run --project HIKToday.Web --urls "http://0.0.0.0:5123"
```

On first launch, `DbInitializer.SeedAsync` runs the EF Core migrations, sets up the `Admin`, `Coach`, and `Parent` roles, and loads sample HIK U14 T1/T2 squads, Hellerup pitches, and starter sessions into `app.db`.

- **Local app:** `http://localhost:5123`
- **Presentation deck:** `http://localhost:5123/presentation/index.html`
- **Speaker script:** `http://localhost:5123/presentation/notes.html`

## Hosting & Live Preview

- **Temporary demo tunnel:** `cloudflared tunnel --url http://localhost:5123`
- **Live app (Fly.io):** https://hik-today.fly.dev (Frankfurt `fra` with a 1 GB `/data` volume for SQLite, configured in [Dockerfile](Dockerfile) and [fly.toml](fly.toml)).

## What's Inside

- **Next Up & Today schedule (`/`)**: Countdown to the next session, day headings, status stripes (navy, amber for changes, red for canceled), and Hellerup weather from Open-Meteo.
- **Filters & search**: Quick chips (`All`, `Changed`, `Confirmed`), team dropdown, and a search bar.
- **One-tap attendance**: Sliding **Going / Can't make it** switch that saves right away, updates the **Next up** count, and polls `/api/schedule/today` every 3 seconds. Works for logged-in families (`UserId`) and guests (`VisitorId`).
- **Mobile tab bar & Me page (`/Home/Me`)**: `Today`, `Teams`, `Add` (for coaches), and `Me`, plus player name/jersey profile, default team, coach tools, and an **English / Dansk** toggle.
- **Roles & sign-up**: The first registered account gets `Admin`, `Coach`, and `Parent`. Everyone after starts as `Parent`. Coaches and admins manage roles at `/Users` with last-Admin protection.
- **XPS import & daily check (`/Events/Import`)**: Upload an `.ics` file, paste schedule lines, or hit **Load Demo Week**. `XpsDailyAutoSyncHostedService` checks daily without overwriting changes a coach made manually.
- **Privacy page (`/Home/Privacy`)**: Plain explanation of what we store and what we skip.

## API Endpoint

- `GET /api/schedule/today` returns upcoming events as JSON with cached Open-Meteo weather for Hellerup (30-minute cache at `55.7311, 12.5676`).

## Tests

```bash
dotnet test
```

Latest run on `main`: **37 of 37 passing**.

## Presentation Docs

- [Interactive Presentation Deck](docs/presentation/index.html) and [Speaker Script](docs/presentation/notes.html)
- [Presentation Outline](docs/presentation/presentation-deck.md)
- [Database ERD](docs/presentation/database-erd.md) and [ERD SVG](docs/presentation/database-erd.svg)
