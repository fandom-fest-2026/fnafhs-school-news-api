using FnafhsSchoolNews.Api.IdentityAndAccess.Interfaces.REST.Resources;
using FnafhsSchoolNews.Api.IdentityAndAccess.Interfaces.ACL;
using FnafhsSchoolNews.Api.IdentityAndAccess.Application.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FnafhsSchoolNews.Api.IdentityAndAccess.Interfaces.REST;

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
        return Ok(ActorAccess.Actor(User));
    }
}
