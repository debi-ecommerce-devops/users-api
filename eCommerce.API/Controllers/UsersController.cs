using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers;

/// <summary>
/// Provides API endpoints for querying user profiles by ID or batch IDs.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class UsersController(IUserService _userService) : ControllerBase
{
    /// <summary>
    /// Retrieves a single user profile by its unique identifier.
    /// </summary>
    [HttpGet("{userID:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid userID)
    {
        if (userID == Guid.Empty) return BadRequest("Invalid User ID");

        var user = await _userService.GetUserByIdAsync(userID);

        if (user == null) return NotFound();

        return Ok(user);
    }

    /// <summary>
    /// Retrieves multiple user profiles matching the provided list of User IDs.
    /// </summary>
    [HttpPost("search/user-ids")]
    public async Task<IActionResult> GetAllByIds([FromBody] List<Guid> userIds)
    {
        if (userIds == null || userIds.Count == 0)
            return Ok(new List<UserDTO>());

        var users = await _userService.GetAllUsersByIdsAsync(userIds);

        return Ok(users);
    }
}
