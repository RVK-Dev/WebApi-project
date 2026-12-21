# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project overview

A back-end for an **online store**: a layered REST API in ASP.NET Core with a SQL Server database.

- **Users** – register (with a password-strength check), login, get and update a profile.
- **Products** – list and filter by name, description, price range and categories.
- **Categories** – list all categories.
- **Orders** – place an order made of `OrderItem`s, get an order by id.
- **Password** – score a password's strength from 0 to 4 (zxcvbn).
- **Rating** – request tracking: every API request is saved to the `RATING` table. It has no controller.

A small static front-end in `WebApi/wwwroot` (`home.html`, `UserDetails.html` + JS) calls the API with `fetch`.

**Main idea:** the client talks to the server only through REST endpoints that exchange DTOs as JSON. On the server, each request goes through layers (Controller → Service → Repository → database). The layers are connected by interfaces and Dependency Injection, and the code is async from start to end.

| Method | Route | Action |
|---|---|---|
| GET | `api/Products?name=&desc=&minPrice=&MaxPrice=&categoryIds=` | Filter products |
| GET | `api/Category` | All categories |
| GET | `api/Users/{id}` | Get a user |
| POST | `api/Users` | Register (201 Created) |
| POST | `api/Users/login` | Login |
| PUT | `api/Users/{id}` | Update a user |
| GET | `api/Orders/{id}` | Get an order |
| POST | `api/Orders` | Place an order (201 Created) |
| POST | `api/Password` | Password strength score, 0-4 (the body is a JSON string) |

## Commands

.NET 10 solution (`WebApi.slnx`). Tests are in `Tests/WebApi.Tests`. No linter is configured.

