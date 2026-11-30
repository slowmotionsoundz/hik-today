# Student Pre-Project Planning Document (Due 2026-12-01)

## Project Information

* **Project Title:** HIK Today
* **Project Type:** Full Stack Web Application (Individual Project)
* **Problem Statement:** At HIK (Hellerup Idræts Klub) youth football, coaches are supposed to update the schedule in XPS when practice times change, sessions are cancelled, or team events like pizza parties or picnics are planned. Because coaches get busy or forget, they tell a parent instead, and parents post the update in a WhatsApp group chat if they remember. Important updates get buried in chat threads or lost in translation, leaving families confused about where and when to show up.
* **Target Users:** HIK Hellerup youth football parents, players, coaches, and team parents.

| Student Name | Email | GitHub | Role(s) |
| :--- | :--- | :--- | :--- |
| Cory Parham | slowmotion767@gmail.com | `@slowmotionsoundz` | Full Stack Developer (Backend, Frontend, Database, UI/UX, Scrum) |

---

## Project Overview

### Describe Your Project
**HIK Today** is a phone friendly ASP.NET Core MVC web application built for HIK youth football teams in Hellerup, Denmark. It brings the planned schedule from XPS and the real updates from our WhatsApp group chats into one dependable place. Parents open a single **Today** screen to see upcoming sessions, pitch or time changes, team social events, local Hellerup weather forecasts, and attendance buttons (**Going** / **Can't make it**). Since players are expected at practice by default, **Going** starts green so families only tap when they cannot make it.

### Problem Statement
XPS holds the baseline practice and match schedule, while real life changes (time shifts, cancellations, pitch switches, and team gatherings like pizza nights or picnics) happen in WhatsApp group chats. Because there was no single dependable spot to check, families had to cross check two systems and scroll through chat messages. HIK Today merges the automatic daily XPS schedule with fast updates from coaches and parents into one source of truth.

---

## Main Features

**GitHub Repository & Issue Tracker:** https://github.com/slowmotionsoundz/hik-today/issues

| Feature | Description | Priority |
| :--- | :--- | :--- |
| Parent Today Schedule | Phone friendly feed of upcoming practices, matches, and team events with clear orange callout boxes whenever something changes from XPS | High |
| Daily Automatic XPS Check | Background timer (`XpsDailyAutoSyncHostedService`) that wakes up once a day to sync the baseline XPS schedule without overwriting changes posted from WhatsApp | High |
| Default Going Attendance (RSVP) | **Going** is green by default because players are assumed to attend; parents or players tap **Can't make it** if they need to miss a session | High |
| Coach & Parent Event Updates (CRUD) | Protected screens to post time changes, practice cancellations, pitch moves, or team events (pizza parties, picnics) with a plain note for families | High |
| Live Hellerup Weather Hook | Server service (`HellerupWeatherService`) calling Open-Meteo (`55.7311, 12.5676`) with a 30 minute memory cache to show temperature, wind, and rain | High |
| Read Only Schedule JSON API | `GET /api/schedule/today` returning upcoming events, attendance counts, and live Hellerup weather in JSON | High |
| Role Based Access Control (RBAC) | ASP.NET Core Identity with HIK Royal Blue & White login and registration pages, `Admin`, `Coach`, and `Parent` roles, and a role management screen | High |
| Manual XPS `.ics` & Paste Import | Backup tool on `/Events/Import` where coaches can upload an `.ics` file or paste XPS schedule lines anytime | Medium |
| Pitch Directory (CRUD) | Protected venue list storing pitch name, address, surface type, and whether it is outdoors for weather lookups | Medium |

---

## User Roles

| Role | Permissions |
| :--- | :--- |
| **Admin** | Full access: manage user accounts, create, assign, and remove roles (`UsersController` with last Admin protection), manage teams and pitches, and edit all events |
| **Coach** | Create, update, and delete events (`EventsController`), mark changes or cancellations with parent notes, sync XPS schedules, and manage pitches (`PitchesController`) |
| **Parent (User)** | Register and log in, filter the `Today` screen by team (`HIK U14 T1`, `HIK U14 T2`), view live Hellerup weather, and update `Going` / `Can't make it` attendance |

---

## Technology Stack & Tools

### Backend
* [x] C# (.NET 10)
* [x] ASP.NET Core Web API (`ScheduleApiController`)
* [x] MVC (ASP.NET Core MVC)
* [x] Entity Framework Core (Code First Migrations & Automatic Startup Data Seeding)
* [x] Identity / Auth (ASP.NET Core Identity + Role Authorization)
* [x] Other: `BackgroundService` for daily XPS schedule sync + `IMemoryCache` and `HttpClient` for Open-Meteo Weather API

### Frontend
* [x] HTML / CSS (Razor Views + HIK Royal Blue & White theme)
* [x] Bootstrap (Bootstrap 5)
* [x] JavaScript (Show/Hide password toggle & UI interactions)

### Database
* [x] SQLite (with Entity Framework Core relational migrations)

### AI & Automation
* [x] AI assisted code generation
* [x] AI assisted testing and debugging

### Dev Tools
* [x] GitHub (Public repository, feature branches, Pull Requests, GitHub Actions CI)
* [x] Postman / Browser testing for `/api/schedule/today`
* [x] Scrum Board (GitHub Issues & Milestones)

---

## AI & Development Tools

* **AI Coding Assistants:** Used AI as a pair programmer for debugging, writing unit tests, and generating visual UI mockups before coding.
* **AI Features:** The application itself does not use AI features. It focuses on fast, reliable schedule data, automatic daily XPS syncing, and live local weather.
* **Testing:** Automated xUnit test suite (`HIKToday.Tests`, 32 of 32 passing tests) covering weather caching, RSVP updates, event CRUD, JSON API output, daily XPS schedule sync, and role security.
* **Mandatory Data Seeding:** `DbInitializer.SeedAsync` runs automatically on startup so the database is immediately populated with `HIK U14 T1`, `HIK U14 T2`, 3 Hellerup/Gentofte pitches, upcoming events, and 36 attendance records without manual data entry.

---

## Database Planning

| Table / Entity | Purpose |
| :--- | :--- |
| `Teams` | Stores HIK youth squads (`Name`, `AgeGroup`, and `XpsSourceName` for matching XPS schedules) |
| `Pitches` | Stores venues (`Name`, `Address`, `SurfaceType`, and `IsOutdoor` so the app knows whether to fetch outdoor weather) |
| `Events` (`ClubEvent`) | Stores practices, matches, and social events, `Status` (`Confirmed`, `Changed`, `Cancelled`), `XpsOriginalNote`, and `CoachNote` |
| `Attendances` | Stores player `Going` or `NotGoing` responses per event (`ClubEventId`, optional `UserId` FK, and `VisitorId`) |
| `AspNetUsers` / `AspNetRoles` | ASP.NET Core Identity tables for accounts, passwords, and role permissions |

**Why Pitches is its own table (Simple Explanation):**
Instead of typing `"Kunst 1"` as plain text on every practice, pitches live in their own table and each event links to a pitch by its ID (`PitchId`). That way we do not repeat the address and surface type on every single practice, the app can check `IsOutdoor` on the pitch to decide whether to show the weather, and if a pitch name ever changes, we update it in one spot instead of fixing 100 events.

### Database Design & Schema Draft

* **Teams:** `Id (PK)`, `Name`, `AgeGroup`, `XpsSourceName`
* **Pitches:** `Id (PK)`, `Name`, `Address`, `SurfaceType`, `IsOutdoor`
* **Events:** `Id (PK)`, `TeamId (FK)`, `PitchId (FK)`, `Title`, `EventType`, `StartTime`, `EndTime`, `Status`, `XpsOriginalNote`, `CoachNote`
* **Attendances:** `Id (PK)`, `ClubEventId (FK)`, `UserId (FK, nullable)`, `VisitorId`, `PlayerName`, `Response`, `UpdatedAt`
* **AspNetUsers:** `Id (PK)`, `Email`, `UserName`, `PasswordHash`

**Relationships:**
* One `Team` has many `Events` (One to Many)
* One `Pitch` hosts many `Events` (One to Many)
* One `ClubEvent` has many `Attendances` (One to Many)
* One `AspNetUser` has many `Attendances` (One to Many, sets null on user delete)

### Database Schema (ERD)

![HIK Today Database Schema ERD](presentation/database-erd.svg)

---

## UI/UX Planning

| Page | Purpose |
| :--- | :--- |
| **Today (`/`)** | Home feed showing team summary counts (`2 Upcoming · 1 Changed`), orange change callout boxes, weather pills, and green `Going` / `Can't make it` buttons |
| **Session Details (`/Events/Details/{id}`)** | Full view of an event showing venue surface details, coach notes, and the full list of who is going and who cannot make it |
| **Update Event / New Event (`/Events/Edit`, `/Events/Create`)** | Quick form for coaches to post time changes, cancellations, or team events (like pizza nights) with a note for parents |
| **Sync XPS (`/Events/Import`)** | Screen to preview and import `.ics` calendar files or pasted XPS text without overwriting local changes |
| **Teams (`/Teams`)** | Team directory where families can tap **My team** to filter the Today screen to their squad |
| **Pitches (`/Pitches`)** | Venue directory for managing HIK and away locations |
| **Register & Log in (`/Identity/Account/...`)** | Custom HIK Royal Blue & White authentication screens with Show/Hide password toggles and plain error messages |
| **Users & Roles (`/Users`)** | Admin screen to create roles and assign or remove user roles safely |

---

## Weekly Development Plan (3 Week Prototype)

### Week 1: Database, Seeding, Weather API & Core Schedule (Completed)
| Task | Responsible Person | Status |
| :--- | :--- | :--- |
| Set up GitHub repository, branch workflow, SQLite database, and EF Core migrations | Cory Parham | Completed |
| Build automatic startup data seeding (`DbInitializer.SeedAsync`) for teams, pitches, events, and RSVPs | Cory Parham | Completed |
| Build `HellerupWeatherService` (Open-Meteo API + 30 min cache) and `GET /api/schedule/today` | Cory Parham | Completed |
| Build Parent `Today` screen, Coach `Events` and `Pitches` CRUD, and Identity role setup | Cory Parham | Completed |

### Week 2: XPS Sync, Multi-Team Filters & HIK Royal Blue Redesign (Completed)
| Task | Responsible Person | Status |
| :--- | :--- | :--- |
| Build XPS `.ics` and plain text sync service (`XpsScheduleSyncService`) that preserves local changes | Cory Parham | Completed |
| Add daily automatic XPS background timer (`XpsDailyAutoSyncHostedService`) | Cory Parham | Completed |
| Redesign `Today` cards with orange change callout boxes, team scoped counts, and green default `Going` button | Cory Parham | Completed |
| Redesign `Register` and `Log in` screens in HIK Royal Blue & White with Show/Hide password toggles | Cory Parham | Completed |

### Week 3: Final Verification, Documentation & Live Presentation (In Progress / Planned)
| Task | Responsible Person | Status |
| :--- | :--- | :--- |
| Expand automated xUnit test suite to 32 passing tests across all controllers and services | Cory Parham | Completed |
| Finalize project planning document, database ERD, and `README.md` | Cory Parham | Completed |
| Merge `dev` branch into `main` production branch for final submission | Cory Parham | Planned |
| Deliver 15 to 20 minute live presentation and demo walkthrough | Cory Parham | Planned |
