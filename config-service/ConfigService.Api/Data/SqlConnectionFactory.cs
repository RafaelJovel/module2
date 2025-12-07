using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace ConfigService.Api.Data;

public class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly DatabaseOptions _options;

    public SqlConnectionFactory(IOptions<DatabaseOptions> options)
    {
        _options = options.Value;
    }

    public async Task<IDbConnection> CreateConnectionAsync()
    {
        var connection = new SqlConnection(_options.ConnectionString);
        await connection.OpenAsync();
        return connection;
    }
}
