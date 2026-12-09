# Graph Report - /Users/eqeu/Desktop/HIKToday  (2026-12-08)

## Corpus Check
- 47 files · ~84,958 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 247 nodes · 307 edges · 39 communities detected
- Extraction: 84% EXTRACTED · 16% INFERRED · 0% AMBIGUOUS · INFERRED: 49 edges (avg confidence: 0.8)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- [[_COMMUNITY_Community 0|Community 0]]
- [[_COMMUNITY_Community 1|Community 1]]
- [[_COMMUNITY_Community 2|Community 2]]
- [[_COMMUNITY_Community 3|Community 3]]
- [[_COMMUNITY_Community 4|Community 4]]
- [[_COMMUNITY_Community 5|Community 5]]
- [[_COMMUNITY_Community 6|Community 6]]
- [[_COMMUNITY_Community 7|Community 7]]
- [[_COMMUNITY_Community 8|Community 8]]
- [[_COMMUNITY_Community 9|Community 9]]
- [[_COMMUNITY_Community 10|Community 10]]
- [[_COMMUNITY_Community 11|Community 11]]
- [[_COMMUNITY_Community 12|Community 12]]
- [[_COMMUNITY_Community 13|Community 13]]
- [[_COMMUNITY_Community 14|Community 14]]
- [[_COMMUNITY_Community 15|Community 15]]
- [[_COMMUNITY_Community 16|Community 16]]
- [[_COMMUNITY_Community 17|Community 17]]
- [[_COMMUNITY_Community 18|Community 18]]
- [[_COMMUNITY_Community 19|Community 19]]
- [[_COMMUNITY_Community 20|Community 20]]
- [[_COMMUNITY_Community 21|Community 21]]
- [[_COMMUNITY_Community 22|Community 22]]
- [[_COMMUNITY_Community 23|Community 23]]
- [[_COMMUNITY_Community 24|Community 24]]
- [[_COMMUNITY_Community 25|Community 25]]
- [[_COMMUNITY_Community 26|Community 26]]
- [[_COMMUNITY_Community 27|Community 27]]
- [[_COMMUNITY_Community 28|Community 28]]
- [[_COMMUNITY_Community 29|Community 29]]
- [[_COMMUNITY_Community 30|Community 30]]
- [[_COMMUNITY_Community 31|Community 31]]
- [[_COMMUNITY_Community 32|Community 32]]
- [[_COMMUNITY_Community 33|Community 33]]
- [[_COMMUNITY_Community 34|Community 34]]
- [[_COMMUNITY_Community 35|Community 35]]
- [[_COMMUNITY_Community 36|Community 36]]
- [[_COMMUNITY_Community 37|Community 37]]
- [[_COMMUNITY_Community 38|Community 38]]

## God Nodes (most connected - your core abstractions)
1. `ScheduleAndEventsTests` - 27 edges
2. `XpsScheduleSyncService` - 15 edges
3. `EventsController` - 12 edges
4. `HomeController` - 9 edges
5. `TeamsAndRosterTests` - 8 edges
6. `TeamsController` - 7 edges
7. `UsersController` - 7 edges
8. `HellerupWeatherService` - 7 edges
9. `XpsImportTests` - 7 edges
10. `PitchesController` - 6 edges

## Surprising Connections (you probably didn't know these)
- `HomeController` --inherits--> `Controller`  [EXTRACTED]
  /Users/eqeu/Desktop/HIKToday/HIKToday.Web/Controllers/HomeController.cs →   _Bridges community 2 → community 7_
- `EventsController` --inherits--> `Controller`  [EXTRACTED]
  /Users/eqeu/Desktop/HIKToday/HIKToday.Web/Controllers/EventsController.cs →   _Bridges community 2 → community 5_
- `UsersController` --inherits--> `Controller`  [EXTRACTED]
  /Users/eqeu/Desktop/HIKToday/HIKToday.Web/Controllers/UsersController.cs →   _Bridges community 2 → community 0_
