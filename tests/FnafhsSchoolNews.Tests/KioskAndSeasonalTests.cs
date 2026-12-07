using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace FnafhsSchoolNews.Tests;

public sealed class KioskAndSeasonalTests
{
    [Fact]
    public async Task Kiosk_lists_provisional_shops_with_empty_catalogs_and_unknown_shops_return_404()
    {
        using var app = new ApiFactory(); using var visitor = app.CreateClient();
        var shops = await visitor.GetFromJsonAsync<JsonElement>("/api/v1/kiosk/shops");
        Assert.Equal(3, shops.GetArrayLength());
        foreach (var shop in shops.EnumerateArray())
        {
            Assert.True(shop.GetProperty("isPlaceholder").GetBoolean());
            var response = await visitor.GetAsync("/api/v1/kiosk/shops/" + shop.GetProperty("slug").GetString());
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var catalog = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal(shop.GetProperty("name").GetString(), catalog.GetProperty("shop").GetProperty("name").GetString());
            Assert.Empty(catalog.GetProperty("items").EnumerateArray());
        }
        Assert.Equal(HttpStatusCode.NotFound, (await visitor.GetAsync("/api/v1/kiosk/shops/tienda-desconocida")).StatusCode);
    }

    [Fact]
    public async Task Locked_christmas_does_not_expose_photos_videos_or_media_urls()
    {
        using var app = new ApiFactory(); using var visitor = app.CreateClient();
        var status = await visitor.GetFromJsonAsync<JsonElement>("/api/v1/specials/christmas/status");
        Assert.True(status.GetProperty("isLocked").GetBoolean());
        var response = await visitor.GetAsync("/api/v1/specials/christmas");
        Assert.Equal(HttpStatusCode.Locked, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("cloudinary", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("photos", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("videos", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Only_explicit_server_configuration_can_enable_the_existing_gallery()
    {
        using var app = new ApiFactory(christmasEnabled: true); using var visitor = app.CreateClient();
        var status = await visitor.GetFromJsonAsync<JsonElement>("/api/v1/specials/christmas/status");
        Assert.False(status.GetProperty("isLocked").GetBoolean());
        var gallery = await visitor.GetFromJsonAsync<JsonElement>("/api/v1/specials/christmas");
        Assert.Equal(38, gallery.GetProperty("photos").GetArrayLength());
        Assert.Equal(21, gallery.GetProperty("videos").GetArrayLength());
    }
}
