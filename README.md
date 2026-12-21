<img alt="PasteMyst.NET" src="banner.png">

---

PasteMyst.NET is a .NET Standard 2.1 library that wraps the [PasteMyst](https://paste.myst.rs) v2 API, so .NET applications can create, read, edit, and delete pastes and look up users and languages with typed models.

The project is no longer actively maintained, and occasional commits may only change the repository structure. Use the library at your own risk.

## Features

- **Pastes**: Get, create, edit, and delete pastes, including private, public, and multi-pasty pastes.
- **Users**: Check whether a user exists, get public profiles, and read the current user and their pastes with a token.
- **Data**: Look up languages by name or extension and get the number of active pastes.
- **Time**: Convert a paste's expiration duration into a Unix timestamp or `DateTime`.
- **Errors**: Throw a `PasteMystException` with the status code and request URL when the API returns an error.

## Tech Stack

- [.NET Standard 2.1](https://learn.microsoft.com/dotnet/standard/net-standard) for the library.
- [System.Text.Json](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/overview) for API serialization.
- [NUnit](https://nunit.org) and [DotNetEnv](https://github.com/tonerdo/dotnet-env) for the live API tests.

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) 8.0 or newer, with the .NET 8 runtime for the tests
- [Just](https://just.systems)

### Setup

1. Copy the test project's `.env.template` to `.env` and fill in your token from the [PasteMyst settings](https://paste.myst.rs/user/settings).

   ```sh
   cp src/PasteMystNet.Tests/.env.template src/PasteMystNet.Tests/.env
   ```

2. Restore the dependencies.

   ```sh
   just setup
   ```

3. Run the tests against the live API.

   ```sh
   just start
   ```

To use the library in your own project, install the package from NuGet.

```sh
dotnet add package PasteMystNet
```

## Documentation

- [Agent Instructions](AGENTS.md)
- [Product Specifications](PRODUCT.md)
- [Documentation Guidelines](docs/README.md)
- [Wiki](https://github.com/dentolos19/PasteMystNet/wiki)
- [Publishing](docs/guides/publishing.md)

## License

Licensed under the [MIT License](LICENSE).
