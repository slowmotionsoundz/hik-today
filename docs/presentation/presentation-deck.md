# HIK Today Final Presentation (15 to 20 Minutes)

## 1. Project Goals and Problem Statement (2 minutes)
- **Club context**: Hellerup Idræts Klub (HIK) U14 T1 and T2 youth football squads.
- **Real-world problem**: In winter, artificial turf pitches (`Kunst 1` / `Kunst 2`) freeze or get moved at short notice. The club's official XPS system often lags behind pitch updates, lacks live local weather, and does not show parents or coaches a clear mobile attendance picture.
- **Goal**: Build a fast, plain-language mobile web app where parents check today's pitch, weather, and dates in one tap, and coaches override pitch changes or sync XPS schedules without friction.

---

## 2. Live Mobile Demo Walkthrough (6 minutes)
Run locally (`dotnet run --project HIKToday.Web --urls "http://0.0.0.0:5050"`) or in GitHub Codespaces on your phone:

1. **Automatic Database Seeding on Startup**: Show that `DbInitializer.SeedAsync` migrates SQLite and populates `HIK U14 T1`, `HIK U14 T2`, 3 Hellerup/Gentofte pitches, upcoming sessions, and 36 sample attendance records automatically.
2. **Parent Today View (`/`)**:
   - Point out the header summary pill (`Upcoming` and `Changed` counts) and clean filter bar (search, team filter, `All` / `Changed` / `Confirmed`).
   - Show the date/time line above each bold title (`Today, 30 Nov · 17:00 - 18:30`, `Sat 5 Dec · 10:00 - 11:30`).
   - Show the live Open-Meteo Hellerup weather pill (`temperature`, `wind`, `rain/dry`).
   - Tap **Going** / **Can't make it** without logging in (guest cookie saved in `VisitorId`). Point out how buttons start neutral gray and turn green or red only when chosen.
3. **Teams & "My Team" Cookie (`/Teams`)**:
   - Mark `HIK U14 T1` as **My team** (green border glow and badge) so the home schedule opens filtered to your child's squad.
4. **Session Details & Roster (`/Events/Details/1`)**:
   - Tap a session title to view full pitch surface info, coach notes, and the `Going` / `Can't make it` player roster.
5. **Coach & Admin Workflows**:
   - Log in with a `Coach` or `Admin` account.
   - Update a pitch status to `Changed` with a coach note, import/preview `.ics` or pasted text via **Sync XPS** (`/Events/Import`), and manage user roles on **Users and Roles** (`/Users`, creating, assigning, and removing roles with confirmation prompts and last-Admin protection).
6. **JSON API Endpoint (`/api/schedule/today`)**:
   - Open `/api/schedule/today` to show the typed JSON payload combining schedule data and Hellerup weather.

---

## 3. Technical Architecture & Database Design (4 minutes)
- **Stack**: C#, ASP.NET Core MVC, Entity Framework Core (SQLite), ASP.NET Core Identity, Bootstrap 5, Open-Meteo Forecast API.
- **Database Schema (`database-erd.md`)**:
  - `Teams` (1-to-many `ClubEvents`)
  - `Pitches` (1-to-many `ClubEvents`)
  - `ClubEvents` (1-to-many `Attendances`)
  - `AspNetUsers` (1-to-many `Attendances`, optional FK with `OnDelete(DeleteBehavior.SetNull)`)
- **Service Layer**:
  - `HellerupWeatherService` (`HttpClient` + 30-minute `IMemoryCache` at `55.7311, 12.5676`).
  - `XpsScheduleSyncService` (parses `.ics` feeds and pasted lines while preserving manual coach pitch changes).
  - `ScheduleDateFormatter` (shared relative + calendar date formatting across views).
- **Security & Privacy**:
  - Role-based authorization (`[Authorize(Roles = "Coach,Admin")]` on Events, Pitches, Teams writes; `[Authorize]` + Admin check on `UsersController`).
  - Plain-language HIK family privacy notice (`/Home/Privacy`) explaining GDPR rights and zero personal data sent to Open-Meteo.

---

## 4. Key Challenges & Solutions (3 minutes)
1. **Guest RSVPs vs. Database Foreign Key Constraints**:
   - *Challenge*: Storing anonymous guest cookies (`guest-...`) and seeded sample IDs (`seed-...`) in `Attendance.UserId` prevented adding a strict SQL foreign key to `AspNetUsers`.
   - *Solution*: Split identifiers into nullable `UserId` (real FK to `AspNetUsers`) and `VisitorId` (guests and starter rosters), with a data-safe migration moving existing non-user rows automatically.
2. **Preventing Accidental Role Lockout**:
   - *Challenge*: Admins needed a quick way to revoke roles (`RemoveRole`), without risking accidental clicks or deleting the final Admin.
   - *Solution*: Added inline confirmation prompts matching Delete confirmations across the app plus a server-side check blocking removal of the last Admin.
3. **Preserving Coach Pitch Overrides During XPS Sync**:
   - *Challenge*: Re-importing XPS schedules could overwrite urgent coach pitch changes.
   - *Solution*: `XpsScheduleSyncService` detects existing sessions and skips overwriting coach-modified `Changed` entries, flagging them clearly in the preview.

---

## 5. Testing, Git Workflow & Future Improvements (2 to 3 minutes)
- **Automated Verification**: `31 of 31` unit and integration tests passing in `HIKToday.Tests` (`ScheduleAndEventsTests`, `TeamsAndRosterTests`, `XpsImportTests`, `HellerupWeatherServiceTests`).
- **Git Discipline**: Production (`main`), integration (`dev`), small feature branches, PR reviews, and GitHub Actions CI.
- **Future Improvements**:
  - Push notifications or SMS alerts when a pitch changes status.
  - Automated scheduled background XPS polling instead of manual upload/paste.
  - Direct club login integration (e.g., KampKlar / DBU).
