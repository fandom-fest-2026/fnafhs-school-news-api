using System.Text.Json;
using FnafhsSchoolNews.Api.Kiosk.Domain.Models;
using FnafhsSchoolNews.Api.Kiosk.Domain.Repositories;

namespace FnafhsSchoolNews.Api.Kiosk.Infrastructure;

public sealed class JsonKioskCatalog : IKioskCatalog
{
    // Temporary shop spaces, not real merchants. Product catalogs remain empty in this first stage.
    public IReadOnlyList<Shop> Shops { get; } = JsonSerializer.Deserialize<Shop[]>(File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, "Kiosk/Infrastructure/Data/shops.json")), new JsonSerializerOptions(JsonSerializerDefaults.Web))!;

    public ShopCatalog? Find(string slug)
    {
        var shop = Shops.SingleOrDefault(item => item.Slug == slug);
        return shop is null ? null : new ShopCatalog(shop, Array.Empty<CatalogItem>());
    }
}
