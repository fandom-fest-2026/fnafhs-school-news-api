namespace FnafhsSchoolNews.Api.SeasonalEvents.Domain;

public sealed record SeasonalAvailability(string Slug, bool IsLocked, string Message);

public sealed class SeasonalAccessPolicy(bool christmasEnabled)
{
    public bool CanShowChristmas => christmasEnabled;
    public SeasonalAvailability Christmas() => new("navidad-2026", !christmasEnabled,
        christmasEnabled ? "El especial está disponible." : "Estamos preparando el especial de Navidad. Vuelve más adelante.");
}
