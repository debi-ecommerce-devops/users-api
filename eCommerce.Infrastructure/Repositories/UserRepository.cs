using Dapper;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContext;

namespace eCommerce.Infrastructure.Repositories;

public class UserRepository(DapperDbContext dbContext) : IUserRepository
{
    private readonly DapperDbContext _dbContext = dbContext;

    /// <inheritdoc/>
    public async Task<ApplicationUser?> AddUserAsync(ApplicationUser user)
    {
        if (user == null) return null;

        user.UserID = Guid.NewGuid();
        const string query = """
            INSERT INTO public."Users" ("UserID", "Email", "PersonName", "Gender", "Password")
            VALUES (@UserID, @Email, @PersonName, @Gender, @Password)
            """;

        int rowsAffected = await _dbContext.DbConnection.ExecuteAsync(query, user);
        return rowsAffected > 0 ? user : null;
    }

    /// <inheritdoc/>
    public async Task<ApplicationUser?> GetByEmailAndPasswordAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return null;

        const string query = """
            SELECT * FROM public."Users"
            WHERE "Email" = @Email AND "Password" = @Password
            """;

        return await _dbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, new
        {
            Email = email,
            Password = password
        });
    }

    /// <inheritdoc/>
    public async Task<ApplicationUser?> GetByIDAsync(Guid userID)
    {
        if (userID == Guid.Empty) return null;

        const string query = """
            SELECT * FROM public."Users"
            WHERE "UserID" = @UserID
            """;

        return await _dbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, new
        {
            UserID = userID
        });
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ApplicationUser>> GetAllByIDsAsync(List<Guid> userIds)
    {
        if (userIds == null || userIds.Count == 0)
            return [];

        const string query = """
            SELECT * FROM public."Users"
            WHERE "UserID" = ANY(@UserIds)
            """;

        return await _dbContext.DbConnection.QueryAsync<ApplicationUser>(query, new
        {
            UserIds = userIds.ToArray()
        });
    }
}
