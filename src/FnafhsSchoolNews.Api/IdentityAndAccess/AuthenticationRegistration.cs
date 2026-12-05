using System.Security.Claims;
using FnafhsSchoolNews.Infrastructure.IdentityAndAccess;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace FnafhsSchoolNews.Api.IdentityAndAccess;

public static class AuthenticationRegistration
{
    public static IServiceCollection AddCommunityAuthentication(this IServiceCollection services, IConfiguration config, IHostEnvironment environment)
    {
        var supabase = config.GetSection("Supabase").Get<SupabaseOptions>() ?? new SupabaseOptions();
        if (!string.IsNullOrEmpty(supabase.Url))
        {
            if (!Uri.TryCreate(supabase.Url, UriKind.Absolute, out var uri) || uri.Scheme != "https" ||
                !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Query) ||
                !string.IsNullOrEmpty(uri.Fragment) || uri.AbsolutePath != "/")
                throw new InvalidOperationException("Supabase:Url debe ser la dirección HTTPS base del proyecto.");
            if (environment.IsDevelopment() && uri.Host == "nxgprxehhenswkgafpgb.supabase.co")
                throw new InvalidOperationException("El proyecto de producción conocido no está permitido en Development.");
        }
        if (!environment.IsDevelopment() && !environment.IsEnvironment("Testing") && !supabase.IsConfigured)
            throw new InvalidOperationException("La autenticación debe estar configurada fuera de Development o Testing.");
        if (supabase.PublishableKey.StartsWith("sb_secret_", StringComparison.Ordinal))
            throw new InvalidOperationException("Usa una clave publicable para el servicio de acceso, no una clave secreta.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.SaveToken = true;
            options.IncludeErrorDetails = false;
            var issuer = string.IsNullOrWhiteSpace(supabase.Url) ? "urn:fnafhs:unconfigured" : $"{supabase.Url.TrimEnd('/')}/auth/v1";
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true, ValidIssuer = issuer,
                ValidateAudience = true, ValidAudience = supabase.Audience,
                ValidateLifetime = true, RequireExpirationTime = true,
                RequireSignedTokens = true, ValidateIssuerSigningKey = true,
                ValidAlgorithms = [SecurityAlgorithms.RsaSha256, SecurityAlgorithms.EcdsaSha256],
                ClockSkew = TimeSpan.FromSeconds(30), NameClaimType = "sub"
            };
            if (!string.IsNullOrWhiteSpace(supabase.Url))
                options.ConfigurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
                    $"{issuer}/.well-known/jwks.json", new SigningKeysRetriever(issuer),
                    new HttpDocumentRetriever { RequireHttps = true });
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = context =>
                {
                    if (!Guid.TryParse(context.Principal?.FindFirstValue("sub"), out var id) || id == Guid.Empty)
                        context.Fail("Invalid subject.");
                    return Task.CompletedTask;
                }
            };
        });
        services.AddAuthorizationBuilder().AddPolicy(EditorialAccess.Policy,
            policy => policy.RequireAuthenticatedUser().RequireAssertion(context => EditorialAccess.CanReview(context.User)));
        return services;
    }
}
