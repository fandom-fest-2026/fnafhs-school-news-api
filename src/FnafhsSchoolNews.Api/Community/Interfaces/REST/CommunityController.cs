using System.ComponentModel.DataAnnotations;
using FnafhsSchoolNews.Api.Community.Application;
using FnafhsSchoolNews.Api.Community.Domain.Models;
using FnafhsSchoolNews.Api.Community.Domain.Repositories;
using FnafhsSchoolNews.Api.IdentityAndAccess.Interfaces.ACL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FnafhsSchoolNews.Api.Community.Interfaces.REST;

public sealed record UpdateProfileRequest([Required] string DisplayName, string? Bio, string? AvatarUrl,
    string? SocialUrl, string? WebsiteUrl, string[]? HouseKeys, string? FavoriteCharacterKey, [Range(0, long.MaxValue)] long Version);

[ApiController, Route("api/v1/community"), RequestSizeLimit(16 * 1024)]
public sealed class CommunityController(IHouseCatalog catalog, ProfileService service) : ControllerBase
{
    [HttpGet("houses"), AllowAnonymous]
    public IActionResult Houses() => Ok(catalog.Houses);
    [HttpGet("me"), Authorize]
    public async Task<IActionResult> Me(CancellationToken ct) => Ok(await service.MineAsync(ActorAccess.Actor(User)!.UserId, ct));
    [HttpPut("me"), Authorize]
    public async Task<IActionResult> Update(UpdateProfileRequest input, CancellationToken ct)
    {
        var user = ActorAccess.Actor(User)!.UserId;
        return Ok(await service.UpdateAsync(user, new ProfileData(user, input.DisplayName, input.Bio ?? "", input.AvatarUrl,
            input.SocialUrl, input.WebsiteUrl, input.HouseKeys ?? [], input.FavoriteCharacterKey), input.Version, ct));
    }
}
