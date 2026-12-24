# dotnet-mvc

A starting template for an ASP.NET Core MVC app on .NET 10 (LTS): cookie login, bcrypt password
hashing, a repository and unit of work over EF Core with PostgreSQL, and Serilog.

**Status:** maintained template. It is a starting point, not a finished security setup: there is no
rate limiting or lockout on login, and no registration or password reset screen.

## Run

You need the .NET 10 SDK and a PostgreSQL server.

```sh
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your PostgreSQL connection string>" --project src/App
dotnet user-secrets set "Seed:AdminPassword" "<a password>" --project src/App
dotnet tool install --global dotnet-ef
dotnet ef database update --project src/App
dotnet run --project src/App --launch-profile https
```

Then open `/Auth/Seed` once to create `admin@example.com` and sign in with your password. The seed
route answers only in the Development environment.

## Test

```sh
dotnet test --solution App.sln
```

The tests run the user services and repository against in-memory SQLite, so they need no server.

## Layout

| Project | Holds |
| --- | --- |
| `src/App` | MVC web app, DbContext, migrations |
| `src/App.User` | user services, validation, repository |
| `src/App.Base` | entities, repository, unit of work |
| `src/App.Security` | password hashing |
