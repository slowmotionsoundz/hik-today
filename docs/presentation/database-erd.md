# HIK Today Presentation Assets and Database ERD

This folder holds the presentation visuals for the HIK Today final project:
- [Final Presentation Deck & Demo Script](./presentation-deck.md)
- [Teams Management Live Screenshot](./hik_teams_live_screenshot.png)
- [Session Details Roster Live Screenshot](./hik_session_details_live_screenshot.png)
- [Users and Roles Live Screenshot](./hik_users_roles_live.png)
- [RSVP Selected State Screenshot](./hik_rsvp_going_green.png)
- [Parent Today Screen Mockup](./parent-today-mockup.jpg)
- [Coach Update Event Screen Mockup](./coach-update-mockup.jpg)
- [Database ERD Illustration (SVG)](./database-erd.svg)

## Database Schema Illustration

![HIK Today Normalized Database Schema ERD](./database-erd.svg)

## Mermaid ERD (Renders on GitHub)

```mermaid
erDiagram
    TEAM ||--o{ CLUBEVENT : "schedules"
    PITCH ||--o{ CLUBEVENT : "hosts"
    CLUBEVENT ||--o{ ATTENDANCE : "tracks"
    ASPNETUSERS ||--o{ ATTENDANCE : "responds"

    TEAM {
        int Id PK
        string Name
        string AgeGroup
        string XpsSourceName
    }

    PITCH {
        int Id PK
        string Name
        string Address
        string SurfaceType
        bool IsOutdoor
    }

    CLUBEVENT {
        int Id PK
        int TeamId FK
        int PitchId FK
        string Title
        string EventType
        datetime StartTime
        datetime EndTime
        string Status
        string XpsOriginalNote
        string CoachNote
    }

    ATTENDANCE {
        int Id PK
        int ClubEventId FK
        string UserId FK "nullable, OnDelete SetNull"
        string VisitorId "guest cookies & starter rosters"
        string PlayerName
        string Response
        datetime UpdatedAt
    }

    ASPNETUSERS {
        string Id PK
        string Email
    }
```

## Paste-Ready `dbdiagram.io` Code (for the Dec 1 Planning Template)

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
  UserId varchar [ref: > AspNetUsers.Id, null]
  VisitorId varchar [null]
  PlayerName varchar
  Response varchar
  UpdatedAt datetime
}

Table AspNetUsers {
  Id varchar [pk]
  Email varchar
}
```
