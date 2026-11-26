# HIK Today

A mobile-friendly ASP.NET Core MVC web app for HIK (Hellerup Idræts Klub) youth soccer parents and coaches. It fixes schedule mismatches between XPS and actual pitch updates, and pulls live Hellerup weather for outdoor sessions.

## Cloud Preview with GitHub Codespaces

1. Open this repository on GitHub (`slowmotionsoundz/hik-today`).
2. Click the green **Code** button, switch to the **Codespaces** tab, and click **Create codespace** on your branch (`feat/today-weather-api` or the PR branch).
3. Once the Codespace opens, run `dotnet run --project HIKToday.Web` in the terminal (or press F5).
4. GitHub automatically forwards port `5000` / `5001` and gives you a private HTTPS preview URL you can open on your phone.

## Presentation Assets

Slide-ready visuals and database diagrams live in `docs/presentation/`:
- [Database ERD and dbdiagram.io code](docs/presentation/database-erd.md)
- [Database ERD illustration (SVG)](docs/presentation/database-erd.svg)
- [Parent Today screen mockup](docs/presentation/parent-today-mockup.jpg)
- [Coach Update Event screen mockup](docs/presentation/coach-update-mockup.jpg)

## Live API Endpoint

- `GET /api/schedule/today` returns upcoming HIK events in JSON along with live Hellerup weather from Open-Meteo.
