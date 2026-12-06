namespace FnafhsSchoolNews.Api.IdentityAndAccess.Infrastructure.Supabase;

public sealed class SupabaseOptions
{
    public string Url { get; set; } = "";
    public string PublishableKey { get; set; } = "";
    public string Audience { get; set; } = "authenticated";
    public bool IsConfigured => !string.IsNullOrWhiteSpace(Url) && !string.IsNullOrWhiteSpace(PublishableKey);
}
