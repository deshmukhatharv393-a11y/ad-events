# adEvents - Event Management System

A full-stack event registration system for XYZ Events Pvt Ltd. It replaces Excel, email and Teams with role-based login, event management, capacity-controlled bookings and reports.

- **Live URL:** _to be added after Azure deployment_
- **API docs:** `/swagger` on the running app

## Features

| Role | Can do |
|---|---|
| Participant | Register and sign in, browse published events, book a seat, join the waitlist, cancel, see booking history |
| Event Organiser | Create, edit, publish and cancel own events, see who booked, view reports for own events |
| Super Admin | Everything above for all events, plus list users and change roles |

Problems solved from the brief:
- **Duplicate registrations:** a service check, backed by a filtered unique index on (event, user) for active bookings.
- **Capacity control:** the seat count and the insert run in a Serializable transaction. A full event puts new bookings on the waitlist.
- **Secure login and roles:** ASP.NET Identity (password hashing), JWT bearer tokens, role-based authorisation on every endpoint.
- **Tracking and reports:** per-event confirmed, waitlisted and cancelled counts and fill percentage.

## Architecture (Clean Architecture)

    src/
      adEvents.Domain          entities, enums, business rules (no dependencies)
      adEvents.Application     services, interfaces, DTOs, exceptions
      adEvents.Infrastructure  EF Core, Identity, repositories, Unit of Work, notifications
      adEvents.Api             controllers, JWT setup, exception handler, React frontend (wwwroot)
    tests/
      adEvents.Tests           unit tests with in-memory fakes

Dependencies point inward: Api and Infrastructure depend on Application, and Application depends on Domain. Application defines interfaces (for example `IBookingRepository`) and Infrastructure implements them.

**Tech:** ASP.NET Core 8 Web API, EF Core 8, SQL Server (Azure SQL in production), ASP.NET Identity, JWT, React 18 (CDN), xUnit, GitHub Actions, Azure App Service.

## Run locally

Prerequisites: .NET 8 SDK, Docker.

    docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<YourStrong#Pass1>" -p 1433:1433 --name adevents-sql -d mcr.microsoft.com/mssql/server:2022-latest

Create `src/adEvents.Api/appsettings.Development.json` (it is git-ignored):

    {
      "DatabaseProvider": "SqlServer",
      "ConnectionStrings": {
        "Default": "Server=localhost,1433;Database=AdEvents;User Id=sa;Password=<YourStrong#Pass1>;TrustServerCertificate=True"
      },
      "Jwt": { "Key": "<at least 32 random characters>" },
      "SeedAdmin": { "Email": "admin@adevents.com", "Password": "<admin password>" }
    }

Then:

    dotnet ef database update --project src/adEvents.Infrastructure --startup-project src/adEvents.Api
    dotnet run --project src/adEvents.Api

Open `http://localhost:5087/` for the app and `/swagger` for the API. On first start the app seeds the three roles, the admin account and five categories.

## Tests

    dotnet test abEvents.sln

20 unit tests cover event publish and cancel rules, seat counting, and the booking rules (capacity, waitlist, duplicates, cancellation ownership, organiser access).

## CI/CD

`.github/workflows/ci.yml` restores, builds in Release, runs the tests and publishes the API as an artifact on every pull request and on pushes to `develop`. A failing test fails the run. Branches: `main` (release) and `develop` (integration), with feature branches merged by pull request.

## Design decisions and known limitations

Chosen to fit the project timeline:
- **Notifications** are written to the application log (`INotificationService`); real email can replace the implementation without touching the booking code.
- **Waitlist** is a booking status. There is no automatic promotion when a seat is freed.
- **Password reset and profile update** are not implemented (ASP.NET Identity token providers are already registered, so they are the next feature).
- **Frontend** is React loaded from a CDN with in-browser Babel and no build step. A Vite build is the next step for production.
- **Token storage** is `sessionStorage`; HttpOnly cookies or refresh tokens would be safer.
- **Reports** query the database from the controller; the cleaner version moves them into the Application layer.
- **Tests** cover business rules with fakes. The SQL transaction and unique index are not covered by automated tests; integration tests are the next addition.
- A role change takes effect when the user signs in again, because the role is a claim in the token.
