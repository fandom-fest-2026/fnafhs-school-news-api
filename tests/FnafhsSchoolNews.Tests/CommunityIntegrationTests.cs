using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FnafhsSchoolNews.Api.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FnafhsSchoolNews.Tests;

public sealed class CommunityIntegrationTests
{
    private static async Task<JsonElement> Json(HttpResponseMessage response)
    { response.EnsureSuccessStatusCode(); return (await response.Content.ReadFromJsonAsync<JsonElement>()).Clone(); }
    private static object Profile(long version = 0, string[]? houses = null, string? character = "puppet") =>
        new { displayName = "Estudiante de prueba", bio = "Hola", houseKeys = houses ?? ["puppet"], favoriteCharacterKey = character, version };
    private static object Band(string name = "Banda de prueba", int capacity = 2) => new
    { details = new { name, description = "Música de la comunidad", genre = "Rock", maxMembers = capacity, isOpen = true, seeking = new[] { "bajista" } }, role = "vocalista" };

    [Fact]
    public async Task Catalogs_are_public_and_visiting_houses_never_changes_affiliation()
    {
        using var app = new ApiFactory(); using var visitor = app.CreateClient(); using var user = app.Authenticated();
        var houses = await Json(await visitor.GetAsync("/api/v1/community/houses"));
        Assert.Equal(7, houses.GetArrayLength()); Assert.Equal(6, houses[0].GetProperty("characters").GetArrayLength());
        Assert.Equal(7, (await Json(await visitor.GetAsync("/api/v1/departments"))).GetArrayLength());
        var roles = await Json(await visitor.GetAsync("/api/v1/bands/catalog"));
        Assert.Equal(7, roles.GetProperty("families").GetArrayLength());
        var availability = await Json(await visitor.GetAsync("/api/v1/specials/christmas/status"));
        Assert.True(availability.GetProperty("isLocked").GetBoolean());
        Assert.Equal(HttpStatusCode.Locked, (await visitor.GetAsync("/api/v1/specials/christmas")).StatusCode);
        await user.PutAsJsonAsync("/api/v1/community/me", Profile());
        await user.GetAsync("/api/v1/community/houses"); await user.GetAsync("/api/v1/departments");
        var own = await Json(await user.GetAsync("/api/v1/community/me"));
        Assert.Equal("puppet", own.GetProperty("profile").GetProperty("houseKeys")[0].GetString());
        Assert.Equal(1, own.GetProperty("version").GetInt64());
    }
    [Fact]
    public async Task Profiles_protect_ownership_character_rules_versions_and_unknown_fields()
    {
        using var app = new ApiFactory(); using var user = app.Authenticated(); using var stranger = app.Authenticated(); using var visitor = app.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await visitor.PutAsJsonAsync("/api/v1/community/me", Profile())).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await user.PutAsJsonAsync("/api/v1/community/me", Profile(character: "bonnie"))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await user.PutAsJsonAsync("/api/v1/community/me", Profile(houses: ["puppet", "meg", "deuz"]))).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await user.PutAsJsonAsync("/api/v1/community/me", Profile())).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await user.PutAsJsonAsync("/api/v1/community/me", Profile())).StatusCode);
        Assert.Equal(0, (await Json(await stranger.GetAsync("/api/v1/community/me"))).GetProperty("version").GetInt64());
        Assert.Equal(HttpStatusCode.BadRequest, (await user.PutAsJsonAsync("/api/v1/community/me", new { displayName = "Hola", role = "admin" })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await user.PutAsJsonAsync("/api/v1/community/me", new { displayName = "Hola", avatarUrl = "javascript:alert(1)" })).StatusCode);
    }
    [Fact]
    public async Task Band_requests_are_private_and_acceptance_enforces_one_band_and_capacity()
    {
        using var app = new ApiFactory(); using var leader = app.Authenticated(); using var secondLeader = app.Authenticated();
        using var applicant = app.Authenticated(); using var stranger = app.Authenticated(); using var visitor = app.CreateClient();
        var first = await Json(await leader.PostAsJsonAsync("/api/v1/bands", Band())); var id = first.GetProperty("id").GetString();
        var second = await Json(await secondLeader.PostAsJsonAsync("/api/v1/bands", Band("Otra banda"))); var other = second.GetProperty("id").GetString();
        Assert.Equal(HttpStatusCode.Conflict, (await leader.PostAsJsonAsync("/api/v1/bands", Band("Duplicada"))).StatusCode);
        var pending = await Json(await applicant.PostAsJsonAsync($"/api/v1/bands/{id}/requests", new { role = "bajista", version = 1 }));
        var request = pending.GetProperty("requests")[0].GetProperty("id").GetString();
        var otherPending = await Json(await applicant.PostAsJsonAsync($"/api/v1/bands/{other}/requests", new { role = "bajista", version = 1 }));
        var otherRequest = otherPending.GetProperty("requests")[0].GetProperty("id").GetString();
        Assert.Equal(0, (await Json(await visitor.GetAsync($"/api/v1/bands/{id}"))).GetProperty("requests").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, (await stranger.PostAsJsonAsync($"/api/v1/bands/{id}/requests/{request}/review", new { accept = true, version = 2 })).StatusCode);
        var accepted = await Json(await leader.PostAsJsonAsync($"/api/v1/bands/{id}/requests/{request}/review", new { accept = true, version = 2 }));
        Assert.Equal(2, accepted.GetProperty("members").GetArrayLength());
        Assert.Equal(HttpStatusCode.Conflict, (await secondLeader.PostAsJsonAsync($"/api/v1/bands/{other}/requests/{otherRequest}/review", new { accept = true, version = 2 })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await stranger.PostAsJsonAsync($"/api/v1/bands/{id}/requests", new { role = "bajista", version = 3 })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await stranger.DeleteAsync($"/api/v1/bands/{id}/membership?version=3")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await applicant.DeleteAsync($"/api/v1/bands/{id}?version=3")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await applicant.DeleteAsync($"/api/v1/bands/{id}/membership?version=3")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await leader.DeleteAsync($"/api/v1/bands/{id}?version=4")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await visitor.GetAsync($"/api/v1/bands/{id}")).StatusCode);
    }
    [Fact]
    public async Task Club_requests_require_review_and_user_metadata_cannot_grant_management()
    {
        using var app = new ApiFactory(); var id = Guid.NewGuid(); using var user = app.Authenticated(id);
        using var fakeAdmin = app.Authenticated(userMetadata: "{\"community_role\":\"admin\"}"); using var admin = app.Authenticated(editorialRole: "admin");
        Assert.Equal(HttpStatusCode.Forbidden, (await user.PostAsJsonAsync("/api/v1/departments/equipo-computacion/membership", new { version = 0 })).StatusCode);
        var pending = await Json(await user.PostAsJsonAsync("/api/v1/departments/club-ciencias/membership", new { version = 0 }));
        Assert.Equal("pending", pending.GetProperty("membership").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, (await fakeAdmin.GetAsync("/api/v1/departments/club-ciencias/requests")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await user.PostAsJsonAsync($"/api/v1/departments/club-ciencias/memberships/{id}/review", new { accept = true, version = 1 })).StatusCode);
        var active = await Json(await admin.PostAsJsonAsync($"/api/v1/departments/club-ciencias/memberships/{id}/review", new { accept = true, version = 1 }));
        Assert.Equal("active", active.GetProperty("membership").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, (await admin.PostAsJsonAsync($"/api/v1/departments/club-ciencias/memberships/{id}/review", new { accept = true, version = 2 })).StatusCode);
    }
    [Fact]
    public async Task Editorial_queue_and_search_use_server_side_filters()
    {
        using var app = new ApiFactory(); using var author = app.Authenticated(); using var editor = app.Authenticated(editorialRole: "editor"); using var visitor = app.CreateClient();
        var article = await Json(await author.PostAsJsonAsync("/api/v1/articles", new { title = "Ciencia en el campus", content = "Un proyecto científico de estudiantes.", category = "noticia", dayOfWeek = "lunes", editionDate = "2026-12-06" }));
        var id = article.GetProperty("id").GetString();
        Assert.Equal(HttpStatusCode.Forbidden, (await author.GetAsync("/api/v1/articles/pending")).StatusCode);
        Assert.Equal(1, (await Json(await editor.GetAsync("/api/v1/articles/pending"))).GetProperty("total").GetInt32());
        await editor.PostAsJsonAsync($"/api/v1/articles/{id}/review", new { decision = "approved" });
        Assert.Equal(1, (await Json(await visitor.GetAsync("/api/v1/articles?q=CIENCIA&day=lunes&date=2026-12-06"))).GetProperty("total").GetInt32());
        Assert.Equal(0, (await Json(await visitor.GetAsync("/api/v1/articles?day=martes"))).GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.BadRequest, (await visitor.GetAsync("/api/v1/articles?day=invalid")).StatusCode);
    }
    [Fact]
    public async Task Browser_preflight_allows_profile_and_membership_changes_from_the_local_application()
    {
        using var app = new ApiFactory(); using var client = app.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/v1/community/me");
        request.Headers.Add("Origin", "http://127.0.0.1:5173");
        request.Headers.Add("Access-Control-Request-Method", "PUT");
        request.Headers.Add("Access-Control-Request-Headers", "authorization,content-type");
        var response = await client.SendAsync(request);
        Assert.Equal("http://127.0.0.1:5173", response.Headers.GetValues("Access-Control-Allow-Origin").Single());
        Assert.Contains("PUT", response.Headers.GetValues("Access-Control-Allow-Methods").Single());
        Assert.Contains("DELETE", response.Headers.GetValues("Access-Control-Allow-Methods").Single());
    }
    [Fact]
    public void PostgreSql_module_schema_is_isolated_from_legacy_tables()
    {
        using var db = new ModuleDbContext(new DbContextOptionsBuilder<ModuleDbContext>().UseNpgsql("Host=127.0.0.1;Database=local_check;Username=local_test").Options);
        var sql = db.Database.GenerateCreateScript();
        Assert.Contains("school_news_module_documents", sql); Assert.Contains("school_news_module_claims", sql);
        Assert.Contains("jsonb", sql); Assert.DoesNotContain("CREATE TABLE public.profiles", sql);
    }
}
