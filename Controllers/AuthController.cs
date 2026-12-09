using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stitchcraft.Api.DTOs;
using Stitchcraft.Api.Entities;
using Stitchcraft.Api.Services;

namespace Stitchcraft.Api.Controllers;

// Handles sign up and log in. Both return a JWT when they succeed.
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(UserManager<User> userManager, ITokenService tokenService, ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _logger = logger;
    }

    // POST /api/auth/register
    // Creates a new account and logs the user in directly
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        var user = new User
        {
            UserName = dto.UserName,
            Email = dto.Email
        };

        // Identity checks the password rules and saves a hash of the password
        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            // if the email is already used or the password is too weak
            var errors = result.Errors.Select(e => e.Description);
            return BadRequest(new { errors });
        }

        _logger.LogInformation("New user registered: {UserName}", user.UserName);
        return Ok(CreateResponse(user));
    }

    // POST /api/auth/login
    // Checks the email and password and returns a JWT
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);

        if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            _logger.LogWarning("Failed login attempt for {Email}", dto.Email);
            return Unauthorized(new { error = "Wrong email or password" });
        }

        _logger.LogInformation("User logged in: {UserName}", user.UserName);
        return Ok(CreateResponse(user));
    }

    // Creates the token and puts it together with the user info
    private AuthResponseDto CreateResponse(User user)
    {
        var (token, expiresAt) = _tokenService.CreateToken(user);

        return new AuthResponseDto
        {
            UserId = user.Id,
            UserName = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            Token = token,
            ExpiresAt = expiresAt
        };
    }
}
