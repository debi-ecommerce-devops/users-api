using Dapper;
using eCommerce.Infrastructure.DbContext;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace eCommerce.API.HealthChecks;

/// <summary>
/// Verifies PostgreSQL database connectivity for readiness probes.
/// </summary>
public class PostgresHealthCheck(DapperDbContext dbContext) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new NpgsqlConnection(dbContext.ConnectionString);
            await connection.OpenAsync(cancellationToken);
            await connection.ExecuteScalarAsync<int>("SELECT 1;");
            return HealthCheckResult.Healthy("PostgreSQL connection is healthy.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("PostgreSQL connection check failed.", ex);
        }
    }
}
