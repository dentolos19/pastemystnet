# 0003. Offline Tests with xUnit

- Status: Accepted
- Date: 2026-12-23

## Context

The NUnit tests called the live PasteMyst API. They needed a real token, created real pastes, failed when the service was down, and could not run in CI. They also missed defects that only show on error responses.

## Decision

Replace them with xUnit tests in `tests/` that run against a fake `HttpMessageHandler`, passed through an internal `PasteMystClient` constructor. Response samples follow the [PasteMyst server source](https://github.com/CodeMyst/pastemyst). Keeping the live tests beside the new ones was the alternative, but they would still need a token and network access. This replaces the test framework named in [0001](0001-dotnet-instead-of-typescript.md).

## Consequences

- The tests run anywhere, including in the Quality Gate workflow, without secrets.
- They do not notice when the live API changes.
- The tests target .NET 10 and roll forward to newer runtimes. `global.json` selects Microsoft.Testing.Platform, which xUnit v3 needs on current SDKs.
