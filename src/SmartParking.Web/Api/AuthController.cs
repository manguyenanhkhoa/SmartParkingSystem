using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartParking.Application.Services;
using SmartParking.Web.Extensions;

namespace SmartParking.Web.Api;

public record RegisterRequest(string FullName, string Email, string Password, string? Phone);
public record LoginRequest(string Email, string Password);
public record RefreshRequest(string RefreshToken);

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var result = await _auth.RegisterAsync(request.FullName, request.Email, request.Password, request.Phone);
        if (!result.Ok) return BadRequest(new { error = result.Message });
        return Ok(await _auth.IssueTokensAsync(result.Value!));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _auth.ValidateAsync(request.Email, request.Password);
        if (!result.Ok) return Unauthorized(new { error = result.Message });
        return Ok(await _auth.IssueTokensAsync(result.Value!));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshRequest request)
    {
        var result = await _auth.RefreshAsync(request.RefreshToken);
        if (!result.Ok) return Unauthorized(new { error = result.Message });
        return Ok(result.Value);
    }

    [HttpGet("me")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public IActionResult Me()
        => Ok(new
        {
            id = User.GetUserId(),
            name = User.Identity?.Name,
            roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value)
        });
}
