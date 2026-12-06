using FnafhsSchoolNews.Api.Bands.Domain.Models;
using FnafhsSchoolNews.Api.Bands.Domain.Repositories;
using FnafhsSchoolNews.Api.Shared.Application.Exceptions;

namespace FnafhsSchoolNews.Api.Bands.Application;

public sealed class BandService(IBandRepository repository, IMusicCatalog catalog, TimeProvider clock)
{
    public async Task<VersionedBand> FindAsync(Guid id, CancellationToken ct) => await repository.FindAsync(id, ct) ?? throw new NotFoundException();
    public async Task<VersionedBand> CreateAsync(Guid user, BandDraft draft, string role, CancellationToken ct)
    {
        if (await repository.MembershipAsync(user, ct) is not null) throw new ConflictException("Solo puedes pertenecer a una banda a la vez.");
        var band = SchoolBand.Create(user, draft, role, catalog.Families, catalog.Genres, clock.GetUtcNow());
        await repository.SaveAsync(band, 0, ct); return new(band, 1);
    }
    public async Task<VersionedBand> EditAsync(Guid id, Guid user, BandDraft draft, long version, CancellationToken ct)
    {
        var current = await FindAsync(id, ct); Leader(current.Band, user);
        var band = current.Band.Edit(user, draft, catalog.Families, catalog.Genres);
        await repository.SaveAsync(band, version, ct); return new(band, version + 1);
    }
    public async Task<VersionedBand> RequestAsync(Guid id, Guid user, string role, long version, CancellationToken ct)
    {
        if (await repository.MembershipAsync(user, ct) is not null) throw new ConflictException("Ya perteneces a una banda.");
        var current = await FindAsync(id, ct);
        var band = current.Band.Request(user, role, catalog.Families, clock.GetUtcNow());
        await repository.SaveAsync(band, version, ct); return new(band, version + 1);
    }
    public async Task<VersionedBand> ReviewAsync(Guid id, Guid user, Guid request, bool accept, long version, CancellationToken ct)
    {
        var current = await FindAsync(id, ct); Leader(current.Band, user);
        var band = current.Band.Review(user, request, accept, clock.GetUtcNow());
        await repository.SaveAsync(band, version, ct); return new(band, version + 1);
    }
    public async Task LeaveAsync(Guid id, Guid user, long version, CancellationToken ct)
    {
        var current = await FindAsync(id, ct);
        if (!current.Band.Members.Any(m => m.UserId == user) && !current.Band.Requests.Any(r => r.UserId == user)) throw new ForbiddenException();
        await repository.SaveAsync(current.Band.Leave(user), version, ct);
    }
    public async Task DeleteAsync(Guid id, Guid user, long version, CancellationToken ct)
    { var current = await FindAsync(id, ct); Leader(current.Band, user); await repository.DeleteAsync(id, version, ct); }
    private static void Leader(SchoolBand band, Guid user) { if (band.LeaderId != user) throw new ForbiddenException(); }
}
