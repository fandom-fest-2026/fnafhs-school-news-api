using FnafhsSchoolNews.Api.Departments.Domain;
using FnafhsSchoolNews.Api.IdentityAndAccess.Application.Contracts;
using FnafhsSchoolNews.Api.Shared.Application.Exceptions;

namespace FnafhsSchoolNews.Api.Departments.Application;

public sealed class DepartmentService(IDepartmentRepository repository, IDepartmentCatalog catalog, TimeProvider clock)
{
    public Department Department(string slug) => catalog.Departments.SingleOrDefault(d => d.Slug == slug) ?? throw new NotFoundException();
    public async Task<VersionedMembership> RequestAsync(string slug, Guid user, long version, CancellationToken ct)
    {
        if (Department(slug).JoinMode == "admin_only") throw new ForbiddenException();
        var current = await repository.FindAsync(slug, user, ct);
        if (current?.Membership.Status is "active" or "pending") throw new ConflictException("Ya eres integrante o tienes una solicitud pendiente.");
        var membership = new DepartmentMembership(user, slug, "pending", clock.GetUtcNow());
        await repository.SaveAsync(membership, version, ct); return new(membership, version + 1);
    }
    public async Task LeaveAsync(string slug, Guid user, long version, CancellationToken ct)
    {
        Department(slug);
        var current = await repository.FindAsync(slug, user, ct) ?? throw new NotFoundException();
        await repository.SaveAsync(current.Membership with { Status = "left" }, version, ct);
    }
    public async Task<VersionedMembership> ReviewAsync(string slug, Guid user, Actor actor, bool accept, long version, CancellationToken ct)
    {
        if (!actor.CanManageCommunity) throw new ForbiddenException();
        Department(slug);
        var current = await repository.FindAsync(slug, user, ct);
        if (current is null && Department(slug).JoinMode != "admin_only") throw new NotFoundException();
        if (current is not null && current.Membership.Status != "pending" && Department(slug).JoinMode != "admin_only") throw new ConflictException("La solicitud ya fue revisada.");
        var membership = new DepartmentMembership(user, slug, accept ? "active" : "rejected", current?.Membership.RequestedAt ?? clock.GetUtcNow());
        await repository.SaveAsync(membership, version, ct); return new(membership, version + 1);
    }
}
