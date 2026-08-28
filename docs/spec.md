You are working on Sonora, a multi-source ad-free music app.

Stack:
- Backend: ASP.NET Core 8, Clean Architecture, MediatR (CQRS), FluentValidation,
  EF Core + PostgreSQL 16 (pgvector), Redis, Hangfire, Polly, Serilog.
- Mobile: Flutter 3.x, Riverpod, just_audio + audio_service, dio + retrofit, drift.

Rules for every task:
- Follow SOLID. Constructor injection everywhere. No service locators.
- No business logic in controllers/endpoints — thin endpoints, MediatR handlers do the work.
- Every third-party HTTP call goes through a typed HttpClient with a Polly policy.
- Never add an ads SDK, analytics SDK, or any audio-extraction library
  (yt-dlp, ytmusicapi, NewPipeExtractor, Invidious/Piped). This is a hard rule.
- Write xUnit tests for every handler and adapter you add.
- Do exactly the task given. Do not scaffold future features. Do not refactor
  unrelated files. If you think something else is needed, say so instead of doing it.
- If a third-party API's current shape is uncertain, say so rather than guessing
  endpoint names. The Spotify API changed heavily in Nov 2024 and Feb 2026 —
  read docs/spec.md Section 0 before touching anything Spotify.

Read docs/spec.md and PROGRESS.md before starting.