using eCommerce.Core.DTO;

namespace eCommerce.Core.ServiceContracts;

/// <summary>
/// Represents a contract for user authentication services,
/// including login and registration operations.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Authenticates a user based on the provided login credentials.
    /// </summary>
    /// <param name="loginRequest">The login details, such as email/username and password.</param>
    /// <returns>
    /// A <see cref="Task"/> representing the asynchronous operation, containing an
    /// <see cref="AuthenticationResponse"/> if authentication succeeds; otherwise, <c>null</c>.
    /// </returns>
    Task<AuthenticationResponse?> LoginAsync(LoginRequest loginRequest);

    /// <summary>
    /// Registers a new user with the provided registration details.
    /// </summary>
    /// <param name="registerRequest">The registration details, such as name, email, and password.</param>
    /// <returns>
    /// A <see cref="Task"/> representing the asynchronous operation, containing an
    /// <see cref="AuthenticationResponse"/> if registration succeeds; otherwise, <c>null</c>.
    /// </returns>
    Task<AuthenticationResponse?> RegisterAsync(RegisterRequest registerRequest);

    /// <summary>
    /// Retrieves a user by their unique identifier and maps it to a <see cref="UserDTO"/>.
    /// </summary>
    /// <param name="userID">The unique ID of the user.</param>
    /// <returns>The matching <see cref="UserDTO"/> if found; otherwise <c>null</c>.</returns>
    Task<UserDTO?> GetUserByIdAsync(Guid userID);

    /// <summary>
    /// Retrieves a collection of users based on a provided list of unique identifiers.
    /// </summary>
    /// <param name="userIds">The list of unique user IDs to retrieve.</param>
    /// <returns>A list of <see cref="UserDTO"/> objects matching the provided IDs. Returns an empty list if no matches are found.</returns>
    Task<List<UserDTO>> GetAllUsersByIdsAsync(List<Guid> userIds);
}