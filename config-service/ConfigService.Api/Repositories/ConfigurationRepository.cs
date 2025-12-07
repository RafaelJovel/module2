using System.Text.Json;
using Microsoft.Data.SqlClient;
using ConfigService.Api.Data;
using ConfigService.Api.Models;

namespace ConfigService.Api.Repositories;

public class ConfigurationRepository : IConfigurationRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ConfigurationRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Configuration?> GetByIdAsync(string id)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null) throw new InvalidOperationException("Connection is not a SqlConnection");
        
        await using var command = new SqlCommand(@"
            SELECT id, application_id, config, created_at, updated_at 
            FROM configurations 
            WHERE id = @Id", connection);
        
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            var configJson = reader.GetString(2);
            return new Configuration
            {
                Id = reader.GetString(0),
                ApplicationId = reader.GetString(1),
                Config = JsonSerializer.Deserialize<Dictionary<string, string>>(configJson) ?? new Dictionary<string, string>(),
                CreatedAt = reader.GetDateTimeOffset(3),
                UpdatedAt = reader.GetDateTimeOffset(4)
            };
        }
        return null;
    }

    public async Task<IEnumerable<Configuration>> GetByApplicationIdAsync(string applicationId)
    {
        var configurations = new List<Configuration>();
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null) throw new InvalidOperationException("Connection is not a SqlConnection");
        
        await using var command = new SqlCommand(@"
            SELECT id, application_id, config, created_at, updated_at 
            FROM configurations 
            WHERE application_id = @ApplicationId
            ORDER BY created_at DESC", connection);
        
        command.Parameters.AddWithValue("@ApplicationId", applicationId);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var configJson = reader.GetString(2);
            configurations.Add(new Configuration
            {
                Id = reader.GetString(0),
                ApplicationId = reader.GetString(1),
                Config = JsonSerializer.Deserialize<Dictionary<string, string>>(configJson) ?? new Dictionary<string, string>(),
                CreatedAt = reader.GetDateTimeOffset(3),
                UpdatedAt = reader.GetDateTimeOffset(4)
            });
        }
        return configurations;
    }

    public async Task<IEnumerable<string>> GetConfigurationIdsByApplicationIdAsync(string applicationId)
    {
        var ids = new List<string>();
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null) throw new InvalidOperationException("Connection is not a SqlConnection");
        
        await using var command = new SqlCommand(@"
            SELECT id 
            FROM configurations 
            WHERE application_id = @ApplicationId
            ORDER BY created_at DESC", connection);
        
        command.Parameters.AddWithValue("@ApplicationId", applicationId);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            ids.Add(reader.GetString(0));
        }
        return ids;
    }

    public async Task<Configuration> CreateAsync(Configuration configuration)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null) throw new InvalidOperationException("Connection is not a SqlConnection");
        
        await using var command = new SqlCommand(@"
            INSERT INTO configurations (id, application_id, config, created_at, updated_at)
            VALUES (@Id, @ApplicationId, @Config, @CreatedAt, @UpdatedAt)", connection);

        var configJson = JsonSerializer.Serialize(configuration.Config);
        
        command.Parameters.AddWithValue("@Id", configuration.Id);
        command.Parameters.AddWithValue("@ApplicationId", configuration.ApplicationId);
        command.Parameters.AddWithValue("@Config", configJson);
        command.Parameters.AddWithValue("@CreatedAt", configuration.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", configuration.UpdatedAt);

        await command.ExecuteNonQueryAsync();
        return configuration;
    }

    public async Task<bool> UpdateAsync(Configuration configuration)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null) throw new InvalidOperationException("Connection is not a SqlConnection");
        
        await using var command = new SqlCommand(@"
            UPDATE configurations 
            SET config = @Config, 
                updated_at = @UpdatedAt
            WHERE id = @Id", connection);

        var configJson = JsonSerializer.Serialize(configuration.Config);
        
        command.Parameters.AddWithValue("@Id", configuration.Id);
        command.Parameters.AddWithValue("@Config", configJson);
        command.Parameters.AddWithValue("@UpdatedAt", configuration.UpdatedAt);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null) throw new InvalidOperationException("Connection is not a SqlConnection");
        
        await using var command = new SqlCommand("DELETE FROM configurations WHERE id = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> ExistsAsync(string id)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null) throw new InvalidOperationException("Connection is not a SqlConnection");
        
        await using var command = new SqlCommand("SELECT COUNT(*) FROM configurations WHERE id = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);

        var count = (int)(await command.ExecuteScalarAsync() ?? 0);
        return count > 0;
    }
}
