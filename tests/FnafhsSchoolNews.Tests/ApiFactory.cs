using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace FnafhsSchoolNews.Tests;

public sealed class ApiFactory(bool christmasEnabled = false) : WebApplicationFactory<Program>
{
    public const string Issuer = "https://identity.test/auth/v1";
    private readonly RSA _rsa = RSA.Create(2048);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Database:Provider"] = "InMemory", ["Supabase:Url"] = "", ["Supabase:PublishableKey"] = "",
            ["SeasonalEvents:Christmas:Enabled"] = christmasEnabled.ToString()
        }));
        builder.ConfigureServices(services => services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            options.ConfigurationManager = null;
            options.Configuration = null;
            options.TokenValidationParameters.ValidIssuer = Issuer;
            options.TokenValidationParameters.IssuerSigningKey = new RsaSecurityKey(_rsa);
        }));
    }

    public string Token(Guid? user = null, string? editorialRole = null, string? userMetadata = null,
        string issuer = Issuer, string audience = "authenticated", bool expired = false, bool unsigned = false,
        RSA? signingKey = null, string? subject = null)
    {
        var claims = new List<Claim> { new("sub", subject ?? (user ?? Guid.NewGuid()).ToString()), new("role", "authenticated") };
        if (editorialRole is not null) claims.Add(new Claim("app_metadata", $"{{\"editorial_role\":\"{editorialRole}\"}}", JsonClaimValueTypes.Json));
        if (userMetadata is not null) claims.Add(new Claim("user_metadata", userMetadata, JsonClaimValueTypes.Json));
        var expires = DateTime.UtcNow.AddMinutes(expired ? -5 : 10);
        var jwt = new JwtSecurityToken(issuer, audience, claims, expires.AddMinutes(-10), expires,
            unsigned ? null : new SigningCredentials(new RsaSecurityKey(signingKey ?? _rsa), SecurityAlgorithms.RsaSha256));
        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }

    public HttpClient Authenticated(Guid? user = null, string? editorialRole = null, string? userMetadata = null)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token(user, editorialRole, userMetadata));
        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _rsa.Dispose();
    }
}
