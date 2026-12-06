using System.Net;
using System.Text;
using FnafhsSchoolNews.Api.Shared.Application.Exceptions;
using FnafhsSchoolNews.Api.IdentityAndAccess.Infrastructure.Supabase;
using Microsoft.Extensions.Options;
using Xunit;

namespace FnafhsSchoolNews.Tests;

public sealed class IdentityProviderTests
{
    [Fact]
    public async Task Login_sends_credentials_only_to_the_configured_provider_and_returns_its_session()
    {
        var handler = new StubHandler(async request =>
        {
            Assert.Equal("https://identity.test/auth/v1/token?grant_type=password", request.RequestUri!.ToString());
            Assert.Equal("sb_publishable_test", request.Headers.GetValues("apikey").Single());
            Assert.Contains("test@example.com", await request.Content!.ReadAsStringAsync());
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"access_token\":\"access-test\",\"refresh_token\":\"refresh-test\",\"expires_in\":3600,\"token_type\":\"bearer\"}", Encoding.UTF8, "application/json")
            };
        });
        var provider = Provider(handler);
        var session = await provider.SignInAsync("test@example.com", "test-password", default);
        Assert.Equal("access-test", session.AccessToken);
        Assert.Equal("refresh-test", session.RefreshToken);
    }

    [Fact]
    public async Task Invalid_credentials_do_not_expose_the_provider_response()
    {
        var provider = Provider(new StubHandler(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
        { Content = new StringContent("sensitive upstream detail") })));
        var error = await Assert.ThrowsAsync<InvalidCredentialsException>(() => provider.SignInAsync("test@example.com", "bad-password", default));
        Assert.DoesNotContain("sensitive", error.Message);
    }

    private static SupabaseIdentityProvider Provider(HttpMessageHandler handler) => new(new HttpClient(handler), Options.Create(
        new SupabaseOptions { Url = "https://identity.test", PublishableKey = "sb_publishable_test" }));

    private sealed class StubHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> handle) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) => handle(request);
    }
}
