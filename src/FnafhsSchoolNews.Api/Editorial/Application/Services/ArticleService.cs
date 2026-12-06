using FnafhsSchoolNews.Api.Editorial.Domain.Model.Commands;
using FnafhsSchoolNews.Api.Editorial.Domain.Repositories;
using FnafhsSchoolNews.Api.IdentityAndAccess.Application.Contracts;
using FnafhsSchoolNews.Api.Shared.Application.Exceptions;
using FnafhsSchoolNews.Api.Editorial.Domain.Model.Aggregates;
using FnafhsSchoolNews.Api.Shared.Domain.Exceptions;

namespace FnafhsSchoolNews.Api.Editorial.Application.Services;

public sealed class ArticleService(IArticleRepository repository, TimeProvider clock)
{
    public Task<ArticlePage> FeedAsync(string? category, int offset, int limit, CancellationToken ct) =>
        repository.SearchAsync(Search(true, null, category, offset, limit), ct);

    public Task<ArticlePage> SearchFeedAsync(string? category, string? query, string? day, DateOnly? date, int offset, int limit, CancellationToken ct)
    {
        query = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
        if (query?.Length > 100) throw new DomainException("La búsqueda admite hasta 100 caracteres.");
        if (day is not null && !Article.Days.Contains(day)) throw new DomainException("El día no es válido.");
        return repository.SearchAsync(Search(true, null, category, offset, limit) with { Query = query, Day = day, EditionDate = date }, ct);
    }
    public Task<ArticlePage> PendingAsync(Actor actor, int offset, int limit, CancellationToken ct)
    {
        if (!actor.CanReview) throw new ForbiddenException();
        return repository.SearchAsync(Search(false, null, null, offset, limit) with { PendingOnly = true }, ct);
    }

    public Task<ArticlePage> MineAsync(Actor actor, int offset, int limit, CancellationToken ct) =>
        repository.SearchAsync(Search(false, actor.UserId, null, offset, limit), ct);

    public async Task<Article> FindAsync(Guid id, Actor? actor, CancellationToken ct)
    {
        var article = await repository.FindAsync(id, ct) ?? throw new NotFoundException();
        if (article.Status != Article.Published &&
            (actor is null || (actor.UserId != article.AuthorId && !actor.CanReview)))
            throw new NotFoundException();
        return article;
    }

    public async Task<Article> SubmitAsync(Actor actor, SubmitArticle command, CancellationToken ct)
    {
        var article = Article.Submit(actor.UserId, command.Title, command.Subtitle, command.Content,
            command.Category, command.DayOfWeek, command.EditionDate, clock.GetUtcNow());
        await repository.AddAsync(article, ct);
        return article;
    }

    public async Task<Article> ReviewAsync(Actor actor, Guid id, string decision, CancellationToken ct)
    {
        if (!actor.CanReview) throw new ForbiddenException();
        var article = await repository.FindAsync(id, ct) ?? throw new NotFoundException();
        if (article.Status != Article.Pending) throw new ConflictException("La publicación ya fue revisada.");
        article.Review(decision);
        await repository.SaveReviewAsync(article, Article.Pending, ct);
        return article;
    }

    private static ArticleSearch Search(bool publishedOnly, Guid? authorId, string? category, int offset, int limit)
    {
        if (offset < 0 || limit is < 1 or > 100) throw new DomainException("Usa offset mayor o igual a 0 y limit entre 1 y 100.");
        if (category is not null && !Article.Categories.Contains(category)) throw new DomainException("La categoría no es válida.");
        return new ArticleSearch(publishedOnly, authorId, category, offset, limit);
    }
}
