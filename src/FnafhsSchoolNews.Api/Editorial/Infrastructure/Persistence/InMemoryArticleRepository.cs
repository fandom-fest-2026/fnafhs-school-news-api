using FnafhsSchoolNews.Api.Editorial.Domain.Repositories;
using FnafhsSchoolNews.Api.Shared.Application.Exceptions;
using FnafhsSchoolNews.Api.Editorial.Domain.Model.Aggregates;

namespace FnafhsSchoolNews.Api.Editorial.Infrastructure.Persistence;

public sealed class InMemoryArticleRepository : IArticleRepository
{
    private readonly Dictionary<Guid, Article> _articles = [];
    private readonly object _gate = new();

    public Task<Article?> FindAsync(Guid id, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lock (_gate) return Task.FromResult(_articles.GetValueOrDefault(id)?.Copy());
    }

    public Task<ArticlePage> SearchAsync(ArticleSearch search, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lock (_gate)
        {
            var items = _articles.Values.Where(a => !search.PublishedOnly || a.Status == Article.Published)
                .Where(a => search.AuthorId is null || a.AuthorId == search.AuthorId)
                .Where(a => search.Category is null || a.Category == search.Category)
                .Where(a => !search.PendingOnly || a.Status == Article.Pending)
                .Where(a => search.Day is null || a.DayOfWeek == search.Day)
                .Where(a => search.EditionDate is null || a.EditionDate == search.EditionDate)
                .Where(a => search.Query is null || a.Title.Contains(search.Query, StringComparison.OrdinalIgnoreCase) || a.Content.Contains(search.Query, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id).ToArray();
            return Task.FromResult(new ArticlePage(items.Skip(search.Offset).Take(search.Limit)
                .Select(a => a.Copy()).ToArray(), items.Length, search.Offset, search.Limit));
        }
    }

    public Task AddAsync(Article article, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lock (_gate) _articles.Add(article.Id, article.Copy());
        return Task.CompletedTask;
    }

    public Task SaveReviewAsync(Article article, string expectedStatus, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lock (_gate)
        {
            if (!_articles.TryGetValue(article.Id, out var stored) || stored.Status != expectedStatus)
                throw new ConflictException("La publicación cambió durante la revisión.");
            _articles[article.Id] = article.Copy();
        }
        return Task.CompletedTask;
    }
}
