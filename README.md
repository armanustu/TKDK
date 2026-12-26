# TKDK – Agriculture and Rural Development Support Institution

ASP.NET Core MVC kullanılarak geliştirilmiş, tarımsal ve kırsal kalkınma destek süreçlerini yönetmeyi amaçlayan web uygulaması.

## Technologies

- C#
- ASP.NET Core MVC (.NET 7)
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- Bootstrap 5
- HTML, CSS, JavaScript, AJAX
- Serilog
- xUnit

## Architecture

The project follows a layered architecture:

- **TKDK:** ASP.NET Core MVC presentation layer
- **TKDK.Business:** Business logic and service layer
- **TKDK.DataAccess:** Data access and repository layer
- **TKDK.Entity:** Entities and enums
- **TKDK.Tests:** Unit tests

Repository and Service patterns are used to separate business logic from data access operations.

## Features

- Admin panel
- User authentication and role-based authorization
- Announcement and news management
- Support and document management
- Application and contract management
- PDF document operations
- Audit logging
- Responsive user interface

## Configuration

1. Clone the repository.
2. Create `appsettings.json` in the project root using `appsettings.example.json` as a template.
3. Configure your SQL Server connection string.
4. Set your own admin and personnel seed credentials.
5. Apply the Entity Framework Core migrations.
6. Run the application.

**Important:** Never commit real passwords, connection strings containing credentials, or other private configuration values.

## Run the Project

```bash
dotnet restore TKDK.csproj
dotnet build TKDK.csproj
dotnet run --project TKDK.csproj
```

## Run Tests

```bash
dotnet test TKDK.Tests/TKDK.Tests.csproj
```

## Note

This is an independent portfolio project developed for demonstration and learning purposes. It is not an official TKDK application or service.