# Comprehensive Implementation Plan for Config Service REST API

## 1. Complete Dependencies List

### Main API Project (`ConfigService.Api.csproj`)
```xml
<PackageReference Include="Microsoft.Data.SqlClient" Version="5.2.0" />
<PackageReference Include="FluentValidation" Version="11.9.0" />
<PackageReference Include="FluentValidation.DependencyInjectionExtensions" Version="11.9.0" />
<PackageReference Include="Microsoft.Extensions.Options" Version="8.0.0" />
<PackageReference Include="Ulid" Version="1.3.0" />
```

### Test Project (`ConfigService.Api.Tests.csproj`)
```xml
<PackageReference Include="xUnit" Version="2.6.6" />
<PackageReference Include="xunit.runner.visualstudio" Version="2.5.6" />
<PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="8.0.0" />
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
```

**Note:** FluentValidation.DependencyInjectionExtensions is needed to register validators with DI container. Microsoft.NET.Test.Sdk is required to run xUnit tests.

## 2. File and Folder Structure

```
ConfigService/
├── ConfigService.sln
├── Makefile
├── .gitignore
├── ConfigService.Api/
│   ├── ConfigService.Api.csproj
│   ├── Program.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── Controllers/
│   │   ├── ApplicationsController.cs
│   │   └── ConfigurationsController.cs
│   ├── Models/
│   │   ├── Application.cs
│   │   ├── Configuration.cs
│   │   ├── ApiResponse.cs
│   │   └── DTOs/
│   │       ├── CreateApplicationRequest.cs
│   │       ├── UpdateApplicationRequest.cs
│   │       ├── ApplicationResponse.cs
│   │       ├── CreateConfigurationRequest.cs
│   │       ├── UpdateConfigurationRequest.cs
│   │       └── ConfigurationResponse.cs
│   ├── Repositories/
│   │   ├── IApplicationRepository.cs
│   │   ├── ApplicationRepository.cs
│   │   ├── IConfigurationRepository.cs
│   │   └── ConfigurationRepository.cs
│   ├── Services/
│   │   ├── IApplicationService.cs
│   │   ├── ApplicationService.cs
│   │   ├── IConfigurationService.cs
│   │   └── ConfigurationService.cs
│   ├── Validators/
│   │   ├── CreateApplicationRequestValidator.cs
│   │   ├── UpdateApplicationRequestValidator.cs
│   │   ├── CreateConfigurationRequestValidator.cs
│   │   └── UpdateConfigurationRequestValidator.cs
│   ├── Data/
│   │   ├── IDbConnectionFactory.cs
│   │   ├── SqlConnectionFactory.cs
│   │   └── DatabaseOptions.cs
│   ├── Migrations/
│   │   ├── MigrationRunner.cs
│   │   ├── 001_CreateMigrationsTable.sql
│   │   ├── 002_CreateApplicationsTable.sql
│   │   └── 003_CreateConfigurationsTable.sql
│   └── Middleware/
│       └── ExceptionHandlingMiddleware.cs
└── ConfigService.Api.Tests/
    ├── ConfigService.Api.Tests.csproj
    ├── Controllers/
    │   ├── ApplicationsControllerTests.cs
    │   └── ConfigurationsControllerTests.cs
    ├── Repositories/
    │   ├── ApplicationRepositoryTests.cs
    │   └── ConfigurationRepositoryTests.cs
    ├── Services/
    │   ├── ApplicationServiceTests.cs
    │   └── ConfigurationServiceTests.cs
    ├── Validators/
    │   ├── CreateApplicationRequestValidatorTests.cs
    │   ├── UpdateApplicationRequestValidatorTests.cs
    │   ├── CreateConfigurationRequestValidatorTests.cs
    │   └── UpdateConfigurationRequestValidatorTests.cs
    ├── Migrations/
    │   └── MigrationRunnerTests.cs
    ├── Integration/
    │   ├── ApplicationsApiTests.cs
    │   └── ConfigurationsApiTests.cs
    └── TestHelpers/
        ├── CustomWebApplicationFactory.cs
        └── DatabaseFixture.cs
```

