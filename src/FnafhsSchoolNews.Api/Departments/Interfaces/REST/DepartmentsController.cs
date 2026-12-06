using System.ComponentModel.DataAnnotations;
using FnafhsSchoolNews.Api.Departments.Application;
using FnafhsSchoolNews.Api.Departments.Domain;
using FnafhsSchoolNews.Api.IdentityAndAccess.Interfaces.ACL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FnafhsSchoolNews.Api.Departments.Interfaces.REST;

public sealed record MembershipRequest([Range(0, long.MaxValue)] long Version);
public sealed record ReviewMembershipRequest(bool Accept, [Range(0, long.MaxValue)] long Version);

[ApiController, Route("api/v1/departments"), RequestSizeLimit(4 * 1024)]
public sealed class DepartmentsController(IDepartmentCatalog catalog, IDepartmentRepository repository, DepartmentService service) : ControllerBase
{
    private Guid UserId => ActorAccess.Actor(User)!.UserId;
    [HttpGet, AllowAnonymous] public IActionResult List() => Ok(catalog.Departments);
    [HttpGet("{slug}/membership"), Authorize]
    public async Task<IActionResult> Mine(string slug, CancellationToken ct)
    { service.Department(slug); var result = await repository.FindAsync(slug, UserId, ct); return result is null ? NoContent() : Ok(result); }
    [HttpPost("{slug}/membership"), Authorize] public async Task<IActionResult> RequestMembership(string slug, MembershipRequest input, CancellationToken ct) => Ok(await service.RequestAsync(slug, UserId, input.Version, ct));
    [HttpDelete("{slug}/membership"), Authorize] public async Task<IActionResult> Leave(string slug, [FromQuery, Range(1, long.MaxValue)] long version, CancellationToken ct) { await service.LeaveAsync(slug, UserId, version, ct); return NoContent(); }
    [HttpGet("{slug}/requests"), Authorize(Policy = ActorAccess.CommunityPolicy)]
    public async Task<IActionResult> Requests(string slug, CancellationToken ct, [Range(0, int.MaxValue)] int offset = 0)
    { service.Department(slug); return Ok(await repository.ListAsync(slug, offset, ct)); }
    [HttpPost("{slug}/memberships/{user:guid}/review"), Authorize(Policy = ActorAccess.CommunityPolicy)]
    public async Task<IActionResult> Review(string slug, Guid user, ReviewMembershipRequest input, CancellationToken ct) => Ok(await service.ReviewAsync(slug, user, ActorAccess.Actor(User)!, input.Accept, input.Version, ct));
}
