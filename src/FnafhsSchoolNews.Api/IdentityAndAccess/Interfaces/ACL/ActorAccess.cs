using System.Security.Claims;
using System.Text.Json;
using FnafhsSchoolNews.Api.IdentityAndAccess.Application.Contracts;

namespace FnafhsSchoolNews.Api.IdentityAndAccess.Interfaces.ACL;

public static class ActorAccess
{
    public const string Policy = "EditorialReview";
    public const string CommunityPolicy = "CommunityManagement";

    public static bool CanManageCommunity(ClaimsPrincipal user)
    {
        if (user.Identity?.IsAuthenticated != true) return false;
        try
        {
            using var metadata = JsonDocument.Parse(user.FindFirstValue("app_metadata") ?? "{}");
            if (metadata.RootElement.ValueKind != JsonValueKind.Object) return false;
            return metadata.RootElement.TryGetProperty("community_role", out var role) && role.ValueKind == JsonValueKind.String && role.GetString() is "admin" or "moderator" ||
                metadata.RootElement.TryGetProperty("editorial_role", out var editorial) && editorial.ValueKind == JsonValueKind.String && editorial.GetString() == "admin";
        }
        catch (JsonException) { return false; }
    }

    // app_metadata is set by trusted Supabase administration. Do not use
    // user_metadata, email addresses, or the generic JWT role "authenticated".
    public static bool CanReview(ClaimsPrincipal user)
    {
        if (user.Identity?.IsAuthenticated != true) return false;
        try
        {
            using var metadata = JsonDocument.Parse(user.FindFirstValue("app_metadata") ?? "{}");
            if (metadata.RootElement.ValueKind != JsonValueKind.Object) return false;
            return metadata.RootElement.TryGetProperty("editorial_role", out var role) &&
                role.ValueKind == JsonValueKind.String && role.GetString() is "admin" or "editor" or "moderator";
        }
        catch (JsonException) { return false; }
    }

    public static Actor? Actor(ClaimsPrincipal user)
    {
        if (user.Identity?.IsAuthenticated != true ||
            !Guid.TryParse(user.FindFirstValue("sub"), out var id) || id == Guid.Empty) return null;
        return new Actor(id, CanReview(user), user.FindFirstValue("email"), CanManageCommunity(user));
    }
}
