using FnafhsSchoolNews.Api.Editorial.Domain.Model.Aggregates;
using NetArchTest.Rules;
using Xunit;

namespace FnafhsSchoolNews.Tests;

public sealed class ArchitectureTests
{
    private const string Root = "FnafhsSchoolNews.Api";
    private static readonly string[] Contexts =
        ["Editorial", "IdentityAndAccess", "Community", "Departments", "Bands", "SeasonalEvents", "Kiosk"];

    [Theory]
    [InlineData("Editorial.Domain")]
    [InlineData("Community.Domain")]
    [InlineData("Bands.Domain")]
    [InlineData("Departments.Domain")]
    [InlineData("SeasonalEvents.Domain")]
    [InlineData("Kiosk.Domain")]
    [InlineData("Shared.Domain")]
    [InlineData("Editorial.Application")]
    [InlineData("IdentityAndAccess.Application")]
    [InlineData("Community.Application")]
    [InlineData("Bands.Application")]
    [InlineData("Departments.Application")]
    [InlineData("Kiosk.Application")]
    [InlineData("Shared.Application")]
    public void Inner_layers_do_not_depend_on_adapters_or_frameworks(string layer)
    {
        var forbidden = Contexts.Append("Shared")
            .SelectMany(context => new[] { $"{Root}.{context}.Infrastructure", $"{Root}.{context}.Interfaces" })
            .Concat(["Microsoft.AspNetCore", "Microsoft.EntityFrameworkCore", "Microsoft.Extensions",
                "Npgsql", "Scalar", "System.Net.Http", "System.Security.Claims"])
            .ToList();
        if (layer.EndsWith(".Domain", StringComparison.Ordinal))
            forbidden.AddRange(Contexts.Append("Shared").Select(context => $"{Root}.{context}.Application"));

        var selection = Types.InAssembly(typeof(Article).Assembly).That().ResideInNamespace($"{Root}.{layer}");
        Assert.NotEmpty(selection.GetTypes());
        AssertArchitecture(selection.ShouldNot().HaveDependencyOnAny(forbidden.ToArray()).GetResult());
    }

    [Theory]
    [InlineData("Editorial")]
    [InlineData("IdentityAndAccess")]
    [InlineData("Community")]
    [InlineData("Bands")]
    [InlineData("Departments")]
    [InlineData("SeasonalEvents")]
    [InlineData("Kiosk")]
    [InlineData("Shared")]
    public void Contexts_only_use_the_explicit_identity_contracts_across_boundaries(string context)
    {
        var forbidden = Contexts.Where(other => other != context)
            .SelectMany(other => context != "Shared" && other == "IdentityAndAccess"
                // Editorial consumes the verified actor contract and the claims facade, never the provider.
                ? new[] { $"{Root}.{other}.Domain", $"{Root}.{other}.Infrastructure", $"{Root}.{other}.Interfaces.REST" }
                : new[] { $"{Root}.{other}" })
            .ToArray();
        var selection = Types.InAssembly(typeof(Article).Assembly).That().ResideInNamespace($"{Root}.{context}");
        Assert.NotEmpty(selection.GetTypes());
        AssertArchitecture(selection.ShouldNot().HaveDependencyOnAny(forbidden).GetResult());
    }

    [Theory]
    [InlineData("Editorial")]
    [InlineData("IdentityAndAccess")]
    [InlineData("Community")]
    [InlineData("Bands")]
    [InlineData("Departments")]
    [InlineData("SeasonalEvents")]
    [InlineData("Kiosk")]
    public void Infrastructure_does_not_call_http_controllers(string context) =>
        AssertArchitecture(Types.InAssembly(typeof(Article).Assembly).That()
            .ResideInNamespace($"{Root}.{context}.Infrastructure").ShouldNot()
            .HaveDependencyOn($"{Root}.{context}.Interfaces").GetResult());

    [Fact]
    public void Shared_has_one_namespace_root_outside_the_contexts()
    {
        var shared = typeof(Article).Assembly.GetTypes().Where(type =>
            type.Namespace?.Split('.').Contains("Shared") == true).ToArray();
        Assert.NotEmpty(shared);
        Assert.All(shared, type => Assert.StartsWith($"{Root}.Shared.", type.Namespace!));
    }

    private static void AssertArchitecture(TestResult result) =>
        Assert.True(result.IsSuccessful, "Dependencias no permitidas: " +
            string.Join(", ", result.FailingTypeNames ?? []));
}
