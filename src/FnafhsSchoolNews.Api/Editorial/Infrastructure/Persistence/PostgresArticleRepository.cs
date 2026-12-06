using FnafhsSchoolNews.Api.Editorial.Domain.Repositories;
using FnafhsSchoolNews.Api.Shared.Application.Exceptions;
using FnafhsSchoolNews.Api.Editorial.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace FnafhsSchoolNews.Api.Editorial.Infrastructure.Persistence;

public sealed class PostgresArticleRepository(EditorialDbContext db) : IArticleRepository
{
    public Task<Article?> FindAsync(Guid id, CancellationToken ct) =>
        db.Articles.AsNoTracking().SingleOrDefaultAsync(a => a.Id == id, ct);

    public async Task<ArticlePage> SearchAsync(ArticleSearch search, CancellationToken ct)
    {
        var query = db.Articles.AsNoTracking();
        if (search.PublishedOnly) query = query.Where(a => a.Status == Article.Published);
        if (search.AuthorId is { } author) query = query.Where(a => a.AuthorId == author);
        if (search.Category is { } category) query = query.Where(a => a.Category == category);
        if (search.PendingOnly) query = query.Where(a => a.Status == Article.Pending);
        if (search.Day is { } day) query = query.Where(a => a.DayOfWeek == day);
        if (search.EditionDate is { } date) query = query.Where(a => a.EditionDate == date);
        if (search.Query is { } text) query = query.Where(a => a.Title.ToLower().Contains(text.ToLower()) || a.Content.ToLower().Contains(text.ToLower()));
        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id)
            .Skip(search.Offset).Take(search.Limit).ToArrayAsync(ct);
        return new ArticlePage(items, total, search.Offset, search.Limit);
    }

    public async Task AddAsync(Article article, CancellationToken ct)
    {
        db.Articles.Add(article);
        await db.SaveChangesAsync(ct);
    }

    public async Task SaveReviewAsync(Article article, string expectedStatus, CancellationToken ct)
    {
        var changed = await db.Articles.Where(a => a.Id == article.Id && a.Status == expectedStatus)
            .ExecuteUpdateAsync(update => update.SetProperty(a => a.Status, article.Status), ct);
        if (changed != 1) throw new ConflictException("La publicación cambió durante la revisión.");
    }
}
