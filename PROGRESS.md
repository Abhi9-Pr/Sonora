# Progress

## Completed

- Prompt 1: Repository skeleton (.NET 8 solution, docker-compose, editorconfig, gitignore, README).
- Prompt 2: Domain entities (Track, Artist, User, Playlist, PlayEvent, Feedback) and TextNormalizer with 18 title-normalization cases.

## Current prompt

None. Prompt 2 is done.

## Known issues

- `docs/spec.md` still has no Section 5. Entities were modelled from the Prompt 2 field list, not from a spec section in-repo.

## Decisions log

- Target framework is `net8.0` via `backend/Directory.Build.props` (nullable, warnings as errors, implicit usings, latest C#).
- Postgres image is `pgvector/pgvector:pg16` so pgvector is available without a custom Dockerfile.
- Test projects include only the packages needed to run xUnit (`Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`).
- Domain IDs are `Guid`. MusicBrainz IDs and ISRCs are strings (optional).
- `UserPreferences` defaults: AdFreeOnly=true, DownloadOnWifiOnly=true, ExplicitFilter=false, 320 kbps Wi-Fi / 128 kbps cellular.
- `PlayEvent.Completion` is `PlayedMs / TrackMs` clamped to [0, 1].
- `TextNormalizer` strips `(...)` / `[...]` groups, `feat.`/`ft.`/`featuring` credits, and `- Radio Edit` suffixes before diacritics, punctuation, and whitespace collapse.
- `Sonora.Application.Tests` references `Sonora.Domain` so `TextNormalizer` can be tested there as specified.
