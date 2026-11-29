using Npgsql;
using System.Data;

namespace eCommerce.Infrastructure.DbContext;

/// <summary>
/// Manages the Dapper-based database connection to PostgreSQL.
/// </summary>
public class DapperDbContext : IDisposable
{
    private readonly NpgsqlConnection _connection;

    /// <summary>
    /// Initializes a new instance of <see cref="DapperDbContext"/> using a resolved PostgreSQL connection string.
    /// </summary>
    /// <param name="connectionString">The fully resolved PostgreSQL connection string.</param>
    public DapperDbContext(string connectionString)
    {
        ConnectionString = connectionString;
        _connection = new NpgsqlConnection(connectionString);
    }

    /// <summary>
    /// Gets the resolved PostgreSQL connection string.
    /// </summary>
    public string ConnectionString { get; }

    /// <summary>
    /// Gets the underlying database connection used for executing Dapper queries.
    /// </summary>
    public IDbConnection DbConnection => _connection;

    /// <summary>
    /// Disposes the underlying PostgreSQL connection at the end of the request scope.
    /// </summary>
    public void Dispose()
    {
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }
}