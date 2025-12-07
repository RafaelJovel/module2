using System.Reflection;
using Microsoft.Data.SqlClient;
using ConfigService.Api.Data;

namespace ConfigService.Api.Migrations;

public class MigrationRunner
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ILogger<MigrationRunner> _logger;

    public MigrationRunner(IDbConnectionFactory connectionFactory, ILogger<MigrationRunner> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public async Task RunMigrationsAsync()
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null)
        {
            throw new InvalidOperationException("Connection is not a SqlConnection");
        }

        // Get all migration files from the Migrations folder
        var assembly = Assembly.GetExecutingAssembly();
        var migrationFiles = assembly.GetManifestResourceNames()
            .Where(name => name.Contains(".Migrations.") && name.EndsWith(".sql"))
            .OrderBy(name => name)
            .ToList();

        if (migrationFiles.Count == 0)
        {
            // If embedded resources not found, try reading from file system
            var migrationsPath = Path.Combine(AppContext.BaseDirectory, "Migrations");
            if (Directory.Exists(migrationsPath))
            {
                migrationFiles = Directory.GetFiles(migrationsPath, "*.sql")
                    .OrderBy(f => f)
                    .ToList();
            }
        }

        foreach (var migrationFile in migrationFiles)
        {
            var migrationName = Path.GetFileName(migrationFile);
            
            // Check if migration has already been applied
            if (await IsMigrationAppliedAsync(connection, migrationName))
            {
                _logger.LogInformation("Migration {MigrationName} already applied, skipping", migrationName);
                continue;
            }

            // Read migration SQL
            string sql;
            if (migrationFile.Contains("::"))
            {
                // Embedded resource
                await using var stream = assembly.GetManifestResourceStream(migrationFile);
                if (stream == null)
                {
                    _logger.LogWarning("Could not find migration resource: {MigrationFile}", migrationFile);
                    continue;
                }
                using var reader = new StreamReader(stream);
                sql = await reader.ReadToEndAsync();
            }
            else
            {
                // File system
                sql = await File.ReadAllTextAsync(migrationFile);
            }

            // Execute migration
            _logger.LogInformation("Applying migration: {MigrationName}", migrationName);
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            await command.ExecuteNonQueryAsync();

            // Record migration
            await RecordMigrationAsync(connection, migrationName);
            _logger.LogInformation("Migration {MigrationName} applied successfully", migrationName);
        }
    }

    private async Task<bool> IsMigrationAppliedAsync(SqlConnection connection, string migrationName)
    {
        // First check if migrations table exists
        await using var checkTableCommand = connection.CreateCommand();
        checkTableCommand.CommandText = @"
            SELECT COUNT(*) 
            FROM INFORMATION_SCHEMA.TABLES 
            WHERE TABLE_NAME = 'migrations'";
        
        var tableExists = (int)await checkTableCommand.ExecuteScalarAsync()! > 0;
        if (!tableExists)
        {
            return false;
        }

        // Check if migration has been applied
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM migrations WHERE name = @Name";
        command.Parameters.AddWithValue("@Name", migrationName);
        var count = (int)await command.ExecuteScalarAsync()!;
        return count > 0;
    }

    private async Task RecordMigrationAsync(SqlConnection connection, string migrationName)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO migrations (name, applied_at) 
            VALUES (@Name, SYSDATETIMEOFFSET())";
        command.Parameters.AddWithValue("@Name", migrationName);
        await command.ExecuteNonQueryAsync();
    }
}
