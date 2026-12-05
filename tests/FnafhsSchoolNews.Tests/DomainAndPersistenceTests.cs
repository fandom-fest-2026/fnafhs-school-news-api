using FnafhsSchoolNews.Application.Editorial;
using FnafhsSchoolNews.Application.IdentityAndAccess;
using FnafhsSchoolNews.Application.Shared;
using FnafhsSchoolNews.Domain.Editorial;
using FnafhsSchoolNews.Domain.Shared;
using FnafhsSchoolNews.Infrastructure.Editorial;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FnafhsSchoolNews.Tests;

public sealed class DomainAndPersistenceTests
{
    private static Article NewArticle(string category = "noticia", string day = "lunes") =>
        Article.Submit(Guid.NewGuid(), "Noticia de prueba", null, "Contenido suficientemente largo.", category, day,
            new DateOnly(2026, 12, 5), DateTimeOffset.UtcNow);

    [Theory]
    [InlineData("invalid", "lunes")]
    [InlineData("noticia", "invalid")]
    public void Invalid_business_values_are_rejected(string category, string day) =>
        Assert.Throws<DomainException>(() => NewArticle(category, day));

    [Fact]
    public void Review_is_a_domain_transition_that_cannot_be_repeated()
    {
        var article = NewArticle();
        article.Review("rejected");
        Assert.Equal(Article.Rejected, article.Status);
        Assert.Throws<DomainException>(() => article.Review("approved"));
    }

    [Fact]
    public async Task Concurrent_review_cannot_silently_overwrite_an_existing_decision()
    {
        var repo = new InMemoryArticleRepository();
        var article = NewArticle();
        await repo.AddAsync(article, default);
        var first = (await repo.FindAsync(article.Id, default))!;
        var second = (await repo.FindAsync(article.Id, default))!;
        first.Review("approved");
        second.Review("rejected");
        await repo.SaveReviewAsync(first, Article.Pending, default);
        await Assert.ThrowsAsync<ConflictException>(() => repo.SaveReviewAsync(second, Article.Pending, default));
        Assert.Equal(Article.Published, (await repo.FindAsync(article.Id, default))!.Status);
    }

    [Fact]
    public async Task Application_authorization_also_protects_calls_outside_controllers()
    {
        var service = new ArticleService(new InMemoryArticleRepository(), TimeProvider.System);
        await Assert.ThrowsAsync<ForbiddenException>(() => service.ReviewAsync(new Actor(Guid.NewGuid(), false),
            Guid.NewGuid(), "approved", default));
    }

    [Fact]
    public void PostgreSql_mapping_matches_the_existing_articles_schema_without_a_connection()
    {
        var options = new DbContextOptionsBuilder<EditorialDbContext>()
            .UseNpgsql("Host=127.0.0.1;Database=local_schema_check;Username=local_user").Options;
        using var db = new EditorialDbContext(options);
        var entity = db.Model.FindEntityType(typeof(Article))!;
        Assert.Equal("articles", entity.GetTableName());
        Assert.Equal("public", entity.GetSchema());
        var sql = db.Articles.Where(a => a.Status == Article.Published).ToQueryString();
        Assert.Contains("public.articles", sql);
        Assert.Contains("author_id", sql);
        Assert.Contains("edition_date", sql);
    }

    [Fact]
    public void Domain_and_application_do_not_reference_infrastructure_or_web_frameworks()
    {
        var domain = typeof(Article).Assembly.GetReferencedAssemblies().Select(a => a.Name!).ToArray();
        Assert.DoesNotContain(domain, name => name.Contains("EntityFramework") || name.Contains("AspNetCore") || name.Contains("Infrastructure"));
        var application = typeof(ArticleService).Assembly.GetReferencedAssemblies().Select(a => a.Name!).ToArray();
        Assert.DoesNotContain(application, name => name.Contains("Infrastructure") || name.Contains("FnafhsSchoolNews.Api"));
    }
}
