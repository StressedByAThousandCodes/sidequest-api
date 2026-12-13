# SideQuest API

Backend for SideQuest, a free mobile app that turns the real world into a game map. The whole map starts hidden, and entering an area reveals it.

Built with ASP.NET Core (.NET 10) as a **modular monolith** using **Domain-Driven Design**. The mobile app lives in the `sidequest-app` repository.

## Structure

```
src/
  SideQuest.Api/            Host: startup, wiring of modules
  BuildingBlocks/           Small shared base types (Entity, Result, domain events)
  Modules/
    Identity/               Users and sign-in
    Geography/              Areas and boundaries
      (each module has Domain, Application, Infrastructure and Api projects)
tests/                      Unit, integration, architecture and host tests
```

Rules enforced by the architecture tests:
- Dependencies point inward: Domain has no database or outer-layer dependencies.
- Modules never depend on each other's internals.

## Requirements

- .NET 10 SDK
- PostgreSQL (Postgres.app works well on a Mac)
- EF Core tool: `dotnet tool install --global dotnet-ef --version 10.0.0`

EF Core and Npgsql packages are pinned to 10.x. The latest releases target .NET 11 and will not install on .NET 10.

## First-time setup

1. Create the databases:

   ```
   createdb sidequest
   createdb sidequest_test
   ```

2. Store the development connection string in user secrets (it is never committed). Replace `your-username` with your database user:

   ```
   dotnet user-secrets set "ConnectionStrings:SideQuest" "Host=localhost;Port=5432;Database=sidequest;Username=your-username" --project src/SideQuest.Api
   ```

3. Create the tables:

   ```
   dotnet ef database update --project src/Modules/Identity/SideQuest.Modules.Identity.Infrastructure --startup-project src/SideQuest.Api --context IdentityDbContext
   ```

## Run

```
dotnet run --project src/SideQuest.Api
```

To reach the API from a phone on the same Wi-Fi, listen on all interfaces:

```
dotnet run --project src/SideQuest.Api --urls http://0.0.0.0:5066
```

Check it: `http://localhost:5066/health` should return `{"status":"ok"}`.

## Development sign-in

`POST /auth/dev-sign-in` signs a user in **without verifying any token**. It is mapped only when the environment is Development, and a host test proves it returns 404 in Production. It will be replaced by real Apple and Google sign-in before any release.

## Tests

Run each project on its own (the combined summary can under-count). The integration and host tests need PostgreSQL running and use the `sidequest_test` database. Set `SIDEQUEST_TEST_CONNECTION` to override its connection string.

```
dotnet test tests/SideQuest.ArchitectureTests
dotnet test tests/Modules/Geography/SideQuest.Modules.Geography.Tests
dotnet test tests/Modules/Identity/SideQuest.Modules.Identity.Tests
dotnet test tests/Modules/Identity/SideQuest.Modules.Identity.IntegrationTests
dotnet test tests/SideQuest.Api.Tests
```

## Adding a migration

```
dotnet ef migrations add <Name> --project src/Modules/Identity/SideQuest.Modules.Identity.Infrastructure --startup-project src/SideQuest.Api --context IdentityDbContext --output-dir Persistence/Migrations
```