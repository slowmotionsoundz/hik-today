# HIK Today Final Presentation (15 to 20 Minutes, Microsoft Teams)

## 1. Project Goals and Problem Statement (2 minutes)
- **Club context**: Hellerup Idræts Klub (HIK) U14 T1 and T2 youth football squads.
- **Real-world problem**: In winter, artificial turf pitches (`Kunst 1` / `Kunst 2`) freeze or get moved at short notice. The club's official XPS system often lags behind pitch updates, lacks live local weather, and does not show parents or coaches a clear mobile attendance picture.
- **Goal**: Build a fast, plain-language mobile web app where parents check today's pitch, weather, and dates in one tap, and coaches override pitch changes or sync XPS schedules without friction.

---

## 2. Highlight Reel & Club Context (1 to 2 minutes)
- Short highlight clip(s) from HIK U14 matches/training right inside the presentation deck (`docs/presentation/index.html`).

---

## 3. Live Mobile Demo Walkthrough (6 minutes)
Run locally (`dotnet run --project HIKToday.Web --urls "http://0.0.0.0:5123"`) and share screen in Teams:

0. **Invite the Class (Slide 4 — QR Code)**:
   - Script cue: *"Hold your phone up and scan the QR code here — I need your help testing it! Open the link, create a quick demo account with any made-up email, and tap Going."*

1. **Next Up & Parent Today View (`/`)**:
   - Point out the **Next up** hero card with live countdown (`in 23 min`, `Tomorrow`, `in 2 days`), pitch, weather, and going count.
   - Show the single-row filter chips (`All`, `Changed` with amber badge, `Confirmed`, team picker, and collapsible search).
   - Point out day group headings (`Today`, `Tomorrow`, dates) and event cards (left time column, colored status stripe, line icons, live Open-Meteo Hellerup weather pill).
   - Slide **Going / Can't make it** without logging in: instant background save with smooth animation and bottom toast (guest cookie saved in `VisitorId`).
2. **Teams & "My Team" Cookie (`/Teams`)**:
   - Mark `HIK U14 T1` as **My team** (green border glow and badge) so the home schedule opens filtered to your child's squad.
3. **Me Page & English / Dansk Switch (`/Home/Me`)**:
   - Show the frosted-glass bottom tab bar on phone width (`Today`, `Teams`, `Add` for coaches, `Me`) and the **Me** link in the desktop top bar.
   - Switch **English → Dansk** live and watch the UI update.
4. **Coach & Admin Workflows**:
   - Log in with a `Coach` or `Admin` account (or assign `Coach` via `/Users`).
   - Show **Coach tools** on **Me**, update a pitch status to `Changed` with a coach note, and open **Sync XPS** (`/Events/Import`) to show **Load Demo Week** and `.ics` / pasted text import.
5. **JSON API Endpoint (`/api/schedule/today`)**:
   - Open `/api/schedule/today` to show the typed JSON payload combining schedule data and Hellerup weather.

---

## 4. Technical Architecture & Database Design (4 minutes)
- **Stack**: C#, ASP.NET Core MVC (.NET 10), Entity Framework Core (SQLite), ASP.NET Core Identity, Bootstrap 5, Open-Meteo Forecast API.
- **Database Schema (`database-erd.md`)**:
  - `Teams` (1-to-many `ClubEvents`)
  - `Pitches` (1-to-many `ClubEvents`)
  - `ClubEvents` (1-to-many `Attendances`)
  - `AspNetUsers` (1-to-many `Attendances`, optional FK with `OnDelete(DeleteBehavior.SetNull)`)
- **Service Layer**:
  - `HellerupWeatherService` (`HttpClient` + 30-minute `IMemoryCache` at `55.7311, 12.5676`).
  - `XpsScheduleSyncService` + `XpsDailyAutoSyncHostedService` (daily background sync + `.ics` / pasted line parsing while preserving manual coach pitch changes).
  - `AppText` + ASP.NET `RequestLocalization` (`en` / `da` cookie).
  - `ScheduleDateFormatter` (shared relative + calendar date formatting across views).
- **Security & Privacy**:
  - Role-based authorization (`[Authorize(Roles = "Coach,Admin")]` on Events, Pitches, Teams writes; `[Authorize]` + Admin check on `UsersController`).
  - Plain-language HIK family privacy notice (`/Home/Privacy`) explaining GDPR rights and zero personal data sent to Open-Meteo.

---

## 5. Testing, Git Workflow & Future Improvements (2 to 3 minutes)
- **Automated Verification**: `33 of 33` unit and integration tests passing in `HIKToday.Tests`.
- **Git Discipline**: Production (`main`), integration (`dev`), small single-purpose branches (#23 through #44), mockup-first visual reviews, and GitHub Actions CI.
- **Future Improvements**:
  - Live XPS `.ics` calendar URL in `appsettings.json`.
  - Team squad size setting so Going counts reflect total roster minus absences.
  - Push notifications or SMS alerts when a pitch changes status.
