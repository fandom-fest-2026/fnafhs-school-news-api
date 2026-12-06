using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace FnafhsSchoolNews.Api.IdentityAndAccess.Infrastructure.Authentication;

// Supabase publishes JWKS. Do not assume an OpenID discovery document exists.
public sealed class SigningKeysRetriever(string issuer) : IConfigurationRetriever<OpenIdConnectConfiguration>
{
    public async Task<OpenIdConnectConfiguration> GetConfigurationAsync(string address, IDocumentRetriever retriever, CancellationToken ct)
    {
        var document = await retriever.GetDocumentAsync(address, ct);
        var configuration = new OpenIdConnectConfiguration { Issuer = issuer };
        foreach (var key in new JsonWebKeySet(document).GetSigningKeys()) configuration.SigningKeys.Add(key);
        return configuration;
    }
}
