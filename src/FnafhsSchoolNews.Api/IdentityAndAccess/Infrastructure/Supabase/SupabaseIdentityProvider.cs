using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using FnafhsSchoolNews.Api.IdentityAndAccess.Application.Contracts;
using FnafhsSchoolNews.Api.Shared.Application.Exceptions;
using Microsoft.Extensions.Options;

namespace FnafhsSchoolNews.Api.IdentityAndAccess.Infrastructure.Supabase;

public sealed class SupabaseIdentityProvider(HttpClient http, IOptions<SupabaseOptions> options) : IIdentityProvider
{
    public Task<SessionTokens> SignInAsync(string email, string password, CancellationToken ct) =>
        TokenAsync("password", new { email, password }, ct);

    public Task<SessionTokens> RefreshAsync(string refreshToken, CancellationToken ct) =>
        TokenAsync("refresh_token", new { refresh_token = refreshToken }, ct);

    private async Task<SessionTokens> TokenAsync(string grant, object body, CancellationToken ct)
    {
        using var request = Create(HttpMethod.Post, $"token?grant_type={grant}");
        request.Content = JsonContent.Create(body);
        using var response = await http.SendAsync(request, ct);
        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            throw new InvalidCredentialsException();
        if (!response.IsSuccessStatusCode) throw new IdentityProviderException();
        var token = await response.Content.ReadFromJsonAsync<TokenResponse>(ct) ?? throw new IdentityProviderException();
        if (string.IsNullOrWhiteSpace(token.AccessToken) || string.IsNullOrWhiteSpace(token.RefreshToken))
            throw new IdentityProviderException();
        return new SessionTokens(token.AccessToken, token.RefreshToken, token.ExpiresIn, token.TokenType);
    }

    public async Task SignOutAsync(string accessToken, CancellationToken ct)
    {
        using var request = Create(HttpMethod.Post, "logout?scope=local");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using var response = await http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode) throw new IdentityProviderException();
    }

    private HttpRequestMessage Create(HttpMethod method, string route)
    {
        var config = options.Value;
        if (!config.IsConfigured) throw new DependencyUnavailableException("Configura Supabase de pruebas para usar el acceso de usuarios.");
        var request = new HttpRequestMessage(method, $"{config.Url.TrimEnd('/')}/auth/v1/{route}");
        request.Headers.Add("apikey", config.PublishableKey);
        return request;
    }

    private sealed record TokenResponse(
        [property: JsonPropertyName("access_token")] string AccessToken,
        [property: JsonPropertyName("refresh_token")] string RefreshToken,
        [property: JsonPropertyName("expires_in")] int ExpiresIn,
        [property: JsonPropertyName("token_type")] string TokenType);
}
