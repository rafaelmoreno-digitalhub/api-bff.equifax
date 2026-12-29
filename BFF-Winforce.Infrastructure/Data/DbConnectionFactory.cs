using System.Data;
using MySqlConnector;

namespace BFF_Winforce.Infrastructure.Data;

// Para cambiar a PostgreSQL: reemplaza MySqlConnection por NpgsqlConnection
// Para SQL Server: reemplaza por SqlConnection (Microsoft.Data.SqlClient)
public sealed class DbConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IDbConnection CreateConnection() => new MySqlConnection(_connectionString);
}