## 3. Architectural Patterns

### Overall Architecture
- **Layered Architecture**: Controllers → Services → Repositories → Database
- **Separation of Concerns**: Clear boundaries between API, business logic, and data access
- **Dependency Inversion**: All layers depend on abstractions (interfaces)

### Design Patterns

1. **Repository Pattern**
   - Abstracts data access logic
   - Interfaces: `IApplicationRepository`, `IConfigurationRepository`
   - Implementations handle all SQL operations using ADO.NET

2. **Factory Pattern**
   - `IDbConnectionFactory` for creating database connections
   - Manages connection lifecycle and configuration
   - Returns `IDbConnection` instances for repositories

3. **Service Layer Pattern**
   - Business logic layer between controllers and repositories
   - Orchestrates operations, handles transactions
   - Interfaces: `IApplicationService`, `IConfigurationService`

4. **DTO Pattern**
   - Separate request/response models from domain entities
   - Clear API contracts
   - Validation happens on DTOs, not domain models

5. **Options Pattern**
   - `DatabaseOptions` class for configuration binding
   - Use `IOptions<DatabaseOptions>` in services

### Dependency Injection Strategy

```csharp
// Program.cs registrations
builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection("Database"));
builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();
builder.Services.AddScoped<IConfigurationRepository, ConfigurationRepository>();
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<IConfigurationService, ConfigurationService>();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
```

### Error Handling Approach

1. **Global Exception Handling Middleware**
   - Catches all unhandled exceptions
   - Returns consistent error responses
   - Logs errors appropriately

2. **Result Pattern for Service Layer**
   - Services return Result<T> or similar
   - Encapsulates success/failure without exceptions
   - Controllers map results to appropriate HTTP status codes

3. **Database Error Handling**
   - Catch SqlException specifically
   - Handle constraint violations (unique, foreign key)
   - Wrap in domain-specific exceptions when needed

4. **Validation Errors**
   - FluentValidation automatic integration
   - Returns 400 Bad Request with validation details
   - Consistent error response format

### API Response Format Standards

**Success Response:**
```json
{
  "success": true,
  "data": { /* resource data */ },
  "message": null,
  "errors": null
}
```

**Error Response:**
```json
{
  "success": false,
  "data": null,
  "message": "Error description",
  "errors": {
    "field1": ["error1", "error2"],
    "field2": ["error1"]
  }
}
```

**Status Codes:**
- 200 OK: Successful GET
- 201 Created: Successful POST
- 204 No Content: Successful PUT
- 400 Bad Request: Validation errors
- 404 Not Found: Resource not found
- 500 Internal Server Error: Server errors

## 4. Implementation Order

### Phase 1: Project Setup & Infrastructure (Steps 1-6)
1. **Create Solution Structure**
   - Create solution file
   - Create ConfigService.Api project (Web API template)
   - Create ConfigService.Api.Tests project (xUnit template)
   - Add project references

2. **Configure NuGet Packages**
   - Add all required packages to both projects
   - Verify versions match specifications

3. **Setup Configuration Files**
   - Create appsettings.json with database connection string
   - Create appsettings.Development.json
   - Initialize user secrets for development

4. **Create Database Infrastructure**
   - Implement `DatabaseOptions` class
   - Implement `IDbConnectionFactory` interface
   - Implement `SqlConnectionFactory` class
   - Add tests for connection factory

5. **Create Makefile**
   - Add targets: build, test, run, migrate, clean, restore
   - Wrap dotnet CLI commands

6. **Create .gitignore**
   - Standard .NET gitignore
   - Exclude bin/, obj/, user secrets, etc.

### Phase 2: Migration System (Steps 7-9)
7. **Create Migration SQL Files**
   - 001_CreateMigrationsTable.sql
   - 002_CreateApplicationsTable.sql
   - 003_CreateConfigurationsTable.sql

