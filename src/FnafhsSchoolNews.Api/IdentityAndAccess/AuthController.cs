using System.ComponentModel.DataAnnotations;
using FnafhsSchoolNews.Application.IdentityAndAccess;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FnafhsSchoolNews.Api.IdentityAndAccess;

public sealed record SignInRequest([Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(1024)] string Password);
public sealed record RefreshRequest([Required, StringLength(8192)] string RefreshToken);

[ApiController]
[Route("api/v1/auth")]
[RequestSizeLimit(64 * 1024)]
public sealed class AuthController(IIdentityProvider identity) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> SignIn(SignInRequest request, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await identity.SignInAsync(request.Email.Trim(), request.Password, ct));
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Refresh(RefreshRequest request, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await identity.RefreshAsync(request.RefreshToken, ct));
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> SignOutCurrent(CancellationToken ct)
    {
        await identity.SignOutAsync((await HttpContext.GetTokenAsync("access_token"))!, ct);
        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(EditorialAccess.Actor(User));
    }
}
