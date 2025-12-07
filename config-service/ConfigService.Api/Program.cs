using FluentValidation;
using ConfigService.Api.Data;
using ConfigService.Api.Repositories;
using ConfigService.Api.Services;
using ConfigService.Api.Middleware;
using ConfigService.Api.Migrations;

var builder = WebApplication.CreateBuilder(args);

// Configure Database Options
builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection("Database"));

// Register Database Connection Factory
builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

// Register Repositories
builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();
builder.Services.AddScoped<IConfigurationRepository, ConfigurationRepository>();

// Register Services
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<IConfigurationService, ConfigurationService>();

// Register Migration Runner
builder.Services.AddScoped<MigrationRunner>();

// Add FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Add Controllers
builder.Services.AddControllers();

// Add OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

// Run migrations on startup (optional - can be done via make migrate command instead)
using (var scope = app.Services.CreateScope())
{
    var migrationRunner = scope.ServiceProvider.GetRequiredService<MigrationRunner>();
    try
    {
        await migrationRunner.RunMigrationsAsync();
        app.Logger.LogInformation("Database migrations completed successfully");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "An error occurred while running database migrations");
        // Decide whether to continue or throw based on your requirements
        // throw;
    }
}

// Configure the HTTP request pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
