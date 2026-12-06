using FnafhsSchoolNews.Api.Community.Domain.Models;

namespace FnafhsSchoolNews.Api.Community.Domain.Repositories;

public sealed record VersionedProfile(ProfileData Profile, long Version);
public interface IProfileRepository
{
    Task<VersionedProfile?> FindAsync(Guid id, CancellationToken ct);
    Task SaveAsync(ProfileData profile, long expectedVersion, CancellationToken ct);
}
public interface IHouseCatalog { IReadOnlyList<House> Houses { get; } }