- Build: `dotnet build WebApi.slnx`
- Run: `dotnet run --project WebApi --launch-profile https` (https://localhost:7192, http://localhost:5038)
- Test: `dotnet test WebApi.slnx`
- Run one test class: `dotnet test WebApi.slnx --filter "FullyQualifiedName~UsersApiTests"`
- Swagger UI / OpenAPI JSON are only mapped when the environment is `Development`, `School` or `Home`.

## Architecture

Layered ASP.NET Core Web API (controllers + static HTML/JS front-end in `WebApi/wwwroot`). Project dependencies flow one way:

`WebApi` → `Service` → `Repository` → `Entity`; `DTO` is referenced by `WebApi`, `Service` and `Repository`.

- **Entity** – EF Core Power Tools–generated models (`Entity/efpt.config.json`, fluent API only). Regenerate them instead of editing by hand. Exception: `Rating.cs` (namespace `Entity`, not `Entity.Models`) and its mapping in `StoreExContext` were added by hand, so regenerating the context can remove them.
- **Repository** – `*Reposetory` classes (note the spelling, used consistently: `IOrdersReposetory`, `ICatagoryReposetory`, but `IUserRepository`). `StoreExContext.cs` lives here, but its namespace is `Entity.Models`.
- **Service** – thin business layer that mostly delegates to repositories; works with entities, not DTOs.
- **WebApi** – controllers map between DTOs and entities using AutoMapper (`WebApi/Mapper.cs`, a single `UserMappingProfile` covering all entities). Controllers talk only to services.
- **DTO** – `*ReqDTO` / `*ResDTO` records per entity. Mapping to `ProductResDTO` uses `ForCtorParam`, so DTOs are constructor-based (records).

DI registration is in `WebApi/Program.cs` (see Dependency Injection below). New services/repositories must be registered there by hand.

## Tests

`Tests/WebApi.Tests` uses xUnit and Moq. To add tests, use the `csharp-xunit` skill.

- **Unit** (`Unit/Controllers`, `Unit/Services`) – one class at a time, with its dependencies mocked.
- **Integration** (`Integration/Repositories`, `Integration/Api`) – real repositories, or the whole app over HTTP through `CustomWebApplicationFactory`. Both use an in-memory SQLite database, so SQL Server is not needed.
- **Fixtures** (`Fixtures`) – shared setup and seed data (`TestData.cs`). `ResetAndSeed()` creates the tables if needed, clears the database and seeds it again.
- `RatingMiddleware` writes to the database on every `/api` request, so every API test needs the tables to exist, even for endpoints that don't use the database (e.g. `api/Password`).

## Core concepts

- **REST API** – every resource has its own URL, `api/[controller]` (`api/Products`, `api/Users`, …). The HTTP verb says what to do: GET reads, POST creates, PUT updates. The status code says what happened: `200 Ok`, `201 CreatedAtAction` (with a `Location` header, e.g. on register / new order), `204 NoContent`, `400 BadRequest`, `401 Unauthorized` (failed login), `404 NotFound`. Controllers are stateless and use `[ApiController]`, which validates the DTO's data annotations automatically. To add an endpoint, use the `rest-endpoint` skill.
- **Layered architecture / separation of concerns** – each layer has one job: Controller = HTTP (receive, validate, map, return status), Service = business rules, Repository = data access. A layer calls only the layer below it, and only through an interface.
- **Dependency Injection (DI) / Inversion of Control** – classes don't create what they need with `new`; they receive interfaces in the constructor (e.g. `ProductsController(IProductsService, IMapper)`), and the DI container builds them. Lifetimes: *Transient* (a new object each time), *Scoped* (one per HTTP request), *Singleton* (one for the whole app). This project registers everything as Transient, including `StoreExContext`. Because the code depends on interfaces, tests can replace a real class with a mock.
- **async / await** – async all the way down: controller actions return `Task<ActionResult<T>>`, services and repositories return `Task<T>`, and EF Core calls are awaited (`ToListAsync`, `FindAsync`, `SaveChangesAsync`). While the database is working, the thread is free to serve other requests. Never block with `.Result` or `.Wait()`. New methods should use the `Async` suffix (most existing ones don't, e.g. `GetUserById`).
- **DTO (Data Transfer Object)** – the shape of the data that goes over the network, separate from the database entity. DTOs hide internal fields (`UserResDTO` has no password), flatten related data (`ProductResDTO.CategoryName`) and carry validation attributes (`[Required]`, `[EmailAddress]`). Entities never leave the controller.
- **AutoMapper** – converts entity ↔ DTO in `WebApi/Mapper.cs`, injected as `IMapper`. Records need `ForCtorParam` for properties whose names don't match.
- **Entity Framework Core (ORM)** – `StoreExContext` maps C# classes to SQL Server tables. Queries are written in LINQ and translated to SQL. Database-first: the model is generated from the database.
- **Repository pattern** – hides all database code behind `I*Reposetory` interfaces, so services don't know about EF Core.
- **Configuration and environments** – settings come from `appsettings.json` + `appsettings.{Environment}.json`, read through `IConfiguration`. The environment is chosen by `ASPNETCORE_ENVIRONMENT`.
- **Logging** – `ILogger<T>` is injected and written by NLog. Never log passwords or other secrets.
- **Middleware pipeline** – `Program.cs` sets the order every request passes through. `ErrorHandlingMiddleware` is first: it catches unhandled exceptions, logs them and returns an empty `500`. Then `MapWhen` splits the pipeline:
  - Path contains `/api`: routing → `RatingMiddleware` (saves the request through `IRatingService`) → controllers. This branch never returns to the main pipeline, so HTTPS redirect and `UseAuthorization` do **not** run for API requests. Middleware that should affect the API must be added inside this branch.
  - Everything else: Swagger/OpenAPI (Development/School/Home only) → HTTPS redirect → static files → authorization.

## Configuration gotchas

- Environment-specific settings: `appsettings.School.json`, `appsettings.Home.json`, `appsettings.Development.json`. `launchSettings.json` sets `ASPNETCORE_ENVIRONMENT=Home` in every profile.
- `Program.cs` reads the connection string `StoreEx` in every environment, so each environment file needs that key. In `appsettings.Development.json` it is empty and must be filled in before use.
- `PasswordStrong` is the minimum password score for register/update (3 if missing).
- Logging uses NLog (`WebApi/nlog.config`, copied to output; daily JSON logs under `Api/temp/`, and errors also go to an email target).
- `.mcp.json` points to a local Data API builder MCP server (`http://localhost:5000/mcp`), configured in `dab-config.json`: read-only access to the store tables, without `Users.Password`. It must be started separately and needs the `SCHOOL_CONNECTION` environment variable.
