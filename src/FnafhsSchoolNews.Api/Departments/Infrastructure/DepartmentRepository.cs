using System.Text.Json;
using FnafhsSchoolNews.Api.Departments.Domain;
using FnafhsSchoolNews.Api.Shared.Application.Persistence;

namespace FnafhsSchoolNews.Api.Departments.Infrastructure;

public sealed class DepartmentCatalog : IDepartmentCatalog
{
    public IReadOnlyList<Department> Departments { get; } = JsonSerializer.Deserialize<Department[]>(File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, "Departments/Infrastructure/Data/departments.json")), new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
}
public sealed class DepartmentRepository(IModuleDocumentStore store) : IDepartmentRepository
{
    private static string Scope(string slug) => "departments." + slug;
    private static VersionedMembership? Map(ModuleDocument? document) => document is null ? null : new(JsonSerializer.Deserialize<DepartmentMembership>(document.Json)!, document.Version);
    public async Task<VersionedMembership?> FindAsync(string slug, Guid user, CancellationToken ct) => Map(await store.FindAsync(Scope(slug), user, ct));
    public async Task<IReadOnlyList<VersionedMembership>> ListAsync(string slug, int offset, CancellationToken ct) =>
        (await store.ListAsync(Scope(slug), offset, 100, ct)).Select(d => Map(d)!).ToArray();
    public Task SaveAsync(DepartmentMembership membership, long version, CancellationToken ct) =>
        store.SaveAsync(Scope(membership.DepartmentSlug), membership.UserId, JsonSerializer.Serialize(membership), version, [], ct);
}
