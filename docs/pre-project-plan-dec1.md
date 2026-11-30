# Student Pre-Project Planning Template (Due 2026-12-01)

## Project Information

* **Project Title:** HIK Today
* **Project Type:** Full-Stack Web Application (Individual Project)
* **Problem Statement:** Parents at HIK (Hellerup Idræts Klub) youth soccer often see schedule mismatches between the club's XPS system and real-world changes on the pitch (frozen pitches, moved training fields, kickoff adjustments, or weather cancellations).
* **Target Users:** HIK Hellerup youth soccer parents, players, coaches, and team leads.

| Student Name | Email | Role(s) |
| :--- | :--- | :--- |
| [Your Name] | [Your Email] | Full-Stack Developer (Backend, Frontend, Database, UI/UX, Scrum) |

---

## Project Overview

### Describe Your Project
**HIK Today** is a mobile-first ASP.NET Core MVC web application built for HIK youth soccer teams in Hellerup, Denmark. It gives parents a single, clear **Today** schedule screen showing confirmed sessions, real-time Hellerup weather forecasts for outdoor pitches, and one-tap attendance tracking (**Going** / **Can't make it**). Coaches and team leads get a quick phone-friendly **Update Event** screen to mark pitch swaps, time changes, or cancellations with a clear **"Changed from XPS"** badge and a plain note for parents.

### Problem Statement
XPS generates baseline club schedules, but last-minute field changes, weather disruptions, and pitch closures often get lost across chat threads or arrive late. Parents need one reliable, phone-friendly source of truth that clearly highlights what changed compared to XPS and tells them whether to dress players for wind, rain, or frost.

---

## Main Features

**GitHub Repository & Issue Tracker:** https://github.com/slowmotionsoundz/hik-today

| Feature | Description | Priority |
| :--- | :--- | :--- |
| Parent Today Schedule | Mobile-first list of upcoming trainings and matches with status badges (`Confirmed`, `Changed from XPS`, `Cancelled`) and coach notes | High |
| Live Hellerup Weather API Hook | Server-side `HellerupWeatherService` calling Open-Meteo (`55.7311, 12.5676`) with 30-minute memory caching to show temperature, wind, and rain on each outdoor session | High |
| Read-Only Schedule JSON API | `GET /api/schedule/today` returning upcoming events and live Hellerup weather in JSON | High |
| Parent Attendance (RSVP) | One-tap `Going` and `Can't make it` buttons with live headcount per event and duplicate-safe updates | High |
| Coach Event Management (CRUD) | Protected `[Authorize(Roles = "Coach,Admin")]` screens to create, update, or delete events and flag XPS mismatches | High |
| Pitch Management (CRUD) | Protected pitch directory tracking venue name, address, surface type, and outdoor weather flag | Medium |
| Role-Based Access Control (RBAC) | ASP.NET Core Identity with registration, login, `Admin`, `Coach`, and `Parent` roles plus `UsersController` role assignment | High |
| Phase 2 XPS `.ics` / Paste-Sync Helper | Import `.ics` calendar feeds or pasted XPS schedule text so baseline sessions load automatically and coaches only edit exceptions | Medium |

---

## User Roles

| Role | Permissions |
| :--- | :--- |
| **Admin** | Full access: manage user accounts, create and assign roles (`UsersController`), manage teams and pitches, create/edit/delete all schedule events |
| **Coach** | Create, update, and delete events (`EventsController`), mark `Changed from XPS` or `Cancelled` status with parent notes, and manage pitches (`PitchesController`) |
| **Parent (User)** | Register and log in, view the `Today` schedule and live Hellerup weather, and submit or update `Going` / `Can't make it` attendance responses |

---

## Technology Stack & Tools

### Backend
* [x] C# (.NET 10)
* [x] ASP.NET Core Web API (`ScheduleApiController`)
* [x] MVC (ASP.NET Core MVC)
* [x] Entity Framework Core (Code-First Migrations)
* [x] Identity
* [ ] Clean Architecture
* [x] Identity / Auth (Role-Based `[Authorize]`)
* [ ] Repository / Unit of Work
* [x] Other: `IMemoryCache` + `HttpClient` for Open-Meteo Weather API

### Frontend
* [x] HTML / CSS (Razor Views + mobile-first custom CSS)
* [x] Bootstrap (Bootstrap 5)
* [ ] Tailwind
* [x] JavaScript
* [ ] TypeScript
* [ ] React
* [ ] Other:

### Database
* [ ] SQL Server
* [x] SQLite (with EF Core relational migrations; portable to SQL Server)
* [ ] PostgreSQL
* [ ] Other:

### AI & Automation (optional)
* [ ] OpenAI API
* [ ] ML.NET
* [x] AI-assisted code generation
* [x] AI-powered testing/debugging

### Dev Tools
* [x] GitHub (Private repository, feature branches, Pull Requests, GitHub Actions CI)
* [x] Postman (and Swagger/curl testing for `/api/schedule/today`)
* [x] Scrum Board (GitHub Projects / Issues)

---

## AI & Development Tools

* **AI Coding Assistants:** Used Antigravity / AI pair programming for UI mockups, scaffolding, EF Core migration setup, and code review while keeping architecture simple and readable.
* **AI Features:** Optional Phase 2 smart parser for pasted XPS schedule text or `.ics` imports to auto-extract event title, pitch, and start/end times.
* **Testing:** Automated xUnit test suite (`HIKToday.Tests`, currently 12 passing tests) covering weather API parsing, caching, error fallback, RSVP updates, event CRUD, JSON API output, and `[Authorize]` role enforcement, run automatically on every PR via GitHub Actions.
* **Deployment:** Configured for 1-click cloud preview via **GitHub Codespaces** (`.devcontainer/devcontainer.json` with automatic port forwarding on 5000/5001) and ready for cloud App Service / container hosting if needed.

---

## Database Planning

| Table / Entity | Purpose |
| :--- | :--- |
| `Teams` | Stores HIK youth teams (`Name`, `AgeGroup`, and `XpsSourceName` for matching XPS schedules) |
| `Pitches` | Stores training and match venues (`Name`, `Address`, `SurfaceType`, `IsOutdoor` weather toggle) |
| `Events` (`ClubEvent`) | Stores training sessions and matches, `Status` (`Confirmed`, `Changed`, `Cancelled`), `XpsOriginalNote`, and `CoachNote` |
| `Attendances` | Stores parent/player `Going` or `NotGoing` responses per event (`ClubEventId`, `UserId`) |
| `AspNetUsers` / `AspNetRoles` | Built-in ASP.NET Core Identity tables for accounts, passwords, and role assignments |

### Database Design & Schema Draft

* **Teams:** `Id (PK)`, `Name`, `AgeGroup`, `XpsSourceName`
* **Pitches:** `Id (PK)`, `Name`, `Address`, `SurfaceType`, `IsOutdoor`
* **Events:** `Id (PK)`, `TeamId (FK)`, `PitchId (FK)`, `Title`, `EventType`, `StartTime`, `EndTime`, `Status`, `XpsOriginalNote`, `CoachNote`
* **Attendances:** `Id (PK)`, `ClubEventId (FK)`, `UserId (FK)`, `PlayerName`, `Response`, `UpdatedAt`
* **AspNetUsers:** `Id (PK)`, `Email`, `UserName`, `PasswordHash`

**Relationships:**
* One `Team` has many `Events` (One-to-Many)
* One `Pitch` hosts many `Events` (One-to-Many)
* One `ClubEvent` has many `Attendances` (One-to-Many)
* One `AspNetUser` has many `Attendances` (One-to-Many)
* `AspNetUsers` and `AspNetRoles` have a Many-to-Many relationship via `AspNetUserRoles`

### Database Schema (ERD)

![HIK Today Normalized Database Schema ERD](/Users/eqeu/.gemini/antigravity/brain/35863f2b-e696-4a8c-a261-e046ba206706/database-erd.svg)

Paste-ready `dbdiagram.io` code is also saved in the repository at `docs/presentation/database-erd.md`:

```dbml
Table Teams {
  Id int [pk, increment]
  Name varchar
  AgeGroup varchar
  XpsSourceName varchar
}

Table Pitches {
  Id int [pk, increment]
  Name varchar
  Address varchar
  SurfaceType varchar
  IsOutdoor bool
}

Table Events {
  Id int [pk, increment]
  TeamId int [ref: > Teams.Id]
  PitchId int [ref: > Pitches.Id]
  Title varchar
  EventType varchar
  StartTime datetime
  EndTime datetime
  Status varchar
  XpsOriginalNote varchar
  CoachNote varchar
}

Table Attendances {
  Id int [pk, increment]
  ClubEventId int [ref: > Events.Id]
  UserId varchar [ref: > AspNetUsers.Id]
  PlayerName varchar
  Response varchar
  UpdatedAt datetime
}

Table AspNetUsers {
  Id varchar [pk]
  Email varchar
}
```

---

## UI/UX Planning

| Page | Purpose |
| :--- | :--- |
| **Today (Home Page)** | Mobile-first feed of upcoming sessions, `Changed from XPS` badges, coach notes, live Hellerup weather pills, and `Going` / `Can't make it` buttons |
| **Update Event / New Event** | Coach-only quick form with 3-state status selector (`Confirmed`, `Changed`, `Cancelled`), pitch dropdown, times, and parent note |
| **Pitches** | Coach-only list and add/remove screen for HIK and away venues |
| **Login / Register** | Built-in ASP.NET Core Identity pages for parent and coach accounts |
| **Users & Roles** | Role management screen to create roles and assign users via `RoleManager` and `UserManager` |

---

## Weekly Development Plan

### Week 1: Foundation, Weather API & Core Schedule
| Task | Responsible Person | Status |
| :--- | :--- | :--- |
| Set up private GitHub repo, CI workflow, Codespaces, and EF Core schema | [Your Name] | Completed |
| Build `HellerupWeatherService` (Open-Meteo API + 30-min cache) and `/api/schedule/today` | [Your Name] | Completed |
| Build Parent `Today` view, Coach `Update Event` / `Pitches` CRUD, and Identity roles | [Your Name] | Completed |
| Write 12 xUnit tests and save presentation ERD + phone mockups | [Your Name] | Completed |

### Week 2: XPS Sync, Multi-Team Filters & Polish
| Task | Responsible Person | Status |
| :--- | :--- | :--- |
| Add Phase 2 `.ics` calendar import and paste-sync helper for XPS schedules | [Your Name] | Planned |
| Add team filter (e.g., U12 Boys, U11) and parent child-name display on RSVPs | [Your Name] | Planned |
| Seed demo Coach and Parent instructions for testing and lock down `UsersController` to `Admin` | [Your Name] | Planned |
| Expand xUnit tests for `.ics` import and role-restricted pages | [Your Name] | Planned |

### Week 3: Testing, Documentation & Final Presentation
| Task | Responsible Person | Status |
| :--- | :--- | :--- |
| End-to-end mobile testing in GitHub Codespaces on phone | [Your Name] | Planned |
| Finalize `README.md`, setup instructions, and screenshots | [Your Name] | Planned |
| Prepare 15 to 20 minute presentation deck using saved ERD and mockups | [Your Name] | Planned |
