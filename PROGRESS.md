# Progress

## Completed

- Prompt 1: Repository skeleton (.NET 8 solution, docker-compose, editorconfig, gitignore, README).
- Prompt 2: Domain entities (Track, Artist, User, Playlist, PlayEvent, Feedback) and TextNormalizer with 18 title-normalization cases.
- Prompt 3: EF Core 8 + Npgsql + pgvector, SonoraDbContext, per-entity configurations, InitialCreate migration, AddInfrastructure.

## Current prompt

None. Prompt 3 is done.

## Known issues

- `docs/spec.md` still has no Section 5. Schema was mapped from Prompt 2 entities plus the indexes/extensions listed in Prompt 3.
- The initial migration has not been applied to a running database in this session. Apply it against the compose Postgres instance before relying on persistence.
- Creating the HNSW index inside an EF transaction can fail on some Postgres setups (`CREATE INDEX ... USING hnsw` cannot run in a transaction). If `dotnet ef database update` errors on that index, rerun it with a migration that uses `migrationBuilder.Sql(..., suppressTransaction: true)` for the HNSW index.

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
