namespace FnafhsSchoolNews.Api.Shared.Infrastructure.Configuration;

public static class ConfigurationSafety
{
    public static void RejectPlaceholders(IConfiguration configuration)
    {
        // A search marker is not a usable credential or an environment default.
        if (configuration.AsEnumerable().Any(entry =>
                entry.Value?.Contains("UPC 123", StringComparison.OrdinalIgnoreCase) == true))
            throw new InvalidOperationException("Reemplaza los marcadores UPC 123 de la configuración antes de iniciar la API.");
    }
}
