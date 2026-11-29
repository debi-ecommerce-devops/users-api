using eCommerce.Core.Entities;

namespace eCommerce.Core.RepositoryContracts;

/// <summary>
/// Represents a contract for data access operations related to
/// application users, such as adding and retrieving user records.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Adds a new user to the data store.
    /// </summary>
    /// <param name="User">The user entity to be added.</param>
    /// <returns>
    /// A <see cref="Task"/> representing the asynchronous operation, containing the
    /// added <see cref="ApplicationUser"/> if successful; otherwise, <c>null</c>.
    /// </returns>
    Task<ApplicationUser?> AddUserAsync(ApplicationUser User);

    /// <summary>
    /// Retrieves a collection of application users based on a provided list of unique identifiers.
    /// </summary>
    /// <param name="userIds">A list containing the unique identifiers (GUIDs) of the users to retrieve.</param>
    /// <returns>
    /// An enumerable collection of <see cref="ApplicationUser"/> objects that match the provided IDs. 
    /// Returns an empty collection if the provided list is empty or no matching users are found.
    /// </returns>
    Task<IEnumerable<ApplicationUser>> GetAllByIDsAsync(List<Guid> userIds);

    /// <summary>
    /// Retrieves a user that matches the specified email and password.
    /// </summary>
    /// <param name="email">The email address of the user.</param>
    /// <param name="password">The password of the user.</param>
    /// <returns>
    /// A <see cref="Task"/> representing the asynchronous operation, containing the matching
    /// <see cref="ApplicationUser"/> if found; otherwise, <c>null</c>.
    /// </returns>
    Task<ApplicationUser?> GetByEmailAndPasswordAsync(string email, string password);

    /// <summary>
    /// Retrieves a user by their unique identifier.
    /// </summary>
    /// <param name="userID">The unique ID of the user.</param>
    /// <returns>The matching <see cref="ApplicationUser"/> if found; otherwise <c>null</c>.</returns>
    Task<ApplicationUser?> GetByIDAsync(Guid userID);
}