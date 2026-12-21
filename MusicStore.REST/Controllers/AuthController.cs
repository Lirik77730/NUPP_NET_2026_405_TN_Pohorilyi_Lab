using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Infrastructure.Models;
using MusicStore.REST.Models;
using MusicStore.REST.Services;

namespace MusicStore.REST.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly JwtTokenService _jwtTokenService;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        JwtTokenService jwtTokenService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _jwtTokenService = jwtTokenService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        ApplicationUser? existing = await _userManager.FindByEmailAsync(request.Email);
        if (existing is not null)
        {
            return BadRequest(new { message = $"Користувач із email '{request.Email}' уже зареєстрований." });
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            PreferredInstrumentType = request.PreferredInstrumentType,
            RegisteredAt = DateTime.UtcNow
        };

        IdentityResult createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            return BadRequest(new
            {
                message = "Помилка реєстрації користувача.",
                errors = createResult.Errors.Select(e => e.Description)
            });
        }

        await _userManager.AddToRoleAsync(user, AppRoles.Customer);
        IList<string> roles = await _userManager.GetRolesAsync(user);
        (string token, DateTime expiresAt) = _jwtTokenService.GenerateToken(user, roles);

        var response = new AuthResponse
        {
            AccessToken = token,
            ExpiresAtUtc = expiresAt,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Roles = roles
        };

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        ApplicationUser? user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            return Unauthorized(new { message = "Невірний email або пароль." });
        }

        IList<string> roles = await _userManager.GetRolesAsync(user);
        (string token, DateTime expiresAt) = _jwtTokenService.GenerateToken(user, roles);

        return Ok(new AuthResponse
        {
            AccessToken = token,
            ExpiresAtUtc = expiresAt,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Roles = roles
        });
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Me()
    {
        string? email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
        string? fullName = User.FindFirstValue("fullName");
        string[] roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray();

        return Ok(new
        {
            email,
            fullName,
            roles,
            authenticationType = User.Identity?.AuthenticationType
        });
    }

    [HttpPost("assign-role")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignRole([FromBody] AssignRoleRequest request)
    {
        if (!await _roleManager.RoleExistsAsync(request.Role))
        {
            return BadRequest(new { message = $"Роль '{request.Role}' не існує. Доступні: {string.Join(", ", AppRoles.All)}." });
        }

        ApplicationUser? user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return NotFound(new { message = $"Користувача '{request.Email}' не знайдено." });
        }

        if (!await _userManager.IsInRoleAsync(user, request.Role))
        {
            await _userManager.AddToRoleAsync(user, request.Role);
        }

        IList<string> roles = await _userManager.GetRolesAsync(user);
        return Ok(new { email = user.Email, roles });
    }
}
