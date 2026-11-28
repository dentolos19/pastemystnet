# Agent Instructions

PasteMyst.NET is a .NET Standard 2.1 client library for the PasteMyst v2 API, published to NuGet as `PasteMystNet`. It has no app; `just start` runs the NUnit tests, which call the live API.

## Commands

- `just setup`: Restore dependencies.
- `just install`: Restore NuGet packages.
- `just start`: Run the test suite against the live PasteMyst API. Needs `AUTH_TOKEN` in `src/PasteMystNet.Tests/.env` for the authenticated tests.
- `just build`: Build the library and tests.
- `just check`: Format with `dotnet format`, then build.

## Stack

C# on .NET Standard 2.1 with System.Text.Json, tested with NUnit on .NET 8, and documented in a GitHub wiki published from `docs/wiki/`.

## Rules

- Edit wiki pages in `docs/wiki/`, not on GitHub. Pushes to `main` overwrite the wiki. See [0002. Wiki Source in Repository](docs/decisions/0002-wiki-source-in-repository.md).

## Documentation

- [Product Specifications](PRODUCT.md)
- [Documentation Guidelines](docs/README.md)
- [Publishing](docs/guides/publishing.md)
