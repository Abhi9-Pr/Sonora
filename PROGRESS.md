# Progress

## Phase 0

Complete.

## Completed

- Prompt 1: Repository skeleton (.NET 8 solution, docker-compose, editorconfig, gitignore, README).
- Prompt 2: Domain entities (Track, Artist, User, Playlist, PlayEvent, Feedback) and TextNormalizer with 18 title-normalization cases.
- Prompt 3: EF Core 8 + Npgsql + pgvector, SonoraDbContext, per-entity configurations, InitialCreate migration, AddInfrastructure.
- Prompt 4: DatabaseBootstrapper auto-selects local Postgres/Redis or Docker Compose, applies EF migrations in Development.
- Prompt 5: Minimal API host — Serilog, MediatR, FluentValidation pipeline, error envelope, `/v1` endpoint groups, health, CORS, Swagger in Development.
- Prompt 6: `IMusicSource` abstraction, registry (priority + adFreeOnly), `HttpMusicSource`, `AddSources` with no concrete sources registered.
- Prompt 7: Audius adapter (discovery node cache, search/metadata/stream, Polly retry + circuit breaker, stubbed HTTP tests).
- Prompt 8: Unified search (`GET /v1/search`), `ITrackMatcher`, track upsert, Redis `ICacheService`.
- Prompt 9: Stream resolver (`GET /v1/tracks/{trackId}/stream`), `ISourceHealth`, 24h Redis cache.
- Prompt 10: Flutter app in `mobile/` (`sonora`, Android/iOS application id `com.sonora.app`). Background audio uses `audio_service` + `just_audio` (`AudioService.init`); `just_audio_background` is on the pubspec but not initialized because it would conflict.
- Prompt 11: Flutter API client, search, stream resolve, mini player / now playing.
- Prompt 12: Auth (JWT + refresh rotation, Flutter login/register, Dio refresh interceptor).
- Prompt 13: Library likes + playlists (keyset pagination, ownership 404, reorder, Drift offline cache).
- Prompt 14: Phase 0 polish — empty/error/skeleton states, artwork + Now Playing palette, haptics + Hero, offline/API/session/playback error handling, Serilog request and source-call timing, signed Android APK commands.

## Current prompt

None. Phase 0 is done.

## Known issues

