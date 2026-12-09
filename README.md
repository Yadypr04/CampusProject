# Campus Events Management System (CEMS)

Aplicación ASP.NET Core MVC y Razor para consultar eventos del campus, administrar inscripciones y gestionar eventos y roles. Usa Identity, EF Core, SQL Server y pruebas xUnit.

## Requisitos

- SDK .NET 10.0.404 o una versión posterior de .NET 10 compatible con global.json.
- SQL Server Express LocalDB en Windows y Git.
- EF CLI 10.0.13, fijado en .config/dotnet-tools.json.

## Clonar y preparar la base local

```powershell
git clone https://github.com/Yadypr04/CampusProject.git
cd CampusProject
sqllocaldb start MSSQLLocalDB
dotnet restore
dotnet tool restore
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=CampusEventsDb;Trusted_Connection=True" --project src/CampusEvents
dotnet ef database update --project src/CampusEvents --startup-project src/CampusEvents -- --environment Development
```

Configura las cuentas de desarrollo con direcciones ficticias y contraseñas de prueba distintas. Los comandos con Read-Host solicitan las contraseñas en PowerShell.

```powershell
dotnet user-secrets set "SeedAccounts:Organizer:Email" "organizer@campus.local" --project src/CampusEvents
dotnet user-secrets set "SeedAccounts:Organizer:Password" (Read-Host "Contraseña de Organizer" -MaskInput) --project src/CampusEvents
dotnet user-secrets set "SeedAccounts:Administrator:Email" "admin@campus.local" --project src/CampusEvents
dotnet user-secrets set "SeedAccounts:Administrator:Password" (Read-Host "Contraseña de Administrator" -MaskInput) --project src/CampusEvents
```

## Compilar, probar y ejecutar

```powershell
dotnet build CampusEvents.slnx
dotnet test CampusEvents.slnx --no-build
dotnet run --project src/CampusEvents
```

Abre la URL que aparece en la terminal. Las pruebas relacionales crean bases desechables en LocalDB. Las pruebas de bloqueos controlados observan las sesiones SQL con sys.dm_exec_requests y deben ejecutarse con un principal autorizado en una instancia de pruebas.

## Preparación de entrega

- La [matriz de trazabilidad](RTM.MD) contiene los resultados observados por lección.
- El workflow [CEMS CI](.github/workflows/cems-ci.yml) compila, ejecuta la suite y genera un paquete Release con SHA-256.
- El [procedimiento operativo](docs/Operations-SOP.md) describe la promoción y recuperación. La [preparación para producción](docs/Production-Readiness.md) identifica las decisiones pendientes.
- **URL desplegada:** pendiente de la lección 10 y del host aprobado.
