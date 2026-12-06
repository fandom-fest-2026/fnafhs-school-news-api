using System.ComponentModel.DataAnnotations;
using FnafhsSchoolNews.Api.Bands.Application;
using FnafhsSchoolNews.Api.Bands.Domain.Models;
using FnafhsSchoolNews.Api.Bands.Domain.Repositories;
using FnafhsSchoolNews.Api.IdentityAndAccess.Interfaces.ACL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FnafhsSchoolNews.Api.Bands.Interfaces.REST;

public sealed record CreateBandRequest([Required] BandDraft Details, [Required] string Role);
public sealed record EditBandRequest([Required] BandDraft Details, [Range(1, long.MaxValue)] long Version);
public sealed record JoinBandRequest([Required] string Role, [Range(1, long.MaxValue)] long Version);
public sealed record ReviewJoinRequest(bool Accept, [Range(1, long.MaxValue)] long Version);

[ApiController, Route("api/v1/bands"), RequestSizeLimit(24 * 1024)]
public sealed class BandsController(IBandRepository repository, IMusicCatalog catalog, BandService service) : ControllerBase
{
    private Guid UserId => ActorAccess.Actor(User)!.UserId;
    // Pending applications are visible only to the leader or the applicant.
    private object Resource(VersionedBand result)
    {
        var viewer = ActorAccess.Actor(User)?.UserId; var b = result.Band;
        return new
        {
            b.Id,
            b.LeaderId,
            b.Name,
            b.Description,
            b.Genre,
            b.SocialUrl,
            b.AvatarUrl,
            b.MaxMembers,
            b.IsOpen,
            b.Seeking,
            b.Members,
            b.CreatedAt,
            result.Version,
            Requests = b.Requests.Where(r => viewer == b.LeaderId || viewer == r.UserId).ToArray()
        };
    }
    [HttpGet("catalog"), AllowAnonymous] public IActionResult Catalog() => Ok(new { catalog.Families, catalog.Genres });
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> List(CancellationToken ct, [Range(0, int.MaxValue)] int offset = 0, [Range(1, 100)] int limit = 20) =>
        Ok(new { items = (await repository.ListAsync(offset, limit, ct)).Select(Resource), offset, limit });
    [HttpGet("mine"), Authorize]
    public async Task<IActionResult> Mine(CancellationToken ct)
    { var band = await repository.MembershipAsync(UserId, ct); return band is null ? NoContent() : Ok(Resource(band)); }
    [HttpGet("{id:guid}"), AllowAnonymous] public async Task<IActionResult> Find(Guid id, CancellationToken ct) => Ok(Resource(await service.FindAsync(id, ct)));
    [HttpPost, Authorize]
    public async Task<IActionResult> Create(CreateBandRequest input, CancellationToken ct)
    { var result = await service.CreateAsync(UserId, input.Details, input.Role, ct); return CreatedAtAction(nameof(Find), new { id = result.Band.Id }, Resource(result)); }
    [HttpPut("{id:guid}"), Authorize] public async Task<IActionResult> Edit(Guid id, EditBandRequest input, CancellationToken ct) => Ok(Resource(await service.EditAsync(id, UserId, input.Details, input.Version, ct)));
    [HttpPost("{id:guid}/requests"), Authorize] public async Task<IActionResult> Join(Guid id, JoinBandRequest input, CancellationToken ct) => Ok(Resource(await service.RequestAsync(id, UserId, input.Role, input.Version, ct)));
    [HttpPost("{id:guid}/requests/{request:guid}/review"), Authorize] public async Task<IActionResult> Review(Guid id, Guid request, ReviewJoinRequest input, CancellationToken ct) => Ok(Resource(await service.ReviewAsync(id, UserId, request, input.Accept, input.Version, ct)));
    [HttpDelete("{id:guid}/membership"), Authorize] public async Task<IActionResult> Leave(Guid id, [FromQuery, Range(1, long.MaxValue)] long version, CancellationToken ct) { await service.LeaveAsync(id, UserId, version, ct); return NoContent(); }
    [HttpDelete("{id:guid}"), Authorize] public async Task<IActionResult> Delete(Guid id, [FromQuery, Range(1, long.MaxValue)] long version, CancellationToken ct) { await service.DeleteAsync(id, UserId, version, ct); return NoContent(); }
}
