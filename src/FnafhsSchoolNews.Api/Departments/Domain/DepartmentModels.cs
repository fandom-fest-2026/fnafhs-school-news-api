namespace FnafhsSchoolNews.Api.Departments.Domain;

public sealed record Department(string Slug, string LegacyView, string Name, string Icon, string Description, string[] Areas, string JoinMode);
public sealed record DepartmentMembership(Guid UserId, string DepartmentSlug, string Status, DateTimeOffset RequestedAt);
public sealed record VersionedMembership(DepartmentMembership Membership, long Version);
public interface IDepartmentCatalog { IReadOnlyList<Department> Departments { get; } }
public interface IDepartmentRepository
{
    Task<VersionedMembership?> FindAsync(string slug, Guid user, CancellationToken ct);
    Task<IReadOnlyList<VersionedMembership>> ListAsync(string slug, int offset, CancellationToken ct);
    Task SaveAsync(DepartmentMembership membership, long version, CancellationToken ct);
}
