using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using Xunit;

namespace FnafhsSchoolNews.Tests;

public sealed class EditorialApiTests
{
    private static object Draft => new
    {
        title = "Nueva actividad escolar", subtitle = "Para la comunidad", content = "Este es el contenido de una publicación de prueba.",
        category = "noticia", dayOfWeek = "lunes", editionDate = "2026-12-05"
    };

    [Fact]
    public async Task Anonymous_users_cannot_submit_or_access_personal_endpoints()
    {
        using var app = new ApiFactory();
        using var client = app.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/v1/articles", Draft)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/articles/mine")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/auth/me")).StatusCode);
    }

    [Theory]
    [InlineData("expired")]
    [InlineData("issuer")]
    [InlineData("audience")]
    [InlineData("signature")]
    [InlineData("unsigned")]
    [InlineData("subject")]
    public async Task Real_jwt_validation_rejects_invalid_tokens(string failure)
    {
        using var app = new ApiFactory();
        using var otherKey = RSA.Create(2048);
        using var client = app.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", app.Token(
            issuer: failure == "issuer" ? "https://wrong.test" : ApiFactory.Issuer,
            audience: failure == "audience" ? "another-api" : "authenticated",
            expired: failure == "expired", unsigned: failure == "unsigned",
            signingKey: failure == "signature" ? otherKey : null,
            subject: failure == "subject" ? "not-a-user-id" : null));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Submission_is_private_until_an_authorized_reviewer_approves_it()
    {
        using var app = new ApiFactory();
        var authorId = Guid.NewGuid();
        using var author = app.Authenticated(authorId);
        using var stranger = app.Authenticated();
        using var reviewer = app.Authenticated(editorialRole: "editor");
        using var visitor = app.CreateClient();

        var created = await author.PostAsJsonAsync("/api/v1/articles", Draft);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var article = await created.Content.ReadFromJsonAsync<JsonElement>();
        var id = article.GetProperty("id").GetGuid();
        Assert.Equal(authorId, article.GetProperty("authorId").GetGuid());
        Assert.Equal("pending", article.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, (await visitor.GetAsync($"/api/v1/articles/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await stranger.GetAsync($"/api/v1/articles/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await author.GetAsync($"/api/v1/articles/{id}")).StatusCode);
        var feed = await visitor.GetFromJsonAsync<JsonElement>("/api/v1/articles");
        Assert.Equal(0, feed.GetProperty("total").GetInt32());
        var mine = await author.GetFromJsonAsync<JsonElement>("/api/v1/articles/mine");
        Assert.Equal(1, mine.GetProperty("total").GetInt32());
        var theirs = await stranger.GetFromJsonAsync<JsonElement>("/api/v1/articles/mine");
        Assert.Equal(0, theirs.GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, (await author.PostAsJsonAsync($"/api/v1/articles/{id}/review", new { decision = "approved" })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await reviewer.PostAsJsonAsync($"/api/v1/articles/{id}/review", new { decision = "approved" })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await visitor.GetAsync($"/api/v1/articles/{id}")).StatusCode);
        feed = await visitor.GetFromJsonAsync<JsonElement>("/api/v1/articles");
        Assert.Equal(1, feed.GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.Conflict, (await reviewer.PostAsJsonAsync($"/api/v1/articles/{id}/review", new { decision = "rejected" })).StatusCode);
    }

    [Fact]
    public async Task Clients_cannot_choose_the_author_or_initial_status()
    {
        using var app = new ApiFactory();
        using var client = app.Authenticated();
        var malicious = new
        {
            title = "Publicación manipulada", content = "Contenido de una publicación de prueba.", category = "noticia",
            dayOfWeek = "lunes", editionDate = "2026-12-05", authorId = Guid.NewGuid(), status = "published"
        };
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/v1/articles", malicious)).StatusCode);
    }

    [Fact]
    public async Task User_editable_metadata_does_not_grant_editorial_permissions()
    {
        using var app = new ApiFactory();
        using var client = app.Authenticated(userMetadata: "{\"editorial_role\":\"admin\"}");
        Assert.Equal(HttpStatusCode.Forbidden,
            (await client.PostAsJsonAsync($"/api/v1/articles/{Guid.NewGuid()}/review", new { decision = "approved" })).StatusCode);
    }

    [Fact]
    public async Task Unconfigured_login_is_closed_and_rate_limited()
    {
        using var app = new ApiFactory();
        using var client = app.CreateClient();
        for (var attempt = 0; attempt < 5; attempt++)
            Assert.Equal(HttpStatusCode.ServiceUnavailable,
                (await client.PostAsJsonAsync("/api/v1/auth/login", new { email = "test@example.com", password = "local-test-only" })).StatusCode);
        var limited = await client.PostAsJsonAsync("/api/v1/auth/login", new { email = "test@example.com", password = "local-test-only" });
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.NotNull(limited.Headers.RetryAfter);
    }

    [Fact]
    public async Task Unknown_cors_origins_are_not_allowed_and_health_is_public()
    {
        using var app = new ApiFactory();
        using var client = app.CreateClient();
        using var preflight = new HttpRequestMessage(HttpMethod.Options, "/api/v1/articles");
        preflight.Headers.Add("Origin", "https://unknown.test");
        preflight.Headers.Add("Access-Control-Request-Method", "POST");
        var response = await client.SendAsync(preflight);
        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live")).StatusCode);
    }
}
