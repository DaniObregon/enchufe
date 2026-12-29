# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

Enchufe is a Blazor web app for charging electric cars: it authorizes a maximum on a saved card, simulates the charge, then captures only what was consumed. Stripe runs in test mode only. `README.md` (Spanish) has the payment flow, the design decisions and a progress list; check that list before assuming a feature exists, because the README also describes planned work.

## Commands

```bash
make dev                                                           # API + web + Postgres + Aspire dashboard (login URL is printed); needs Docker
dotnet build
dotnet test
make migration name=NameOfTheChange                                # new EF Core migration (needs the dotnet-ef tool)
dotnet test tests/Enchufe.UnitTests                                # one project
dotnet test tests/Enchufe.UnitTests --filter "FullyQualifiedName~ChargeAmountCalculatorTests"   # one class or test
```

The solution file is `Enchufe.slnx`, not `.sln`.

## Architecture

Simplified Clean Architecture, with dependencies pointing at the domain:

- `Enchufe.Domain` references nothing. Business rules and interfaces such as the planned `IPaymentGateway` belong here.
- `Enchufe.Infrastructure` references Domain. EF Core/PostgreSQL and Stripe implementations belong here.
- `Enchufe.Api` (Minimal APIs) references both.
- `Enchufe.Web` (Blazor, interactive server) must not reference Domain or Infrastructure; it reaches the API over HTTP.

`Enchufe.AppHost` starts the services and `Enchufe.ServiceDefaults` gives the API and the web telemetry, service discovery, HTTP resilience and the `/health` and `/alive` endpoints, which are mapped only in Development.

In Development the API applies pending EF Core migrations at startup. Sample data lives in `SampleData` and is part of the migrations, so changing it needs a new one. Integration tests use `ApiFactory`, which runs the API against a real Postgres through Testcontainers and needs Docker.

## Aspire 17 specifics

- Projects are added by path with `AddDotnetProject(name, path)`. `AddProject<Projects.X>` is obsolete, so the AppHost has no project references.
- The AppHost pins `YamlDotNet` to a patched version because Aspire 17.0.2 brings in a vulnerable one. Remove the pin once Aspire updates it.

## Conventions

- Money is `long` euro cents and kWh is `decimal`; never use `double` for either.
- Code, routes, tables, comments, test names and commit messages are in English. UI text and `README.md` are in Spanish, so the web translates API values such as charger status.
- Each phase of work goes on its own `feature/...` branch and is merged into `main` by pull request.
