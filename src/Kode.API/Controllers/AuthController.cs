using Kode.Application.Features.Auth.Commands.Login;
using Kode.Application.Features.Auth.Commands.Register;
using Kode.Application.Features.Auth.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kode.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    private const string AuthCookieName = "kode_auth";

    public AuthController(IMediator mediator, IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
    }

    /// <summary>
    /// Registrar un nuevo usuario
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(new { errors = result.Errors });

        // Set HTTP-only cookie with token
        SetAuthCookie(result.Value!.Token);

        // Return user info without token in body
        return Ok(new { user = result.Value.User });
    }

    /// <summary>
    /// Iniciar sesión
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return Unauthorized(new { errors = result.Errors });

        // Set HTTP-only cookie with token
        SetAuthCookie(result.Value!.Token);

        // Return user info without token in body
        return Ok(new { user = result.Value.User });
    }

    /// <summary>
    /// Cerrar sesión - elimina la cookie
    /// </summary>
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        // Delete the auth cookie
        Response.Cookies.Delete(AuthCookieName, GetCookieOptions());
        return Ok(new { message = "Sesión cerrada correctamente" });
    }

    /// <summary>
    /// Obtener usuario actual (validar sesión)
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public IActionResult GetCurrentUser()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        var firstName = User.FindFirst(System.Security.Claims.ClaimTypes.GivenName)?.Value;
        var lastName = User.FindFirst(System.Security.Claims.ClaimTypes.Surname)?.Value;
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new { errors = new[] { "Usuario no autenticado" } });

        return Ok(new UserDto(
            Guid.Parse(userId),
            email ?? "",
            firstName ?? "",
            lastName ?? "",
            role ?? "Customer"
        ));
    }

    /// <summary>
    /// Refrescar el token (extiende la sesión)
    /// </summary>
    [HttpPost("refresh")]
    [Authorize]
    public IActionResult RefreshToken()
    {
        // The token is still valid, we just need to extend the cookie expiration
        var token = Request.Cookies[AuthCookieName];

        if (string.IsNullOrEmpty(token))
            return Unauthorized(new { errors = new[] { "No hay sesión activa" } });

        // Re-set the cookie to extend expiration
        SetAuthCookie(token);

        return Ok(new { message = "Sesión extendida" });
    }

    private void SetAuthCookie(string token)
    {
        var cookieOptions = GetCookieOptions();
        cookieOptions.Expires = DateTimeOffset.UtcNow.AddDays(7);

        Response.Cookies.Append(AuthCookieName, token, cookieOptions);
    }

    private CookieOptions GetCookieOptions()
    {
        var isProduction = !_configuration.GetValue<bool>("Development", false);

        return new CookieOptions
        {
            HttpOnly = true,
            Secure = isProduction, // HTTPS only in production
            SameSite = isProduction ? SameSiteMode.Strict : SameSiteMode.Lax,
            Path = "/",
            IsEssential = true
        };
    }
}
