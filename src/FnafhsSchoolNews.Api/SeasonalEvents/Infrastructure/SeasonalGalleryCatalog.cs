using System.Text.Json;
using FnafhsSchoolNews.Api.SeasonalEvents.Domain;

namespace FnafhsSchoolNews.Api.SeasonalEvents.Infrastructure;

public sealed class SeasonalGalleryCatalog : ISeasonalGalleryCatalog
{
    public SeasonalGallery Christmas { get; } = JsonSerializer.Deserialize<SeasonalGallery>(File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, "SeasonalEvents/Infrastructure/Data/christmas.json")), new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
}
