using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace eCommerce.Infrastructure.DbContext;

/// <summary>
/// Ensures the PostgreSQL schema (and optional seed users) exist on startup.
/// </summary>
public class PostgresDatabaseInitializer(
    DapperDbContext dbContext,
    IConfiguration configuration,
    ILogger<PostgresDatabaseInitializer> logger)
{
    private const string CreateUsersTableSql = """
        CREATE TABLE IF NOT EXISTS public."Users"
        (
            "UserID" uuid NOT NULL,
            "PersonName" character varying(50) NOT NULL,
            "Email" character varying(50) NOT NULL,
            "Password" character varying(50) NOT NULL,
            "Gender" character varying(15),
            CONSTRAINT "Users_pkey" PRIMARY KEY ("UserID")
        );
        """;

    private const string SeedUsersSql = """
        INSERT INTO public."Users" ("UserID", "Email", "PersonName", "Gender", "Password")
        VALUES
            ('c32f8b42-60e6-4c02-90a7-9143ab37189f', 'test1@example.com', 'John Doe', 'Male', 'password1'),
            ('8ff22c7d-18c7-4ef0-a0ac-988ecb2ac7f5', 'test2@example.com', 'Jane Smith', 'Female', 'password2')
        ON CONFLICT ("UserID") DO NOTHING;
        """;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var autoInitialize = configuration.GetValue("Database:AutoInitialize", true);
        if (!autoInitialize)
        {
            return;
        }

        var seedSampleData = configuration.GetValue("Database:SeedSampleData", true);
        const int maxAttempts = 5;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await using var connection = new NpgsqlConnection(dbContext.ConnectionString);
                await connection.OpenAsync(cancellationToken);
                await connection.ExecuteAsync(CreateUsersTableSql);

                if (seedSampleData)
                {
                    var existingCount = await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM public.\"Users\";");
                    if (existingCount == 0)
                    {
                        await connection.ExecuteAsync(SeedUsersSql);
                        logger.LogInformation("Seeded initial sample users into PostgreSQL.");
                    }
                }

                logger.LogInformation("PostgreSQL Users schema verified successfully.");
                return;
            }
            catch (Exception ex) when (attempt < maxAttempts && !cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(ex, "PostgreSQL not ready yet (attempt {Attempt}/{MaxAttempts}). Retrying in 2s...", attempt, maxAttempts);
                await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to initialize PostgreSQL schema on startup. Service will continue starting and retry on incoming requests.");
                return;
            }
        }
    }
}