- `docs/spec.md` still has no Section 0, 3.3, 4.2, 5, or 8. Error envelope, source contracts, and DTO field names follow the prompts, not in-repo spec sections.
- Creating the HNSW index inside an EF transaction can fail on some Postgres setups (`CREATE INDEX ... USING hnsw` cannot run in a transaction). If Development auto-migrate errors on that index, rerun with `migrationBuilder.Sql(..., suppressTransaction: true)` for the HNSW index.
- iOS TestFlight IPA must be built on macOS (Xcode). This Windows workspace produced a signed Android APK only (`mobile/build/app/outputs/flutter-apk/app-release.apk`); no `.ipa` was generated here.
- Release APK signing uses `mobile/android/key.properties` + `upload-keystore.jks` (gitignored). Without them, Gradle signs release with the debug keystore.
- `palette_generator` is discontinued on pub.dev; still used for Now Playing artwork colour extraction as specified.
- `Jwt:SigningKey` in `appsettings.json` is a local-dev value only; replace it before any non-local deploy.
- Queue skip-on-error toasts if a stream URL dies mid-play; a one-track queue stops instead of looping.
- Spotify/YouTube playback handles still show “not supported yet”; no ads SDK and no audio-extraction libraries.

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
- Database bootstrap probes the host/port from the Postgres (`NpgsqlConnectionStringBuilder`) and Redis connection strings first (2s). If the port is open but the expected database/instance is not, it logs a warning naming host and port (likely a collision). Then `docker info` or the Docker named pipe/socket, then `docker compose up -d` for the missing service. Set `Database:SkipBootstrap` to true in CI. Auto-migrate runs only when `IHostEnvironment.IsDevelopment()` is true.
- Features register HTTP routes by implementing `IEndpointGroup` (static `Map` for call sites like `SearchEndpoints.Map(group)`). `MapEndpointGroups()` maps them under `/v1`.
- 500 responses use a generic message; the exception is logged, not returned. `RateLimitedException` sets the `Retry-After` header.
- CORS: any origin in Development; `Cors:Origins` in Production.
- Auth is Identity-lite: BCrypt passwords, hand-rolled JWT (15m, `sub`/`email`/`name`), opaque 256-bit refresh tokens hashed with SHA-256 in `refresh_tokens` (30d). Rotation + reuse detection revokes the replacement chain. `/v1/auth/*` and `/v1/health` are anonymous; other `/v1` routes require JWT. Login/register are rate-limited in Redis (token bucket, 5 / 15m per email). `ICurrentUser` reads HttpContext claims. Flutter stores tokens in secure storage and refreshes on 401 with a mutex.
- Library likes live in `library_tracks` (keyset on `added_at` desc, `id` desc). Playlists are user-owned; missing or other-user ids return 404 not 403. Add-to-playlist is idempotent. Reorder runs in a DB transaction and rewrites contiguous positions. Deletes return 204. Flutter mirrors likes/playlists in Drift and syncs on login and app resume.
- Stream resolve: `StreamResolver` tries local/offline (`ILocalStreamResolver`, no-op for now), then ad-free `IStreamSource`s by `Priority`, then ad-supported only when `prefs.AdFreeOnly` is false. Open circuits (`ISourceHealth`) are skipped. Failures continue the chain. If nothing resolves and the track has ad-supported links, `Result.NoAdFreeSource` → 409 `{ error: "no_ad_free_source", availableWithAds }`. Missing track → 404. No remaining source → 503 `source_unavailable`. Successful handles cache 24h as `stream:{trackId}:{adFreeOnly}`. `PlaybackHandle` lives in Application (`kind` discriminator) so Application does not reference Sources. Audius Polly circuit is a shared policy instance queried by `AudiusCircuitProbe`.
- Search: `SearchTracksHandler` fans out to `IMusicSourceCatalog` (3s per source), merges via `ITrackMatcher` (ISRC or TitleNorm + ±4000ms; ISRC confidence 1.0 otherwise Dice token-set ratio). Differing ISRCs do not merge. Results cache 6h in Redis under `search:{titleNorm}:{sources}:{adFreeOnly}:{limit}`. Application depends on `ICacheService` only; Redis stays in Infrastructure. `GET /v1/search` validates `q` 1..200 and `limit` 1..50 (default 25); `adFreeOnly` defaults true. `docs/spec.md` still has no Section 8 — DTO field names follow Prompt 8.
- `docs/spec.md` has no Section 3.3. Source contracts follow Prompt 6. Registry orders by ascending `Priority` (then key). `AddSources` registers the registry and, when `Sources:Audius:Enabled` is true, `AudiusMusicSource`. `SearchQuery.Types` is `IReadOnlyList<string>`. `TrackMetadata` includes identity fields plus `AlbumName`, `ReleaseYear`, and `OfflineAllowed` (from Audius `downloadable`).
- Audius: `GET https://api.audius.co` discovery, cache 1h, failover to another node on 5xx/429/408. `app_name` on `/v1` requests (default `Sonora`). Optional `x-api-key` from `Sources:Audius:ApiKey` or `Audius:ApiKey` ([docs](https://audius.co/skill.md)). Stream URL is handed to the client (`audio/mpeg`); the server does not download `/stream`. Polly: 3 retries with exponential backoff + jitter, advanced circuit breaker 5 failures / 30s open 60s. Official REST docs URL from the prompt 404s; endpoints match `https://api.audius.co/v1` and live discovery JSON.
- HTTP logs use Serilog request logging (`HTTP {method} {path} responded {status} in {Elapsed} ms`; warning if over 1s). Source adapters log `{SourceKey} {Method} {Uri} completed in {ElapsedMs} ms`. Search and stream resolution also log `SearchAsync` / `ResolveStreamAsync` duration per adapter.
- Flutter Hero artwork tag is `artwork-{trackId}` between the mini player and Now Playing only (disabled on the mini player while Now Playing is open so tags stay unique).
