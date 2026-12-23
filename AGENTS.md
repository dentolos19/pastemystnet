# Agent Instructions

PasteMyst.NET is a .NET Standard 2.1 client library for the PasteMyst v2 API, published to NuGet as `PasteMystNet`. It has no app, so `just start` runs the tests.

## Commands

- `just setup`: Restore dependencies.
- `just install`: Restore NuGet packages.
- `just start`: Run the tests.
- `just build`: Build the library and tests.
- `just check`: Format with `dotnet format`, then build.
- `just test`: Run the offline tests in `tests/`.
- `just secure`: Check for leaked secrets, vulnerable packages, and unsafe workflows and code. Needs Docker and uv.

## Stack

C# on .NET Standard 2.1 with System.Text.Json, tested with xUnit on .NET 10, and documented in a GitHub wiki published from `docs/wiki/`.

## Rules

- Keep the public API compatible with the published package. Add overloads instead of optional parameters, and mark a replaced member `[Obsolete]` instead of removing it.
- Never call the live API from a test. Use `FakeHandler`. See [0003. Offline Tests with xUnit](docs/decisions/0003-offline-tests-with-xunit.md).
- Edit wiki pages in `docs/wiki/`, not on GitHub. Pushes to `main` overwrite the wiki. See [0002. Wiki Source in Repository](docs/decisions/0002-wiki-source-in-repository.md).

## Documentation

- [Product Specifications](PRODUCT.md)
- [Documentation Guidelines](docs/README.md)
- [Publishing](docs/guides/publishing.md)
