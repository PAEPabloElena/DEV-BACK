# Repository Guidelines

## Contexto del proyecto

Antes de analizar o modificar el backend, lee `CONTEXTO.md` para conocer la arquitectura y el estado actual de sus funcionalidades.

## Project Structure & Module Organization

The solution is `API Back END.slnx`; it has an ASP.NET Core Web API project in `API Back END/`, business services in `API Back END.Business/`, and SQL Server/EF Core data access in `API Back END.Infrastructure/`. Dependencies flow API → Business → Infrastructure. `Program.cs` configures API services and middleware, `Controllers/` contains API controllers, and `WeatherForecast.cs` is the sample response model. `appsettings*.json` holds environment configuration, `Properties/launchSettings.json` defines local launch profiles, and `API Back END.http` contains a sample request. Build output and restored packages are under `bin/` and `obj/`; do not edit generated files.

## Build, Test, and Development Commands

Run commands from the repository root:

- `dotnet restore "API Back END.slnx"` restores dependencies.
- `dotnet build "API Back END.slnx"` builds the solution.
- `dotnet run --project "API Back END/API Back END.csproj"` starts the API with a configured launch profile.
- `dotnet test "API Back END.slnx"` runs tests if test projects are added. No test project is currently present.

The sample endpoint is `GET /weatherforecast`; OpenAPI is mapped in development.

## Coding Style & Naming Conventions

Use the existing C# conventions: four spaces, nullable reference types, implicit usings, PascalCase for types and public members, and descriptive PascalCase controller names ending in `Controller`. Keep routes and HTTP methods explicit with ASP.NET Core attributes. Place new controllers in `Controllers/` and shared response models with the project models. No formatter or analyzer configuration is currently checked in; keep changes consistent with nearby code.

## Testing Guidelines

There is no test suite yet. When adding tests, create a dedicated test project in the solution and use descriptive names such as `WeatherForecastControllerTests`. Cover endpoint responses and relevant edge cases, then run `dotnet test` from the root.

## Commit & Pull Request Guidelines

Git history is not available in this checkout, so no established commit format can be confirmed. Use short imperative commit subjects. Pull requests should explain the API or configuration change, summarize validation performed, link related issues, and include request/response examples for endpoint changes.

Do not push or otherwise publish commits or changes to GitHub unless the user explicitly authorizes the upload. Treat this rule as persistent for this repository; a request to commit locally does not authorize a push.

## Security & Configuration Tips

Keep secrets out of committed `appsettings*.json` files; use .NET user secrets or environment variables for local credentials. Review environment-specific settings before deployment.
