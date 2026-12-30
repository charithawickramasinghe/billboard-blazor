# Digital Billboard --- Digital Signage SaaS

`billboard_app` is a multi-tenant digital signage platform designed to help companies manage digital displays across multiple outlets from a central web application. The platform is intended for restaurants, retail stores, hotels, offices and other businesses.

**Status:** In development --- Company, Outlet and Screen Management completed; multi-tenant user authorization is in the design phase.

## Features

### Implemented

-   ASP.NET Core Identity authentication and Platform Admin authorization.
-   Company management: create, edit, activate, deactivate, search, filter and paginate.
-   Outlet management: company-scoped outlets, IANA time zones and configurable screen allocation limits.
-   Screen management: registration, editing, orientation, optional resolution, administrative status, search, filtering and pagination.
-   Transactional screen allocation enforcement, including concurrent registrations and capacity changes.
-   Platform Admin dashboard with company, outlet, screen and capacity statistics.
-   PostgreSQL relational constraints and tenant-safe company/outlet/screen relationships.

### Planned

-   Company administrators and outlet-scoped users with granular permissions.
-   Secure account provisioning, account deactivation enforcement and removal of public registration.
-   Image and video uploads, shared company media libraries and object storage.
-   Reusable playlists and screen assignments.
-   Time-zone-aware scheduling, recurring schedules, date ranges, priority rules and default playlists.
-   Device pairing, revocable player credentials, heartbeat monitoring and online/offline reporting.
-   Offline-capable playback with local content caching and synchronization.
-   Audit logging, playback analytics and subscription management.

## Technology stack

  -------------------------------------------------------------------------------------------------
  Component                           Technology
  ----------------------------------- -------------------------------------------------------------
  Runtime                             .NET 10

  Language                            C#

  Web application                     Blazor Web App --- Interactive Server

  Authentication                      ASP.NET Core Identity

  Data access                         Entity Framework Core / Npgsql

  Database                            PostgreSQL 18

  UI                                  Bootstrap

  Development tools                   JetBrains Rider, DBeaver Community

  Object storage (planned)            Cloudflare R2

  UI component library (planned)      MudBlazor

  Player (planned)                    Separate offline-capable client; technology to be finalized
  -------------------------------------------------------------------------------------------------

## Architecture

The application follows a modular monolith architecture. Business services separate application logic from Razor components and use `IDbContextFactory<ApplicationDbContext>` to create database contexts for individual operations. ASP.NET Core Identity manages user authentication.

``` text
Blazor UI / Identity Razor Pages
             |
             v
Business services and authorization
             |
             v
Entity Framework Core / Npgsql
             |
             v
PostgreSQL
```

The planned player client will communicate with the server through authenticated endpoints and cache content locally for offline playback.

### Tenant hierarchy

``` text
Platform
  +-- Company (tenant)
        +-- Outlet
        |     +-- Screen
        |     +-- Screen
        +-- Outlet
        |     +-- Screen
        +-- Company users (planned)
        +-- Media library (planned)
        +-- Playlists and schedules (planned)
```

Companies share a PostgreSQL database. Tenant ownership is represented by `CompanyId`. Composite foreign keys prevent screens from referencing outlets belonging to another company. Future user permissions will apply equivalent tenant-safe constraints.

### Screen allocation and status

Every registered screen consumes one allocated slot, including inactive, offline and unpaired screens. The Platform Admin controls each outlet's `MaxScreens`. Registration is rejected when capacity is exhausted or the parent company or outlet is inactive. Capacity cannot be reduced below the registered screen count through the application service.

Screen registration and allocation changes use PostgreSQL transactions and row locks to coordinate concurrent operations. Direct database writes can bypass service-level capacity rules.

Effective screen status is determined by the company, outlet and screen all being active. Administrative status is separate from connectivity. Deactivating a parent does not overwrite its children's individual status flags. Actual player-side suspension and heartbeat monitoring are not implemented yet.

## Project structure

``` text
billboard_app/                  # Solution directory
  billboard_app/                # Application project
    billboard_app.csproj
    Program.cs
    Components/
      Layout/
      Pages/
        Admin/
          Dashboard.razor
          Companies/
          Outlets/
          Screens/
      Routes.razor
    Data/
      ApplicationDbContext.cs
      ApplicationUser.cs
      IdentitySeeder.cs
      Concurrency/
      Entities/
      Enums/
      Migrations/
    Security/
      ApplicationRoles.cs
    Services/
      Common/
      Companies/
      Dashboard/
      Outlets/
      Screens/
    Utilities/
      TimeZoneHelper.cs
    Pages/
      Shared/
    wwwroot/
```

## Getting started

### Prerequisites

-   .NET 10 SDK (development environment uses 10.0.300).
-   PostgreSQL 18 running locally or on an accessible development server.
-   EF Core CLI (`dotnet-ef`, compatible with EF Core 10).
-   Git and an IDE or editor. Rider and DBeaver are recommended but optional.

### 1. Open the project

Clone the repository using its actual repository URL, then navigate to the directory containing `billboard_app.csproj`. From the solution directory:

``` bash
cd billboard_app
dotnet restore
```

Check the SDK and EF CLI:

``` bash
dotnet --version
dotnet ef --version
```

If the EF CLI is missing, install it:

``` bash
dotnet tool install --global dotnet-ef --version '10.*'
```

### 2. Configure PostgreSQL

Using a PostgreSQL administrator account, create a development login and database if they do not already exist. Replace the password placeholder with a strong local password.

