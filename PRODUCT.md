# Product Specifications

## Purpose

PasteMyst.NET lets .NET developers use [PasteMyst](https://paste.myst.rs), a pastebin service, without writing HTTP and JSON code themselves. It wraps the PasteMyst v2 REST API in a single client with typed models.

## Users

- **.NET Developers**: Install the `PasteMystNet` NuGet package to post or read pastes from their applications, bots, or tools.

## Core Features

- **Client**: [`PasteMystClient`](src/PasteMystNet/PasteMystClient.cs) calls `https://paste.myst.rs/api/v2/`, optionally with an account token, and is disposable. Every request accepts a `CancellationToken`.
- **Pastes**: Get, create, edit, and delete pastes. Forms cover titles, expiration, privacy, public listing, tags, and multiple pasties.
- **Edits**: [`PasteMystEditForm`](src/PasteMystNet/PasteMystEditForm.cs) starts from an existing paste so only changes need to be set. The API cannot add a pasty to an existing paste.
- **Users**: Check whether a username exists, get a public profile, and get the current user and their paste IDs.
- **Data**: Look up a language by name or file extension and get the number of active pastes.
- **Time**: Convert a creation time and expiration duration into a Unix timestamp or `DateTime` through the API.
- **Expirations**: [`PasteMystExpirations`](src/PasteMystNet/PasteMystExpirations.cs) lists the accepted duration values.
- **Errors**: Failed responses throw [`PasteMystException`](src/PasteMystNet/PasteMystException.cs) with the API's message, the request URL, and the status code in the inner exception.

## Scope

- The library targets .NET Standard 2.1 and depends only on System.Text.Json.
- Tests in [`tests/PasteMystNet.Tests/`](tests/PasteMystNet.Tests/) use a fake HTTP handler and never call the live API.
- Usage documentation lives in the [GitHub wiki](https://github.com/dentolos19/PasteMystNet/wiki), sourced from [`docs/wiki/`](docs/wiki/).

### Out of Scope

- Other PasteMyst API versions; the client is fixed to v2.
- Caching, retries, and rate-limit handling.
- New features; the project is no longer actively maintained.
