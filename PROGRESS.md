# Progress

## Completed

- Prompt 1: Repository skeleton (.NET 8 solution, docker-compose, editorconfig, gitignore, README).
- Prompt 2: Domain entities (Track, Artist, User, Playlist, PlayEvent, Feedback) and TextNormalizer with 18 title-normalization cases.
- Prompt 3: EF Core 8 + Npgsql + pgvector, SonoraDbContext, per-entity configurations, InitialCreate migration, AddInfrastructure.
- Prompt 4: DatabaseBootstrapper auto-selects local Postgres/Redis or Docker Compose, applies EF migrations in Development.
- Prompt 5: Minimal API host — Serilog, MediatR, FluentValidation pipeline, error envelope, `/v1` endpoint groups, health, CORS, Swagger in Development.
- Prompt 6: `IMusicSource` abstraction, registry (priority + adFreeOnly), `HttpMusicSource`, `AddSources` with no concrete sources registered.
- Prompt 7: Audius adapter (discovery node cache, search/metadata/stream, Polly retry + circuit breaker, stubbed HTTP tests).
- Prompt 8: Unified search (`GET /v1/search`), `ITrackMatcher`, track upsert, Redis `ICacheService`.

## Current prompt

None. Prompt 8 is done.

## Known issues

- `docs/spec.md` still has no Section 5, Section 8, or Section 3.3. Error envelope and source contracts follow the prompts, not in-repo spec sections.
- Creating the HNSW index inside an EF transaction can fail on some Postgres setups (`CREATE INDEX ... USING hnsw` cannot run in a transaction). If Development auto-migrate errors on that index, rerun with `migrationBuilder.Sql(..., suppressTransaction: true)` for the HNSW index.

## Decisions log

- Target framework is `net8.0` via `backend/Directory.Build.props` (nullable, warnings as errors, implicit usings, latest C#).
- Postgres image is `pgvector/pgvector:pg16` so pgvector is available without a custom Dockerfile.
- Test projects include only the packages needed to run xUnit (`Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`).
- Domain IDs are `Guid`. MusicBrainz IDs and ISRCs are strings (optional).
- `UserPreferences` defaults: AdFreeOnly=true, DownloadOnWifiOnly=true, ExplicitFilter=false, 320 kbps Wi-Fi / 128 kbps cellular.
- `PlayEvent.Completion` is `PlayedMs / TrackMs` clamped to [0, 1].
- `TextNormalizer` strips `(...)` / `[...]` groups, `feat.`/`ft.`/`featuring` credits, and `- Radio Edit` suffixes before diacritics, punctuation, and whitespace collapse.
- `Sonora.Application.Tests` references `Sonora.Domain` so `TextNormalizer` can be tested there as specified.
- Track `FeatureVector` / `TagVector` are `float[]?` in Domain and mapped to `vector(64)` / `vector(128)` in Infrastructure so Domain does not reference pgvector.
- Connection string key is `ConnectionStrings:Postgres`. `dotnet ef` uses `DesignTimeDbContextFactory` (no Design package on the API project).
- Composite keys: `track_artists` (track_id, artist_id, role), `track_source_links` (track_id, source_key), `playlist_items` (playlist_id, track_id), `feedback` (user_id, track_id, created_at).
- Database bootstrap probes `127.0.0.1:5432` / `:6379` first (2s), then `docker info` or the Docker named pipe/socket, then `docker compose up -d` for the missing service. Set `Database:SkipBootstrap` to true in CI. Auto-migrate runs only when `IHostEnvironment.IsDevelopment()` is true.
- Features register HTTP routes by implementing `IEndpointGroup` (static `Map` for call sites like `SearchEndpoints.Map(group)`). `MapEndpointGroups()` maps them under `/v1`.
- 500 responses use a generic message; the exception is logged, not returned. `RateLimitedException` sets the `Retry-After` header.
- CORS: any origin in Development; `Cors:Origins` in Production.
- Search: `SearchTracksHandler` fans out to `IMusicSourceCatalog` (3s per source), merges via `ITrackMatcher` (ISRC or TitleNorm + ±4000ms; ISRC confidence 1.0 otherwise Dice token-set ratio). Differing ISRCs do not merge. Results cache 6h in Redis under `search:{titleNorm}:{sources}:{adFreeOnly}:{limit}`. Application depends on `ICacheService` only; Redis stays in Infrastructure. `GET /v1/search` validates `q` 1..200 and `limit` 1..50 (default 25); `adFreeOnly` defaults true. `docs/spec.md` still has no Section 8 — DTO field names follow Prompt 8.
- `docs/spec.md` has no Section 3.3. Source contracts follow Prompt 6. Registry orders by ascending `Priority` (then key). `AddSources` registers the registry and, when `Sources:Audius:Enabled` is true, `AudiusMusicSource`. `SearchQuery.Types` is `IReadOnlyList<string>`. `TrackMetadata` includes identity fields plus `AlbumName`, `ReleaseYear`, and `OfflineAllowed` (from Audius `downloadable`).
- Audius: `GET https://api.audius.co` discovery, cache 1h, failover to another node on 5xx/429/408. `app_name` on `/v1` requests (default `Sonora`). Optional `x-api-key` from `Sources:Audius:ApiKey` or `Audius:ApiKey` ([docs](https://audius.co/skill.md)). Stream URL is handed to the client (`audio/mpeg`); the server does not download `/stream`. Polly: 3 retries with exponential backoff + jitter, advanced circuit breaker 5 failures / 30s open 60s. Official REST docs URL from the prompt 404s; endpoints match `https://api.audius.co/v1` and live discovery JSON.
