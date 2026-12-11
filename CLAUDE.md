# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

Snap.Hutao.Server is the backend for the Hutao (胡桃) Genshin Impact client. It is a .NET 11 ASP.NET Core Web API application that also hosts the Hutao Cloud Next.js frontend. Code comments and commit messages are largely written in Chinese.

The client-facing public API (patch mirror, static resources, wallpapers, Enka proxy, client feature files) lives in a separate repository, `Snap.Hutao.API`. This repository only contains the main server (`homa`).

See `AGENTS.md` at the repo root for additional agent-facing conventions (it is authoritative for controller-doc and copyright rules).

## Build & run

All commands run from the repo root. The solution file is `src/Snap.Hutao.Server/Snap.Hutao.Server.sln`.

```bash
# Build the solution
dotnet build src/Snap.Hutao.Server/Snap.Hutao.Server.sln

# Run the server
dotnet run --project src/Snap.Hutao.Server/Snap.Hutao.Server/Snap.Hutao.Server.csproj

# Run tests
dotnet test src/Snap.Hutao.Server/Snap.Hutao.Server.Tests/Snap.Hutao.Server.Tests.csproj
```

- The server listens on `http://localhost:5076`; Swagger UI is served at `/doc` (not `/swagger`).
- The docker-compose stack (`src/Snap.Hutao.Server/docker-compose.yml`) runs `homa-server` (5076) and `redis`, and builds the Next.js frontend from `src/Snap.Hutao.Server/frontend`.
- The solution contains the web app, `Snap.Hutao.Server.Tests`, and the frontend assets.

### EF Core migrations

Both EF Core contexts (`AppDbContext` and `MetadataDbContext`) live in `Snap.Hutao.Server/Model/Context`. Migrations live in the `Snap.Hutao.Server/Migrations` folder and drive the main project. Design-time factories (`DesignTimeAppDbContextFactory` / `DesignTimeMetadataDbContextFactory`) load `.env` first, then read optional `appsettings.json` and environment variables. Place `.env` at `src/Snap.Hutao.Server/.env` (or set `DOTNET_ENV_FILE`) before running migrations.

```bash
cd src/Snap.Hutao.Server/Snap.Hutao.Server
dotnet ef migrations add <Name> --context AppDbContext
dotnet ef migrations add <Name> --context MetadataDbContext
```

Migrations are applied at startup by `Program.MigrateDatabase`.

## Architecture

### Solution layout

The solution contains the main project `Snap.Hutao.Server` (single-project folder layout) and the `Snap.Hutao.Server.Tests` xUnit project:

- `Controller/` — Passport, desktop authorization, GachaLog upload/statistics/export, Spiral Abyss (深渊) and Role Combat (剧演) statistics, Redeem codes, Announcements, Afdian/GitHub webhooks, Hutao Cloud web portal APIs, Telemetry, and maintenance endpoints.
- `Service/` — business services used by the controllers, including web portal, desktop auth, Turnstile and client user-agent policy.
- `Job/` — Quartz background jobs (statistics refresh, record cleanup, desktop token cleanup, Fufu UID ban refresh, metadata refresh).
- `Model/` — the data/domain layer: EF Core entities, both `DbContext`s, DTOs and response models.
- `Migrations/` — EF Core migrations.
- `Core/` — async primitives and helpers (including `DotEnvConfiguration`).
- `Extension/` — extension methods over `DbSet`, collections, numbers, and semaphores.
- `Option/` — strongly typed configuration bound from the `App` configuration section.
- `wwwroot/` — legacy static assets; the current web UI is built from `frontend/` into `wwwroot` by Docker.

### Data layer

Two MySQL databases, configured independently:

- `PrimaryMysql8` — `AppDbContext` (business data). Derives from `IdentityDbContext<HutaoUser, IdentityRole<int>, int>`.
- `MetadataMysql8` — `MetadataDbContext` (read-only game metadata, many `Metadata*` entities).

Redis is used for caching/rate-limiting. `AppDbContext` and `MetadataDbContext` are registered with `AddDbContextPool`.

### Cross-cutting

- **Auth**: JWT Bearer via `Microsoft.AspNetCore.Authentication.JwtBearer` with `ValidIssuer` `homa.snaphutaorp.org`; the signing key is derived from `AppOptions.JwtRaw`. Identity Core is used with a relaxed password policy.
- **Response envelope**: controllers return `Response` / `Response<T>` (in `Model/Response`), serialized with a `retcode` + `message` (+ optional `data`) shape. Business error codes are the `ReturnCode` enum; `0` = success. Do not return raw entities directly.
- **Configuration**: settings are passed through `.env` (loaded by `Core/DotEnvConfiguration` into process environment variables before the host is built). Keys use the standard environment-variable format: `ConnectionStrings__PrimaryMysql8`, `App__JwtRaw`, `App__Smtp__Password`, etc. Nested options use double underscores (`App__Afdian__UserId`). Real environment variables take precedence over `.env`. `.env` is gitignored — never commit it; keep `.env.example` up to date.
- **Background jobs**: Quartz scheduled jobs are registered in `Program.cs`.
- **Observability**: Sentry is wired in via `UseSentry` + `AddSentryTunneling` (DSN hardcoded in `Program.cs`).

## Conventions

- **StyleCop analyzers are enforced** (with `stylecop.json` and `.editorconfig`). Every C# file must begin with the copyright header:
  ```csharp
  // Copyright (c) DGP Studio. All rights reserved.
  // Licensed under the MIT license.
  ```
  Do not remove or alter existing headers. `.editorconfig` silences many StyleCop rules — don't re-enable them casually.
- **Public controller actions must carry `[SwaggerOperation]`** with `Summary` and `Description` (see `AGENTS.md`). `Description` should be a multiline raw string describing the request/query fields and caller caveats, without leaking internal details. Avoid duplicating XML `<summary>` comments when the attribute already documents the action.
- `using` directives are placed outside the namespace; file-scoped namespaces are preferred.
- Keep the single-project folder convention: controllers in `Controller`, options in `Option`, services in `Service`, entities/DTOs in `Model`.
