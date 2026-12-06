using System.Text.Json;
using FnafhsSchoolNews.Api.Community.Domain.Models;
using FnafhsSchoolNews.Api.Community.Domain.Repositories;
using FnafhsSchoolNews.Api.Shared.Application.Persistence;

namespace FnafhsSchoolNews.Api.Community.Infrastructure;

public sealed class HouseCatalog : IHouseCatalog
{
    public IReadOnlyList<House> Houses { get; } = JsonSerializer.Deserialize<House[]>(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Community/Infrastructure/Data/houses.json")), new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
}
public sealed class ProfileRepository(IModuleDocumentStore store) : IProfileRepository
{
    public async Task<VersionedProfile?> FindAsync(Guid id, CancellationToken ct)
    {
        var document = await store.FindAsync("community.profiles", id, ct);
        return document is null ? null : new VersionedProfile(JsonSerializer.Deserialize<ProfileData>(document.Json)!, document.Version);
    }
    public Task SaveAsync(ProfileData profile, long expectedVersion, CancellationToken ct) =>
        store.SaveAsync("community.profiles", profile.Id, JsonSerializer.Serialize(profile), expectedVersion, [], ct);
}
