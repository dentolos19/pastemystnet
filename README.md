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
- [xUnit](https://xunit.net) for the tests, which never call the live API.

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) 10.0 or newer
- [Just](https://just.systems)

### Setup

1. Restore the dependencies.

   ```sh
   just setup
   ```

2. Run the tests.

   ```sh
   just test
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
