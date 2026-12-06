using FnafhsSchoolNews.Api.Editorial.Domain.Model.Aggregates;

namespace FnafhsSchoolNews.Api.Editorial.Domain.Repositories;

public sealed record ArticleSearch(bool PublishedOnly, Guid? AuthorId, string? Category, int Offset, int Limit,
    string? Query = null, string? Day = null, DateOnly? EditionDate = null, bool PendingOnly = false);
public sealed record ArticlePage(IReadOnlyList<Article> Items, int Total, int Offset, int Limit);

public interface IArticleRepository
{
    Task<Article?> FindAsync(Guid id, CancellationToken cancellationToken);
    Task<ArticlePage> SearchAsync(ArticleSearch search, CancellationToken cancellationToken);
    Task AddAsync(Article article, CancellationToken cancellationToken);
    Task SaveReviewAsync(Article article, string expectedStatus, CancellationToken cancellationToken);
}
