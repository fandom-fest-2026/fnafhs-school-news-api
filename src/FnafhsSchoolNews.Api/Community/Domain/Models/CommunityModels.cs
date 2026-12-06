using FnafhsSchoolNews.Api.Shared.Domain.Exceptions;
using FnafhsSchoolNews.Api.Shared.Domain.Validation;

namespace FnafhsSchoolNews.Api.Community.Domain.Models;

public sealed record Character(string Key, string Name, string Alias, string Description, string Image);
public sealed record House(string Key, string Slug, string Name, string Tagline, string Description, string Color, string Image, Character[] Characters);
public sealed record ProfileData(Guid Id, string DisplayName, string Bio, string? AvatarUrl, string? SocialUrl,
    string? WebsiteUrl, string[] HouseKeys, string? FavoriteCharacterKey);

public static class ProfileRules
{
    public static ProfileData Update(Guid user, string displayName, string? bio, string? avatar, string? social,
        string? website, string[]? houseKeys, string? character, IReadOnlyList<House> houses)
    {
        displayName = (displayName ?? "").Trim(); bio = (bio ?? "").Trim();
        if (user == Guid.Empty || displayName.Length is < 2 or > 60 || bio.Length > 500) throw new DomainException("Escribe un nombre de 2 a 60 caracteres y una biografía de hasta 500.");
        var keys = houseKeys ?? [];
        if (keys.Length > 2 || keys.Distinct().Count() != keys.Length || keys.Any(key => houses.All(h => h.Key != key)))
            throw new DomainException("Elige hasta dos casas diferentes del catálogo.");
        if (character is not null && (keys.Length == 0 || houses.Single(h => h.Key == keys[0]).Characters.All(c => c.Key != character)))
            throw new DomainException("El personaje favorito debe pertenecer a tu primera casa.");
        return new ProfileData(user, displayName, bio, WebAddress.Optional(avatar), WebAddress.Optional(social),
            WebAddress.Optional(website), keys.ToArray(), character);
    }
}
