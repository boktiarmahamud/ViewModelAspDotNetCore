# Contributing Guidelines

## Purpose
This document defines how to contribute to the project and the standards required to ensure the project builds and debugs successfully in Visual Studio and on GitHub Actions.

## Prerequisites
- Install .NET 10 SDK: install the matching SDK from Microsoft.
- Use Visual Studio 2022/2023 (with .NET 10 workloads) or the `dotnet` CLI.
- Install `dotnet-format` (optional) for enforcing formatting: `dotnet tool install -g dotnet-format`.

## Coding Standards
- Follow the rules in the repository's `.editorconfig` file.
- Naming conventions:
  - Public types: `PascalCase`.
  - Private fields: `_camelCase`.
  - Method parameters: `camelCase`.
- Use explicit accessibility modifiers for all types and members.

## Formatting and linting
- Run `dotnet format` before committing (or enable an IDE formatter on save).

## Tests
- Add unit tests under the `Tests` project and ensure tests run locally with `dotnet test`.
- CI will run `dotnet test` and block merges on failing tests.

## Commit messages and PRs
- Use clear, descriptive commit messages in imperative mood (e.g., "Add feature X").
- Open a Pull Request for any change that modifies application code.

## Continuous Integration
- CI will run `dotnet restore`, `dotnet build --no-restore -c Release`, and `dotnet test --no-build -c Release`.

## Troubleshooting
- If the build fails on CI but succeeds locally, validate the SDK version with `dotnet --info`.
- Check the GitHub Actions logs in the `Actions` tab for detailed failure output.