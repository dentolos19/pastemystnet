# 0001. .NET Instead of TypeScript

- Status: Accepted
- Date: 2026-11-28

## Context

The preferred stack is TypeScript with Bun. This project is an API client meant to be consumed by .NET applications through NuGet, so it has to be a .NET assembly.

## Decision

Keep the library in C# targeting .NET Standard 2.1, with System.Text.Json for serialization and NUnit for tests. The `Justfile` wraps the .NET CLI: `dotnet restore`, `dotnet test`, `dotnet build`, and `dotnet format`. A TypeScript client was not considered, since it could not be used from .NET.

## Consequences

- Formatting and style follow `.editorconfig` through `dotnet format` instead of Bun's tools.
- The tests target .NET 8, so running them needs the .NET 8 runtime even when a newer SDK builds the solution.
