using System.Data;
using Microsoft.Data.SqlClient;
using ConfigService.Api.Data;
using ConfigService.Api.Models;

namespace ConfigService.Api.Repositories;

public class ApplicationRepository : IApplicationRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ApplicationRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Application?> GetByIdAsync(string id)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null) throw new InvalidOperationException("Connection is not a SqlConnection");
        
        await using var command = new SqlCommand(@"
            SELECT id, name, comments, created_at, updated_at 
            FROM applications 
            WHERE id = @Id", connection);
        
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Application
            {
                Id = reader.GetString(0),
                Name = reader.GetString(1),
                Comments = reader.IsDBNull(2) ? null : reader.GetString(2),
                CreatedAt = reader.GetDateTimeOffset(3),
                UpdatedAt = reader.GetDateTimeOffset(4)
            };
        }
        return null;
    }

    public async Task<IEnumerable<Application>> GetAllAsync()
    {
        var applications = new List<Application>();
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null) throw new InvalidOperationException("Connection is not a SqlConnection");
        
        await using var command = new SqlCommand(@"
            SELECT id, name, comments, created_at, updated_at 
            FROM applications 
            ORDER BY created_at DESC", connection);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            applications.Add(new Application
            {
                Id = reader.GetString(0),
                Name = reader.GetString(1),
                Comments = reader.IsDBNull(2) ? null : reader.GetString(2),
                CreatedAt = reader.GetDateTimeOffset(3),
                UpdatedAt = reader.GetDateTimeOffset(4)
            });
        }
        return applications;
    }

    public async Task<Application> CreateAsync(Application application)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null) throw new InvalidOperationException("Connection is not a SqlConnection");
        
        await using var command = new SqlCommand(@"
            INSERT INTO applications (id, name, comments, created_at, updated_at)
            VALUES (@Id, @Name, @Comments, @CreatedAt, @UpdatedAt)", connection);

        command.Parameters.AddWithValue("@Id", application.Id);
        command.Parameters.AddWithValue("@Name", application.Name);
        command.Parameters.AddWithValue("@Comments", (object?)application.Comments ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", application.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", application.UpdatedAt);

        await command.ExecuteNonQueryAsync();
        return application;
    }

    public async Task<bool> UpdateAsync(Application application)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null) throw new InvalidOperationException("Connection is not a SqlConnection");
        
        await using var command = new SqlCommand(@"
            UPDATE applications 
            SET name = @Name, 
                comments = @Comments, 
                updated_at = @UpdatedAt
            WHERE id = @Id", connection);

        command.Parameters.AddWithValue("@Id", application.Id);
        command.Parameters.AddWithValue("@Name", application.Name);
        command.Parameters.AddWithValue("@Comments", (object?)application.Comments ?? DBNull.Value);
        command.Parameters.AddWithValue("@UpdatedAt", application.UpdatedAt);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null) throw new InvalidOperationException("Connection is not a SqlConnection");
        
        await using var command = new SqlCommand("DELETE FROM applications WHERE id = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> ExistsAsync(string id)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null) throw new InvalidOperationException("Connection is not a SqlConnection");
        
        await using var command = new SqlCommand("SELECT COUNT(*) FROM applications WHERE id = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);

        var count = (int)(await command.ExecuteScalarAsync() ?? 0);
        return count > 0;
    }

    public async Task<bool> NameExistsAsync(string name, string? excludeId = null)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync() as SqlConnection;
        if (connection == null) throw new InvalidOperationException("Connection is not a SqlConnection");
        
        SqlCommand command;
        if (excludeId != null)
        {
            command = new SqlCommand("SELECT COUNT(*) FROM applications WHERE name = @Name AND id != @ExcludeId", connection);
            command.Parameters.AddWithValue("@Name", name);
            command.Parameters.AddWithValue("@ExcludeId", excludeId);
        }
        else
        {
            command = new SqlCommand("SELECT COUNT(*) FROM applications WHERE name = @Name", connection);
            command.Parameters.AddWithValue("@Name", name);
        }

        await using (command)
        {
            var count = (int)(await command.ExecuteScalarAsync() ?? 0);
            return count > 0;
        }
    }
}
