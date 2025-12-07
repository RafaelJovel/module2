# Implementation Plan Prompt for Config Service REST API

## Task

I need your help creating a **comprehensive implementation plan** for a REST Web API service based on the detailed specifications provided below. This plan should serve as a complete roadmap before any code is written.

## What I Need From You

Please create a detailed implementation plan that includes:

1. **Complete Dependencies List**
   - All NuGet packages with their EXACT version numbers as specified
   - No additional packages unless absolutely necessary (requires my approval first)

2. **File and Folder Structure**
   - Complete solution structure
   - All projects (API, Tests, etc.)
   - Directory organization within each project
   - List of all files that need to be created

3. **Architectural Patterns**
   - Overall architecture approach
   - Design patterns to be used (Repository pattern, Factory pattern, etc.)
   - Dependency injection strategy
   - Error handling approach
   - API response format standards

4. **Implementation Order**
   - Step-by-step sequence for building this service
   - What to build first, second, third, etc.
   - Dependencies between components

## CRITICAL REQUIREMENTS

⚠️ **STRICT ADHERENCE REQUIRED**: You MUST follow ALL specifications in this document exactly as written. Do not deviate from:
- The specified technology versions
- The data models and their column definitions
- The API endpoint definitions
- The architectural requirements (no ORM, direct SQL, etc.)
- The testing requirements
- The migration system design

⚠️ **NO ADDITIONAL DEPENDENCIES**: Do NOT suggest additional NuGet packages, libraries, or tools beyond what is specified without explicitly asking for my approval first. If you believe something additional is needed, ask me about it.

⚠️ **ASK QUESTIONS**: If anything in the specifications is unclear or you need more information to create a complete plan, please ask me before proceeding.

---

## DETAILED SPECIFICATIONS

### Tech Stack

The following technologies and versions MUST be used exactly as specified:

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

**Additional required package:**
- Ulid package (>= 1.3.0) for ULID generation

### Data Models

**Application Entity**
- DB Table: `applications`
- Columns:
  - `id`: (primary key) datatype: CHAR(26) for ULID
  - `name`: unique datatype: NVARCHAR(256)
  - `comments`: datatype: NVARCHAR(1024)

**Configuration Entity**
- DB Table: `configurations`
- Columns:
  - `id`: (primary key) datatype: CHAR(26) for ULID
  - `application_id`: (foreign key) datatype: CHAR(26) for ULID
  - `name`: datatype: NVARCHAR(256) - expected to be unique per application
  - `comments`: datatype: NVARCHAR(1024)
  - `config`: Dictionary with name/value pairs datatype: NVARCHAR(MAX) storing JSON

### API Endpoints

All endpoints must be prefixed with `/api/v1`

**Applications Endpoints:**
- `POST /applications` - Create a new application
- `PUT /applications/{id}` - Update an existing application
- `GET /applications/{id}` - Get a specific application (includes list of all related configuration IDs)
- `GET /applications` - Get all applications

**Configurations Endpoints:**
- `POST /configurations` - Create a new configuration
- `PUT /configurations/{id}` - Update an existing configuration
- `GET /configurations/{id}` - Get a specific configuration

### Data Persistence Requirements

**CRITICAL**: This project will **NOT** be using an ORM (such as Entity Framework Core). The implementation must manage and issue SQL statements directly using ADO.NET.

The connection management must use:
- `Microsoft.Data.SqlClient` for SQL Server connectivity
- Built-in connection pooling (configured via connection string)
- Dependency injection for IDbConnection or custom connection factory
- Async/await patterns for ALL database operations
- ULID generation using `Ulid.NewUlid()` from the Ulid package

### Database Migration System

Implement a custom migration system that includes:

1. A `migrations` database table with appropriate fields:
   - id
   - version
   - name
   - applied_at
   - etc.

2. A `Migrations/` folder to hold the `*.sql` migration files

3. A `MigrationRunner.cs` file to implement the migration system logic

4. A `MigrationRunnerTests.cs` file to test the migration system

### Automated Testing Requirements

**MANDATORY**:
- ALL code files MUST have an associated unit test that focuses on 80% of the most important scenarios
- ALL unit tests will have a `Tests.cs` suffix and be located in a parallel test project structure
- Use xUnit as the testing framework
- Use WebApplicationFactory for integration tests
- Follow standard .NET conventions for test project structure (e.g., `ConfigService.Api.Tests/`)

### Date and Time Handling

Use `DateTimeOffset` for all date and time operations to ensure UTC time is properly handled. Follow .NET best practices for temporal data.

### Authentication

Not required now. This is a future feature - do not plan for it in the initial implementation.

### Service Configuration

- Use `appsettings.json` and `appsettings.Development.json` for configuration
- For sensitive data during development, use User Secrets
- Use the Options pattern with `IOptions<T>` or `IConfiguration` to access configuration values
- Configuration should include:
  - Database connection string
  - Logging level
  - Other environment-specific settings

### Developer Experience

The solution must support the following `dotnet` CLI commands:
- `dotnet build` - Build the solution
- `dotnet run` - Run the application
- `dotnet test` - Run all tests
- `dotnet watch run` - Run with hot reload

Additionally, create a `Makefile` with targets for common tasks (`test`, `run`, `build`, `migrate`, etc.) that wrap the dotnet CLI commands for convenience.

### Project Structure

Follow standard .NET solution structure:
- Solution file (`.sln`)
- Main API project (e.g., `ConfigService.Api/`)
- Test project (e.g., `ConfigService.Api.Tests/`)
- Consider additional projects for separation of concerns if needed (but ask first before suggesting this)

---

## Deliverable

Please provide a comprehensive implementation plan that addresses all of the above requirements. The plan should be detailed enough that it can be followed step-by-step to build this service from scratch.

Remember:
- ✅ Follow ALL specifications exactly
- ✅ Use EXACT version numbers specified
- ✅ Ask questions if anything is unclear
- ❌ Do NOT add dependencies without approval
- ❌ Do NOT use an ORM (Entity Framework, Dapper, etc.)
- ❌ Do NOT deviate from the specified architecture

Thank you!
