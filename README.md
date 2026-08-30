# Sonora

Ad-free, multi-source music app. Backend is ASP.NET Core 8; mobile is Flutter in `mobile/`.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or a later SDK that can target `net8.0`)
- [Docker](https://docs.docker.com/get-docker/) with Compose
- [Flutter 3.x](https://docs.flutter.dev/get-started/install) for the mobile app

## Run locally

From the repository root, start PostgreSQL 16 (pgvector) and Redis:

```bash
docker compose up -d
```

Postgres is on `localhost:5432` (`sonora` / `sonora` / database `sonora`). Redis is on `localhost:6379`.

Then run the API:

```bash
dotnet run --project backend/src/Sonora.Api/Sonora.Api.csproj
```

The API listens on `http://localhost:5000` by default.

## Solution layout

See `backend/Sonora.sln`. Domain has no project references; Application and Sources sit on Domain via Application; the API references Application, Infrastructure, and Sources.
