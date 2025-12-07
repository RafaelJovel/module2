# Config Service Pre-prompt Planning

This document contains details necessary to create a prompt, which will later be used to create an implementation plan for a REST Web API. Please review the contents of this file and recommend a PROMPT that can be sent to an AI coding assistant for help with creating a plan for this service. 

The prompt should:
- ask the assistant to create a comprehensive plan that includes dependencies, file/folder structure, and architectural patterns.
- recommend strict adherence to ALL of the details in this document.
- strongly encourage the assistant to not add any additional dependencies without approval.
- encourage the assistant to ask for more information if they need it.

## Tech Stack

| Area                 | Choice                      | Version |
|----------------------|-----------------------------|---------|
| Language             | C#                          | 12      |
| Framework            | .NET                        | 8.0     |
| Web framework        | ASP.NET Core Web API        | 8.0     |
| Validation           | FluentValidation            | 11.9.0  |
| Service config       | Microsoft.Extensions.Options| 8.0.0   |
| Testing framework    | xUnit                       | 2.6.6   |
| Testing HTTP helper  | WebApplicationFactory       | 8.0.0   |
| Database engine      | SQL Server                  | 2022    |
| .NET DB adapter      | Microsoft.Data.SqlClient    | 5.2.0   |

It is very IMPORTANT the prompt stress the importance of including these SPECIFIC version numbers.

## Data Models

**Application**
DB Table: applications
Columns:
  - id: (primary key) datatype: CHAR(26) for ULID
  - name: unique datatype: NVARCHAR(256)
  - comments: datatype: NVARCHAR(1024)

**Configurations**
DB Table: configurations
Columns:
    - id: (primary key) datatype: CHAR(26) for ULID
    - application_id: (foreign key) datatype: CHAR(26) for ULID
    - name: datatype: NVARCHAR(256) expected to be unique per application
    - comments: datatype: NVARCHAR(1024)
    - config: Dictionary with name/value pairs datatype: NVARCHAR(MAX) storing JSON

## API Endpoints

Should be prefixed with `/api/v1`

**Applications**
  - POST `/applications`
  - PUT `/applications/{id}`
  - GET `/applications/{id}` (includes list of all related configuration.ids)
  - GET `/applications`

**Configurations**
  - POST `/configurations`
  - PUT `/configurations/{id}`
  - GET `/configurations/{id}`

## Data Persistence

This project will NOT be using an ORM (such as Entity Framework Core). Rather, it will manage and issue SQL statements directly using ADO.NET.

The connection management should use the following components:
- Microsoft.Data.SqlClient for SQL Server connectivity
- Built-in connection pooling (configured via connection string)
- Dependency injection for IDbConnection or custom connection factory
- Async/await patterns for all database operations
- ULID generation using Ulid.NewUlid() from the Ulid package (>= 1.3.0)

## Data Schema

Implement a migration system that includes:
- A `migrations` database table with appropriate fields (id, version, name, applied_at, etc.)
- A `Migrations/` folder to hold the `*.sql` migration files
- A `MigrationRunner.cs` file to implement the migration system
- A `MigrationRunnerTests.cs` file to test the migration system

## Automated Testing

- ALL code files MUST have an associated unit test that focuses on 80% of the most important scenarios in the file it is testing.
- ALL unit tests will have a `Tests.cs` suffix and be located in a parallel test project structure.
- Use xUnit for the testing framework
- Use WebApplicationFactory for integration tests
- Consider using a separate `Tests/` or `.Tests` project following standard .NET conventions

## Dates and times

Use DateTimeOffset for all date and time operations to ensure UTC time is properly handled. Follow .NET best practices for temporal data.

## Authentication

This is a future feature. We do not have to plan for this now.

## Service Configuration

Use `appsettings.json` and `appsettings.Development.json` for configuration. For sensitive data, use User Secrets during development. Use the Options pattern with `IOptions<T>` or `IConfiguration` to access configuration values such as database connection string, logging level, etc.

## Developer Experience

Use the `dotnet` CLI for all development tasks:
- `dotnet build` - Build the solution
- `dotnet run` - Run the application
- `dotnet test` - Run all tests
- `dotnet watch run` - Run with hot reload

A `Makefile` with targets for all common tasks (`test`, `run`, `build`, `migrate`, etc.) that wrap the dotnet CLI commands for convenience.

## Project Structure

Follow standard .NET solution structure:
- Solution file (`.sln`)
- Main API project (e.g., `ConfigService.Api/`)
- Test project (e.g., `ConfigService.Api.Tests/`)
- Consider additional projects for separation of concerns if needed