``` sql
CREATE ROLE billboard_user WITH LOGIN PASSWORD 'REPLACE_WITH_LOCAL_PASSWORD';
CREATE DATABASE billboard_db OWNER billboard_user;
```

Run the commands outside an explicit transaction. Do not use the PostgreSQL superuser as the application's normal database login.

### 3. Configure application secrets

From the application project directory, initialize user secrets if not already initialized:

``` bash
dotnet user-secrets init
```

Configure the development connection string:

``` bash
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' 'Host=localhost;Port=5432;Database=billboard_db;Username=billboard_user;Password=REPLACE_WITH_LOCAL_PASSWORD'
```

Never commit actual passwords, connection strings containing credentials, bootstrap credentials or device secrets to Git. User Secrets is for local development, not production secret storage.

### 4. Apply database migrations

``` bash
dotnet ef database update
```

Use the existing migrations to initialize the database. Do not create a new initial migration or delete migration history.

### 5. Provision the first Platform Admin

The project includes `IdentitySeeder.SeedPlatformAdminAsync` for initial development provisioning. Its startup invocation was removed after the first administrator was created.

For a fresh development database only, configure `PlatformAdmin:Email` and `PlatformAdmin:Password` using User Secrets, temporarily invoke `await IdentitySeeder.SeedPlatformAdminAsync(app.Services, app.Configuration);` after role seeding in `Program.cs`, and start the application. After successful provisioning, stop the application, remove the temporary invocation, and remove the bootstrap password:

``` bash
dotnet user-secrets remove 'PlatformAdmin:Password'
```

Keep the normal role seeder enabled. Do not promote arbitrary existing accounts or leave bootstrap provisioning enabled in production.

### 6. Build and run

``` bash
dotnet build
dotnet run
```

Open the local URL printed by ASP.NET Core. Sign in at `/Identity/Account/Login` and navigate to `/admin/dashboard`.

## Application routes

  ---------------------------------------------------------------------------------------------------------------
  Route                                                                       Purpose
  --------------------------------------------------------------------------- -----------------------------------
  `/Identity/Account/Login`                                                   Identity sign-in

  `/admin/dashboard`                                                          Platform overview

  `/admin/companies`                                                          Company listing

  `/admin/companies/create`                                                   Create company

  `/admin/companies/edit/{id}`                                                Edit company

  `/admin/companies/{companyId}/outlets`                                      Company outlets

  `/admin/companies/{companyId}/outlets/create`                               Create outlet

  `/admin/companies/{companyId}/outlets/edit/{outletId}`                      Edit outlet

  `/admin/companies/{companyId}/outlets/{outletId}/screens`                   Outlet screens

  `/admin/companies/{companyId}/outlets/{outletId}/screens/create`            Register screen

  `/admin/companies/{companyId}/outlets/{outletId}/screens/edit/{screenId}`   Edit screen
  ---------------------------------------------------------------------------------------------------------------

All current business administration routes require Platform Admin authorization.

## Database

Core tables include `public."Company"`, `public.outlets`, `public.screens`, ASP.NET Core Identity tables and `__EFMigrationsHistory`.

To create a migration after a deliberate model change:

``` bash
dotnet ef migrations add DescriptiveMigrationName --output-dir Data/Migrations
dotnet ef database update
```

Review generated migrations before applying them. Back up important databases before schema changes. Production migration execution should be managed separately from normal application startup.

## Authorization and security

The current application uses the `PlatformAdmin`, `RestaurantAdmin` and `RestaurantUser` Identity roles. Existing management services are restricted to Platform Admin. The latter two roles are legacy names and are planned to be renamed to `CompanyAdmin` and `CompanyUser`, preserving role IDs and assignments.

  -------------------------------------------------------------------------------------------------------------------------
  Planned role                        Scope
  ----------------------------------- -------------------------------------------------------------------------------------
  PlatformAdmin                       Platform-wide administration, account provisioning and commercial allocation limits

  CompanyAdmin                        Operational access across its own company

  CompanyUser                         Explicitly assigned outlets and permitted operations
  -------------------------------------------------------------------------------------------------------------------------

Planned tenant authorization must resolve company membership from trusted server-side account data, validate current account status and permissions, scope queries by tenant, and deny cross-company access. UI visibility is not an authorization boundary.

**Not production-ready:** public registration and complete account activation enforcement remain outstanding. Existing authentication claims and Blazor circuits must be revalidated when roles, account status or permissions change. Device authentication, audit logging, production secret management and deployment hardening also remain outstanding. Do not expose the development application publicly or onboard tenant users until these controls are implemented and tested.

## Development roadmap

  Milestone                                        Status
  ------------------------------------------------ -----------
  Development environment, database and Identity   Complete
  Platform Admin and protected dashboard           Complete
  Company Management                               Complete
  Outlet Management                                Complete
  Screen Management and dashboard integration      Complete
  Company User Management and outlet permissions   In design
  Media Management                                 Planned
  Playlist Management                              Planned
  Scheduling                                       Planned
  Device pairing and authentication                Planned
  Player application and offline synchronization   Planned
  Reporting, auditing and subscriptions            Planned

## Verification

Current milestones have been verified through local development checks. Automated test coverage has not been established in this README.

Before merging changes, build the application and verify relevant workflows, including authorization, tenant-scoped lookups, capacity enforcement under concurrency, status propagation, dashboard refresh and database consistency. Future tenant functionality must include negative tests for cross-company access, revoked permissions and inactive accounts.

## License

No license has been specified. Confirm the repository's licensing terms before distributing or reusing the software.
