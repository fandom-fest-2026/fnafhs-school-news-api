using FnafhsSchoolNews.Api.Bands.Domain.Models;

namespace FnafhsSchoolNews.Api.Bands.Domain.Repositories;

public sealed record VersionedBand(SchoolBand Band, long Version);
public interface IBandRepository
{
    Task<IReadOnlyList<VersionedBand>> ListAsync(int offset, int limit, CancellationToken ct);
    Task<VersionedBand?> FindAsync(Guid id, CancellationToken ct);
    Task<VersionedBand?> MembershipAsync(Guid user, CancellationToken ct);
    Task SaveAsync(SchoolBand band, long expectedVersion, CancellationToken ct);
    Task DeleteAsync(Guid id, long expectedVersion, CancellationToken ct);
}
public interface IMusicCatalog
{
    IReadOnlyList<RoleFamily> Families { get; }
    IReadOnlyList<string> Genres { get; }
}
