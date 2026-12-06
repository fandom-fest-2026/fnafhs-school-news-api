using FnafhsSchoolNews.Api.Shared.Infrastructure.Configuration;
using FnafhsSchoolNews.Api.Editorial;
using FnafhsSchoolNews.Api.IdentityAndAccess.Infrastructure.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace FnafhsSchoolNews.Tests;

public sealed class ConfigurationSafetyTests
{
    [Theory]
    [InlineData("Supabase:PublishableKey", "UPC 123")]
    [InlineData("ConnectionStrings:Database", "Host=localhost;Password=UPC 123")]
    [InlineData("Supabase:Url", "upc 123")]
    public void Search_markers_cannot_be_used_as_real_configuration(string key, string value)
    {
        Assert.Throws<InvalidOperationException>(() => ConfigurationSafety.RejectPlaceholders(Config((key, value))));
    }

    [Fact]
    public void Empty_local_configuration_still_allows_the_isolated_mode()
    {
        ConfigurationSafety.RejectPlaceholders(Config());
    }

    [Fact]
    public void Production_cannot_start_with_temporary_storage()
    {
        var config = Config(("Database:Provider", "InMemory"));
        Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddEditorialContext(config, new TestEnvironment("Production")));
    }

    [Fact]
    public void Production_requires_an_identity_provider()
    {
        Assert.Throws<InvalidOperationException>(() => new ServiceCollection()
            .AddCommunityAuthentication(Config(), new TestEnvironment("Production")));
    }

    [Fact]
    public void Development_cannot_use_the_known_production_supabase_project()
    {
        var config = Config(("Supabase:Url", "https://nxgprxehhenswkgafpgb.supabase.co"), ("Supabase:PublishableKey", "sb_publishable_test"));
        Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddCommunityAuthentication(config, new TestEnvironment("Development")));
    }

    [Fact]
    public void Development_cannot_open_a_remote_postgresql_database()
    {
        var config = Config(("Database:Provider", "Postgres"),
            ("ConnectionStrings:Database", "Host=db.remote.test;Database=community;Username=local_test"));
        Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddEditorialContext(config, new TestEnvironment("Development")));
    }

    [Theory]
    [InlineData("http://identity.test")]
    [InlineData("https://identity.test/another-path")]
    [InlineData("https://identity.test?project=other")]
    public void Identity_endpoints_must_have_a_valid_https_base_address(string url)
    {
        Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddCommunityAuthentication(
            Config(("Supabase:Url", url)), new TestEnvironment("Development")));
    }

    private static IConfiguration Config(params (string Key, string Value)[] entries) =>
        new ConfigurationBuilder().AddInMemoryCollection(entries.ToDictionary(e => e.Key, e => (string?)e.Value)).Build();

    private sealed class TestEnvironment(string name) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = name;
        public string ApplicationName { get; set; } = "Tests";
        public string ContentRootPath { get; set; } = ".";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
