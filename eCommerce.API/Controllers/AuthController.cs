using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers;

/// <summary>
/// Provides API endpoints for user authentication,
/// including registration and login.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class AuthController(IUserService userService) : ControllerBase
{
    private readonly IUserService _userService = userService;

    /// <summary>
    /// Registers a new user account.
    /// </summary>
    /// <param name="registerRequest">The registration details, such as name, email, gender, and password.</param>
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest registerRequest)
    {
        if (registerRequest == null)
            return BadRequest("Invalid registration data");

        AuthenticationResponse? response = await _userService.RegisterAsync(registerRequest);

        if (response == null || !response.Success)
            return BadRequest(response);

        return Ok(response);
    }

    /// <summary>
    /// Authenticates a user with the provided credentials.
    /// </summary>
    /// <param name="loginRequest">The login details, such as email and password.</param>
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest loginRequest)
    {
        if (loginRequest == null)
            return BadRequest("Invalid login data");

        AuthenticationResponse? response = await _userService.LoginAsync(loginRequest);

        if (response == null || !response.Success)
            return Unauthorized(response);

        return Ok(response);
    }
}