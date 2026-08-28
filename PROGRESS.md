# Progress

## Completed

- Prompt 1: Repository skeleton (.NET 8 solution, docker-compose, editorconfig, gitignore, README).

## Current prompt

None. Prompt 1 is done.

## Known issues

None.

## Decisions log

- Target framework is `net8.0` via `backend/Directory.Build.props` (nullable, warnings as errors, implicit usings, latest C#).
- Postgres image is `pgvector/pgvector:pg16` so pgvector is available without a custom Dockerfile.
- Test projects include only the packages needed to run xUnit (`Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`).
