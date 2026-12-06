using System.Text.Json;
using FnafhsSchoolNews.Api.Bands.Domain.Models;
using FnafhsSchoolNews.Api.Bands.Domain.Repositories;
using FnafhsSchoolNews.Api.Shared.Application.Persistence;

namespace FnafhsSchoolNews.Api.Bands.Infrastructure;

public sealed class MusicCatalog : IMusicCatalog
{
    public IReadOnlyList<RoleFamily> Families { get; } = JsonSerializer.Deserialize<RoleFamily[]>(File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, "Bands/Infrastructure/Data/roles.json")), new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    public IReadOnlyList<string> Genres { get; } = ["Pop", "Rock", "Rap / Hip-hop", "Indie", "Metal", "Electrónica", "Balada", "Latino", "Alternativo", "Otro"];
}
public sealed class BandRepository(IModuleDocumentStore store) : IBandRepository
{
    private const string Scope = "bands";
    private static VersionedBand? Map(ModuleDocument? document) => document is null ? null : new(JsonSerializer.Deserialize<SchoolBand>(document.Json)!, document.Version);
    public async Task<IReadOnlyList<VersionedBand>> ListAsync(int offset, int limit, CancellationToken ct) =>
        (await store.ListAsync(Scope, offset, limit, ct)).Select(d => Map(d)!).ToArray();
    public async Task<VersionedBand?> FindAsync(Guid id, CancellationToken ct) => Map(await store.FindAsync(Scope, id, ct));
    public async Task<VersionedBand?> MembershipAsync(Guid user, CancellationToken ct) => Map(await store.FindClaimAsync(Scope, user, ct));
    public Task SaveAsync(SchoolBand band, long expectedVersion, CancellationToken ct) => store.SaveAsync(Scope, band.Id,
        JsonSerializer.Serialize(band), expectedVersion, band.Members.Select(m => m.UserId).ToArray(), ct);
    public Task DeleteAsync(Guid id, long expectedVersion, CancellationToken ct) => store.DeleteAsync(Scope, id, expectedVersion, ct);
}
