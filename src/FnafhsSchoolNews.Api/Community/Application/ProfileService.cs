using FnafhsSchoolNews.Api.Community.Domain.Models;
using FnafhsSchoolNews.Api.Community.Domain.Repositories;

namespace FnafhsSchoolNews.Api.Community.Application;

public sealed class ProfileService(IProfileRepository repository, IHouseCatalog catalog)
{
    public async Task<VersionedProfile> MineAsync(Guid user, CancellationToken ct) =>
        await repository.FindAsync(user, ct) ?? new VersionedProfile(new ProfileData(user, "Estudiante", "", null, null, null, [], null), 0);
    public async Task<VersionedProfile> UpdateAsync(Guid user, ProfileData input, long expectedVersion, CancellationToken ct)
    {
        var profile = ProfileRules.Update(user, input.DisplayName, input.Bio, input.AvatarUrl, input.SocialUrl,
            input.WebsiteUrl, input.HouseKeys, input.FavoriteCharacterKey, catalog.Houses);
        await repository.SaveAsync(profile, expectedVersion, ct);
        return new VersionedProfile(profile, expectedVersion + 1);
    }
}
