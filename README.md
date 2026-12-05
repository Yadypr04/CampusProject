# Campus Events Management System (CEMS)

Course Project #1 — server-rendered ASP.NET Core MVC application.

## Prerequisites

- .NET 10.x SDK

## Run from the solution folder

```cmd
dotnet restore
dotnet build
dotnet test
dotnet run --project src/CampusEvents
```

If you want to use HTTPS run:

```cmd
dotnet dev-certs https --trust
```

once, from then on only this:

```cmd
dotnet run --project src/CampusEvents --launch-profile https
```

Open the URL printed by the application and select Events.

## Current scope

The application serves Home, Privacy, and Events pages through MVC, with shared navigation, project-owned CSS, and a controller-provided event title. It also includes an xUnit test project.

## Contexto del curso

La lección 00 define los requisitos en el SRS. La lección 01 conecta una solicitud HTTP con un controlador MVC y una vista Razor. La lección 02 incorpora SQL Server y Entity Framework Core para consultar eventos, categorías y organizadores. RTM.MD relaciona los requisitos con el código y las pruebas.