8. **Implement MigrationRunner**
   - Read SQL files from Migrations folder
   - Track applied migrations in database
   - Apply pending migrations in order
   - Use async/await for all operations

9. **Create MigrationRunner Tests**
   - Test migration detection
   - Test migration application
   - Test idempotency (running twice)

### Phase 3: Domain Models & DTOs (Steps 10-11)
10. **Create Domain Models**
    - Application.cs entity
    - Configuration.cs entity
    - Use ULID for IDs (string/CHAR(26))
    - Use DateTimeOffset for timestamps

11. **Create DTOs**
    - Request DTOs (Create/Update for both entities)
    - Response DTOs (include calculated fields)
    - ApiResponse wrapper class

### Phase 4: Data Access Layer (Steps 12-15)
12. **Implement Application Repository**
    - IApplicationRepository interface
    - ApplicationRepository implementation
    - All CRUD operations using ADO.NET
    - Async methods with SqlCommand and SqlDataReader
    - ULID generation for new records

13. **Implement Application Repository Tests**
    - Test all repository methods
    - Use real SQL Server (test database)
    - Setup/teardown for each test
    - Test edge cases

14. **Implement Configuration Repository**
    - IConfigurationRepository interface
    - ConfigurationRepository implementation
    - JSON serialization for config dictionary
    - Foreign key handling

15. **Implement Configuration Repository Tests**
    - Similar to Application repository tests
    - Test JSON serialization/deserialization
    - Test foreign key constraints

### Phase 5: Validation Layer (Steps 16-19)
16. **Create Application Validators**
    - CreateApplicationRequestValidator
    - UpdateApplicationRequestValidator
    - Rules for name, comments length
    - Uniqueness checks (if needed)

17. **Create Configuration Validators**
    - CreateConfigurationRequestValidator
    - UpdateConfigurationRequestValidator
    - Validate application_id exists
    - Validate config dictionary structure

18. **Implement Validator Tests (Applications)**
    - Test valid inputs
    - Test invalid inputs (too long, empty, etc.)
    - Test edge cases

19. **Implement Validator Tests (Configurations)**
    - Similar to application validators
    - Test JSON validation

### Phase 6: Service Layer (Steps 20-23)
20. **Implement Application Service**
    - IApplicationService interface
    - ApplicationService implementation
    - Business logic (if any)
    - Orchestrate repository calls
    - Handle application-specific errors

21. **Implement Application Service Tests**
    - Mock repository dependencies
    - Test business logic
    - Test error scenarios

22. **Implement Configuration Service**
    - IConfigurationService interface
    - ConfigurationService implementation
    - Verify application exists before creating config
    - JSON handling logic

23. **Implement Configuration Service Tests**
    - Mock repository dependencies
    - Test cascading operations
    - Test error scenarios

### Phase 7: API Controllers (Steps 24-27)
24. **Implement ApplicationsController**
    - POST /api/v1/applications
    - PUT /api/v1/applications/{id}
    - GET /api/v1/applications/{id}
    - GET /api/v1/applications
    - Return appropriate status codes
    - Use ApiResponse wrapper

25. **Implement ApplicationsController Tests**
    - Unit tests with mocked services
    - Test each endpoint
    - Test validation integration
    - Test error responses

26. **Implement ConfigurationsController**
    - POST /api/v1/configurations
    - PUT /api/v1/configurations/{id}
    - GET /api/v1/configurations/{id}
    - Return appropriate status codes

27. **Implement ConfigurationsController Tests**
    - Similar to ApplicationsController tests

### Phase 8: Middleware & Error Handling (Steps 28-29)
28. **Implement Exception Handling Middleware**
    - Catch all unhandled exceptions
    - Return consistent error responses
    - Log errors
    - Handle specific exception types

29. **Implement Middleware Tests**
    - Test exception catching
    - Test response format
    - Test logging integration

