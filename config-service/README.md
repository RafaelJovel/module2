# Config Service REST API

A REST API service for managing application configurations using ASP.NET Core with ADO.NET and SQL Server.

## Features

- **Pure ADO.NET** - No ORM, direct SQL queries with Microsoft.Data.SqlClient
- **ULID Primary Keys** - Sortable, unique identifiers (CHAR(26))
- **Custom Migration System** - SQL-based database migrations
- **FluentValidation** - Input validation
- **Repository Pattern** - Clean separation of concerns
- **Service Layer** - Business logic orchestration
- **Exception Handling Middleware** - Consistent error responses

## Architecture

```
Controllers → Services → Repositories → Database
```

- **Controllers**: Handle HTTP requests and responses
- **Services**: Business logic and orchestration
- **Repositories**: Data access using ADO.NET
- **Validators**: FluentValidation rules
- **Middleware**: Global exception handling
- **Migrations**: SQL scripts for database schema

## Prerequisites

- .NET 10.0 SDK
- SQL Server 2022 (or compatible version)
- Make (optional, for convenience commands)

## Database Setup

Update the connection string in `ConfigService.Api/appsettings.json`:

```json
{
  "Database": {
    "ConnectionString": "Server=localhost;Database=ConfigService;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;Min Pool Size=5;Max Pool Size=100;"
  }
}
```

## Building and Running

### Using Make

```bash
# Restore packages
make restore

# Build the solution
make build

# Run the API (migrations run automatically on startup)
make run

# Run tests
make test

# Clean build artifacts
make clean
```

### Using dotnet CLI

```bash
# Restore packages
dotnet restore ConfigService.sln

# Build
dotnet build ConfigService.sln

# Run
dotnet run --project ConfigService.Api/ConfigService.Api.csproj

# Test
dotnet test ConfigService.sln
```

## API Endpoints

### Applications

- `GET /api/v1/applications` - Get all applications
- `GET /api/v1/applications/{id}` - Get application by ID
- `POST /api/v1/applications` - Create new application
- `PUT /api/v1/applications/{id}` - Update application
- `DELETE /api/v1/applications/{id}` - Delete application

### Configurations

- `GET /api/v1/configurations/{id}` - Get configuration by ID
- `POST /api/v1/configurations` - Create new configuration
- `PUT /api/v1/configurations/{id}` - Update configuration
- `DELETE /api/v1/configurations/{id}` - Delete configuration

## API Response Format

### Success Response

```json
{
  "success": true,
  "data": { /* resource data */ },
  "message": "Optional success message",
  "errors": null
}
```

### Error Response

```json
{
  "success": false,
  "data": null,
  "message": "Error description",
  "errors": {
    "fieldName": ["error1", "error2"]
  }
}
```

## Database Schema

### Applications Table

```sql
CREATE TABLE applications (
    id CHAR(26) PRIMARY KEY,
    name NVARCHAR(255) NOT NULL UNIQUE,
    comments NVARCHAR(MAX) NULL,
    created_at DATETIMEOFFSET NOT NULL,
    updated_at DATETIMEOFFSET NOT NULL
);
```

### Configurations Table

```sql
CREATE TABLE configurations (
    id CHAR(26) PRIMARY KEY,
    application_id CHAR(26) NOT NULL,
    config NVARCHAR(MAX) NOT NULL,  -- JSON dictionary
    created_at DATETIMEOFFSET NOT NULL,
    updated_at DATETIMEOFFSET NOT NULL,
    FOREIGN KEY (application_id) REFERENCES applications(id) ON DELETE CASCADE
);
```

## Migrations

Database migrations run automatically on application startup. SQL migration files are located in `ConfigService.Api/Migrations/`:

- `001_CreateMigrationsTable.sql` - Tracking table for migrations
- `002_CreateApplicationsTable.sql` - Applications table
- `003_CreateConfigurationsTable.sql` - Configurations table

## Technology Stack

- **ASP.NET Core 10.0** - Web API framework
- **Microsoft.Data.SqlClient 5.2.0** - SQL Server data provider
- **FluentValidation 11.9.0** - Input validation
- **Ulid 1.3.0** - ULID generation
- **xUnit** - Testing framework

## Development

The API uses:
- Options pattern for configuration
- Dependency injection for all services
- Repository pattern for data access
- Service layer for business logic
- Async/await throughout
- DateTimeOffset for temporal data

## OpenAPI/Swagger

When running in Development mode, OpenAPI documentation is available at:
- `/openapi/v1.json` - OpenAPI specification

## Notes

- Migrations run automatically on startup
- All IDs use ULID format (26 characters)
- Configuration data is stored as JSON in the database
- Foreign key constraints ensure referential integrity
- Cascade delete removes configurations when application is deleted