- `HellerupWeatherService` --inherits--> `IWeatherService`  [EXTRACTED]
  /Users/eqeu/Desktop/HIKToday/HIKToday.Web/Services/HellerupWeatherService.cs →   _Bridges community 9 → community 3_
- `ScheduleAndEventsTests` --inherits--> `IDisposable`  [EXTRACTED]
  /Users/eqeu/Desktop/HIKToday/HIKToday.Tests/ScheduleAndEventsTests.cs →   _Bridges community 0 → community 1_

## Communities

### Community 0 - "Community 0"
Cohesion: 0.15
Nodes (2): ScheduleAndEventsTests, UsersController

### Community 1 - "Community 1"
Cohesion: 0.14
Nodes (4): IDisposable, IXpsScheduleSyncService, XpsImportTests, XpsScheduleSyncService

### Community 2 - "Community 2"
Cohesion: 0.12
Nodes (3): Controller, PitchesController, TeamsController

### Community 3 - "Community 3"
Cohesion: 0.12
Nodes (7): ITempDataProvider, IWeatherService, FakeWeatherService, StubTempDataProvider, FakeWeatherService, StubTempDataProvider, StubTempDataProvider

### Community 4 - "Community 4"
Cohesion: 0.12
Nodes (7): CreateIdentitySchema, HIKToday.Web.Data.Migrations, AddHikScheduleSchema, HIKToday.Web.Data.Migrations, AddAttendanceUserForeignKey, HIKToday.Web.Data.Migrations, Migration

### Community 5 - "Community 5"
Cohesion: 0.16
Nodes (2): EventsController, TeamsAndRosterTests

### Community 6 - "Community 6"
Cohesion: 0.16
Nodes (5): ControllerBase, HellerupWeatherServiceTests, StubHttpMessageHandler, HttpMessageHandler, ScheduleApiController

### Community 7 - "Community 7"
Cohesion: 0.21
Nodes (2): HomeController, ScheduleDateFormatter

### Community 8 - "Community 8"
Cohesion: 0.18
Nodes (5): InputModel, LoginModel, PageModel, InputModel, RegisterModel

### Community 9 - "Community 9"
Cohesion: 0.33
Nodes (3): HellerupWeatherService, OpenMeteoHourly, OpenMeteoResponse

### Community 10 - "Community 10"
Cohesion: 0.36
Nodes (2): BackgroundService, XpsDailyAutoSyncHostedService

### Community 11 - "Community 11"
Cohesion: 0.33
Nodes (1): IXpsScheduleSyncService

### Community 12 - "Community 12"
Cohesion: 0.6
Nodes (1): DbInitializer

### Community 13 - "Community 13"
Cohesion: 0.4
Nodes (3): ApplicationDbContextModelSnapshot, HIKToday.Web.Data.Migrations, ModelSnapshot

### Community 14 - "Community 14"
Cohesion: 0.5
Nodes (2): ApplicationDbContext, IdentityDbContext

### Community 15 - "Community 15"
Cohesion: 0.5
Nodes (2): AddAttendanceUserForeignKey, HIKToday.Web.Data.Migrations

### Community 16 - "Community 16"
Cohesion: 0.5
Nodes (2): CreateIdentitySchema, HIKToday.Web.Data.Migrations

### Community 17 - "Community 17"
Cohesion: 0.5
Nodes (2): AddHikScheduleSchema, HIKToday.Web.Data.Migrations

### Community 18 - "Community 18"
Cohesion: 0.67
Nodes (2): EventCardViewModel, TodayScreenViewModel

### Community 19 - "Community 19"
Cohesion: 0.67
Nodes (2): EventDetailsViewModel, RosterRowViewModel

### Community 20 - "Community 20"
Cohesion: 0.67
Nodes (2): ImportPreviewRow, ImportScheduleViewModel

### Community 21 - "Community 21"
Cohesion: 0.67
Nodes (2): TeamCardViewModel, TeamsIndexViewModel

