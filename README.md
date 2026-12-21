# Online Store Web API

A REST API for an online store, built with ASP.NET Core on .NET 10. It manages users, products, categories and orders, and includes a small static front-end.

## Technologies

| Area | Technology |
|---|---|
| Web API | ASP.NET Core, .NET 10 |
| Database | SQL Server |
| ORM | Entity Framework Core |
| Object mapping | AutoMapper |
| Logging | NLog |
| API documentation | OpenAPI and Swagger UI |
| Password strength | zxcvbn |
| Tests | xUnit and Moq, with an in-memory SQLite database |

## Architecture

The project is a layered application. Each layer has one job and calls only the layer below it:

```
Client (browser / Swagger)
        │  HTTP + JSON
        ▼
WebApi       controllers, middleware, static files
        ▼
Service      business logic
        ▼
Repository   database access
        ▼
SQL Server
```

| Project | Responsibility |
|---|---|
| `WebApi` | Receives HTTP requests, converts between DTOs and entities, returns status codes, and serves the front-end |
| `Service` | Business logic, such as checking password strength |
| `Repository` | Database access through Entity Framework Core |
| `Entity` | Classes that represent the database tables |
| `DTO` | Objects that are sent to and received from the client |
| `Tests/WebApi.Tests` | Unit and integration tests |

The layers are connected with **dependency injection**. Each class receives interfaces in its constructor, and the implementations are registered in `WebApi/Program.cs`. This keeps the layers independent and lets the tests replace a real class with a mock.

## Front-end

The static files are in `WebApi/wwwroot`. They call the API with `fetch`.

- `home.html`: registration and login
- `UserDetails.html`: updating the user's details

## REST API

The API follows REST: each resource has its own URL, the HTTP method describes the action, and the status code describes the result.

| Method | Route | Description | Success |
|---|---|---|---|
| GET | `/api/Products` | Get products, with optional filters | 200 |
| GET | `/api/Category` | Get all categories | 200 |
| GET | `/api/Users/{id}` | Get a user | 200 |
| POST | `/api/Users` | Register a user | 201 |
| POST | `/api/Users/login` | Log in | 200 |
| PUT | `/api/Users/{id}` | Update a user | 200 |
| GET | `/api/Orders/{id}` | Get an order | 200 |
| POST | `/api/Orders` | Create an order | 201 |
| POST | `/api/Password` | Get a password strength score, from 0 to 4 | 200 |

Product filters are sent in the query string: `name`, `desc`, `minPrice`, `MaxPrice` and `categoryIds`. For example:

```
GET /api/Products?name=chair&minPrice=50&categoryIds=1&categoryIds=2
```

All endpoints can be viewed and tried in **Swagger UI**, at `/swagger`.

## Database

The database is accessed through the ORM **Entity Framework Core**, using LINQ queries instead of handwritten SQL.

The project is **Database First**: the database was designed first, and the store entities and `StoreExContext` were generated from it with EF Core Power Tools.

## Async/await

Every operation that uses the database is asynchronous, from the controller through the service to the repository. The server's threads are free to handle other requests while the database is working.

## DTOs and AutoMapper

The API exchanges DTOs with the client instead of database entities. This:

- **Prevents circular references.** A `User` has `Orders`, and each `Order` has a `User`, so entities cannot be converted directly to JSON.
- **Hides private data.** For example, `UserResDTO` has no password.

The DTOs are C# `record` types. **AutoMapper** converts between entities and DTOs, and the mappings are defined in `WebApi/Mapper.cs`.

## Configuration

Settings are stored in `appsettings` files, outside the code. The shared file is loaded first, and then the file of the current environment:

| File | Used for |
|---|---|
| `appsettings.json` | Shared settings |
| `appsettings.Home.json` | Home environment |
| `appsettings.School.json` | School environment |
| `appsettings.Development.json` | Development environment |

The `ASPNETCORE_ENVIRONMENT` variable selects the environment. It is set to `Home` in `WebApi/Properties/launchSettings.json`.

| Setting | Meaning |
|---|---|
| `ConnectionStrings:StoreEx` | Connection string of the SQL Server database |
| `PasswordStrong` | Minimum password score needed to register or update a user |

## Logging, errors and request tracking

- **Logging:** NLog writes log messages to a daily JSON file and can send errors by email. It is configured in `WebApi/nlog.config`.
- **Error handling:** `ErrorHandlingMiddleware` catches every unhandled exception, writes it to the log and returns status code 500.
- **Request tracking:** `RatingMiddleware` saves every API request to the `RATING` table, including the host, method, path, referer, user agent and date. Requests for static files are not saved.

## HTTPS

The site supports HTTPS. `app.UseHttpsRedirection()` redirects HTTP requests for the site's pages to HTTPS. Requests to `/api` are handled earlier in the pipeline and are not redirected, so clients should call the API with an `https://` address.

## Getting started

**Requirements:** the .NET 10 SDK, and a SQL Server database with the project's tables. The repository does not include a script that creates the database.

Run the commands from the folder that contains `WebApi.slnx`.

1. Set `ConnectionStrings:StoreEx` in the `appsettings` file of your environment.
2. Build the solution:

   ```
   dotnet build WebApi.slnx
   ```

3. Run the API:

   ```
   dotnet run --project WebApi --launch-profile https
   ```

4. Open one of these addresses:
   - Front-end: <https://localhost:7192/home.html>
   - Swagger UI: <https://localhost:7192/swagger>

## Tests

```
dotnet test WebApi.slnx
```

The tests do not need SQL Server.
