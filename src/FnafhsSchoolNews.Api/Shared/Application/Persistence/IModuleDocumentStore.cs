namespace FnafhsSchoolNews.Api.Shared.Application.Persistence;

// Technical storage contract. No business entities or context-specific rules belong here.
public sealed record ModuleDocument(Guid Id, string Json, long Version);

public interface IModuleDocumentStore
{
    Task<ModuleDocument?> FindAsync(string scope, Guid id, CancellationToken ct);
    Task<IReadOnlyList<ModuleDocument>> ListAsync(string scope, int offset, int limit, CancellationToken ct);
    Task<ModuleDocument?> FindClaimAsync(string scope, Guid member, CancellationToken ct);
    Task SaveAsync(string scope, Guid id, string json, long expectedVersion, IReadOnlyList<Guid> exclusiveMembers, CancellationToken ct);
    Task DeleteAsync(string scope, Guid id, long expectedVersion, CancellationToken ct);
}