### Community 22 - "Community 22"
Cohesion: 0.67
Nodes (2): ScheduleEventDto, WeatherSummaryDto

### Community 23 - "Community 23"
Cohesion: 0.67
Nodes (1): IWeatherService

### Community 24 - "Community 24"
Cohesion: 1.0
Nodes (1): Attendance

### Community 25 - "Community 25"
Cohesion: 1.0
Nodes (1): Team

### Community 26 - "Community 26"
Cohesion: 1.0
Nodes (1): ErrorViewModel

### Community 27 - "Community 27"
Cohesion: 1.0
Nodes (1): ClubEvent

### Community 28 - "Community 28"
Cohesion: 1.0
Nodes (1): Pitch

### Community 29 - "Community 29"
Cohesion: 1.0
Nodes (1): WeatherPillViewModel

### Community 30 - "Community 30"
Cohesion: 1.0
Nodes (1): UpdateEventViewModel

### Community 31 - "Community 31"
Cohesion: 1.0
Nodes (0): 

### Community 32 - "Community 32"
Cohesion: 1.0
Nodes (0): 

### Community 33 - "Community 33"
Cohesion: 1.0
Nodes (0): 

### Community 34 - "Community 34"
Cohesion: 1.0
Nodes (0): 

### Community 35 - "Community 35"
Cohesion: 1.0
Nodes (0): 

### Community 36 - "Community 36"
Cohesion: 1.0
Nodes (0): 

### Community 37 - "Community 37"
Cohesion: 1.0
Nodes (0): 

### Community 38 - "Community 38"
Cohesion: 1.0
Nodes (0): 

## Knowledge Gaps
- **28 isolated node(s):** `InputModel`, `InputModel`, `Attendance`, `Team`, `ErrorViewModel` (+23 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **Thin community `Community 24`** (2 nodes): `Attendance`, `Attendance.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 25`** (2 nodes): `Team`, `Team.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 26`** (2 nodes): `ErrorViewModel`, `ErrorViewModel.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 27`** (2 nodes): `ClubEvent`, `ClubEvent.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 28`** (2 nodes): `Pitch`, `Pitch.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 29`** (2 nodes): `WeatherPillViewModel.cs`, `WeatherPillViewModel`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 30`** (2 nodes): `UpdateEventViewModel`, `UpdateEventViewModel.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 31`** (1 nodes): `Program.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 32`** (1 nodes): `HIKToday.Web.GlobalUsings.g.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 33`** (1 nodes): `HIKToday.Web.RazorAssemblyInfo.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 34`** (1 nodes): `HIKToday.Web.MvcApplicationPartsAssemblyInfo.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 35`** (1 nodes): `HIKToday.Web.AssemblyInfo.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 36`** (1 nodes): `site.js`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 37`** (1 nodes): `HIKToday.Tests.AssemblyInfo.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 38`** (1 nodes): `HIKToday.Tests.GlobalUsings.g.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ScheduleAndEventsTests` connect `Community 0` to `Community 1`, `Community 2`, `Community 3`, `Community 5`, `Community 6`, `Community 7`, `Community 10`?**
  _High betweenness centrality (0.133) - this node is a cross-community bridge._
- **Why does `EventsController` connect `Community 5` to `Community 1`, `Community 2`?**
  _High betweenness centrality (0.096) - this node is a cross-community bridge._
- **Why does `HellerupWeatherService` connect `Community 9` to `Community 3`?**
  _High betweenness centrality (0.038) - this node is a cross-community bridge._
- **What connects `InputModel`, `InputModel`, `Attendance` to the rest of the system?**
  _28 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Community 1` be split into smaller, more focused modules?**
  _Cohesion score 0.14 - nodes in this community are weakly interconnected._
- **Should `Community 2` be split into smaller, more focused modules?**
  _Cohesion score 0.12 - nodes in this community are weakly interconnected._
- **Should `Community 3` be split into smaller, more focused modules?**
  _Cohesion score 0.12 - nodes in this community are weakly interconnected._