using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContext;
using eCommerce.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Infrastructure;

/// <summary>
/// Provides an extension method for registering the Infrastructure layer's
/// repositories and database context into the DI container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers Infrastructure layer dependencies, including repository
    /// implementations and the Dapper database context.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped(_ =>
        {
            var host = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";
            var port = Environment.GetEnvironmentVariable("DB_PORT") ?? "5432";
            var databaseName = Environment.GetEnvironmentVariable("DB_NAME") ?? "eCommerceUsers";
            var username = Environment.GetEnvironmentVariable("DB_USERNAME")
                ?? Environment.GetEnvironmentVariable("DB_USER")
                ?? "postgres";
            var password = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "postgres";

            var template = configuration.GetConnectionString("PostgresConnection")
                ?? "Host=$DB_HOST;Port=$DB_PORT;Database=$DB_NAME;Username=$DB_USERNAME;Password=$DB_PASSWORD";

            var connectionString = template
                .Replace("$DB_HOST", host)
                .Replace("$DB_PORT", port)
                .Replace("$DB_NAME", databaseName)
                .Replace("$DB_USERNAME", username)
                .Replace("$DB_PASSWORD", password);

            return new DapperDbContext(connectionString);
        });

        services.AddScoped<PostgresDatabaseInitializer>();

        return services;
    }
}