### Phase 9: Program.cs Configuration (Step 30)
30. **Configure Program.cs**
    - Register all services
    - Configure middleware pipeline
    - Add FluentValidation
    - Configure JSON serialization
    - Add Swagger/OpenAPI (minimal)
    - Add logging configuration

### Phase 10: Integration Tests (Steps 31-32)
31. **Create Test Infrastructure**
    - CustomWebApplicationFactory
    - DatabaseFixture for test database setup
    - Helper methods for creating test data

32. **Implement Integration Tests**
    - ApplicationsApiTests (end-to-end tests)
    - ConfigurationsApiTests (end-to-end tests)
    - Test full request/response cycles
    - Test database persistence

### Phase 11: Final Polish (Steps 33-35)
33. **Run All Tests**
    - Execute `dotnet test`
    - Ensure all tests pass
    - Verify code coverage

34. **Manual Testing**
    - Run application with `dotnet run`
    - Test endpoints with curl or Postman
    - Verify migration system works
    - Test error scenarios

35. **Documentation**
    - Add README.md with setup instructions
    - Document API endpoints
    - Document migration system
    - Add development workflow notes

## Key Technical Details

### ADO.NET Implementation Pattern
```csharp
public async Task<Application?> GetByIdAsync(string id)
{
    await using var connection = await _connectionFactory.CreateConnectionAsync();
    await using var command = connection.CreateCommand();
    command.CommandText = "SELECT id, name, comments FROM applications WHERE id = @Id";
    command.Parameters.AddWithValue("@Id", id);
    
    await using var reader = await command.ExecuteReaderAsync();
    if (await reader.ReadAsync())
    {
        return new Application
        {
            Id = reader.GetString(0),
            Name = reader.GetString(1),
            Comments = reader.IsDBNull(2) ? null : reader.GetString(2)
        };
    }
    return null;
}
```

### ULID Generation
```csharp
var id = Ulid.NewUlid().ToString(); // Generates CHAR(26) compatible string
```

### JSON Handling for Config Dictionary
```csharp
using System.Text.Json;

// Serialize
var configJson = JsonSerializer.Serialize(configDictionary);
command.Parameters.AddWithValue("@Config", configJson);

// Deserialize
var configDictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(configJson);
```

### Connection String Format
```json
{
  "Database": {
    "ConnectionString": "Server=localhost;Database=ConfigService;User Id=sa;Password=YourPassword;TrustServerCertificate=True;Min Pool Size=5;Max Pool Size=100;"
  }
}
```

## Questions Before Implementation

1. **Test Database Strategy**: Should integration tests use:
   - A dedicated test database that's cleaned between tests?
   - In-memory database? (Not applicable for SQL Server without containers)
   - Docker container for SQL Server 2022?

2. **Migration Runner Execution**: Should migrations run:
   - Automatically on application startup?
   - Via a separate `make migrate` command?
   - Both options available?

3. **Application Response Format**: When GET /applications/{id} returns "list of all related configuration IDs", should this be:
   - Just an array of ULID strings?
   - Array of objects with {id, name}?

4. **Error Detail Level**: For production vs development, should we:
   - Return full exception details in development only?
   - Hide SQL errors in production?

5. **GET /applications Pagination**: The GET all applications endpoint - should this:
   - Return all applications (no pagination)?
   - Include pagination support (page, pageSize)?

## Summary

This plan follows all specifications exactly:
- ✅ No ORM - using pure ADO.NET with Microsoft.Data.SqlClient
- ✅ Exact versions specified for all packages
- ✅ ULID for primary keys (CHAR(26))
- ✅ Custom migration system
- ✅ FluentValidation for input validation
- ✅ Comprehensive testing strategy with xUnit
- ✅ Repository pattern with async/await
- ✅ DateTimeOffset for temporal data
- ✅ Options pattern for configuration
- ✅ All standard dotnet CLI commands supported
- ✅ Makefile for convenience

The implementation can proceed once the questions above are clarified.
