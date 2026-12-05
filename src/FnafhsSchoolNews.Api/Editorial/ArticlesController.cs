using System.ComponentModel.DataAnnotations;
using FnafhsSchoolNews.Api.IdentityAndAccess;
using FnafhsSchoolNews.Application.Editorial;
using FnafhsSchoolNews.Domain.Editorial;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FnafhsSchoolNews.Api.Editorial;

public sealed record SubmitArticleRequest(
    [Required, StringLength(160, MinimumLength = 3)] string Title,
    [StringLength(300)] string? Subtitle,
    [Required, StringLength(20000, MinimumLength = 10)] string Content,
    [Required] string Category,
    [Required] string DayOfWeek,
    DateOnly EditionDate);

public sealed record ReviewArticleRequest([Required] string Decision);
public sealed record ArticleResource(Guid Id, Guid? AuthorId, string Title, string? Subtitle, string Content,
    string Category, string DayOfWeek, DateOnly EditionDate, string Status, DateTimeOffset? CreatedAt,
    string? ImageUrl, string? VideoUrl)
{
    public static ArticleResource From(Article a) => new(a.Id, a.AuthorId, a.Title, a.Subtitle, a.Content,
        a.Category, a.DayOfWeek, a.EditionDate, a.Status, a.CreatedAt, a.ImageUrl, a.VideoUrl);
}

[ApiController]
[Route("api/v1/articles")]
[RequestSizeLimit(128 * 1024)]
public sealed class ArticlesController(ArticleService service) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Feed(CancellationToken ct, string? category = null, int offset = 0, int limit = 20)
    {
        var page = await service.FeedAsync(category, offset, limit, ct);
        return Ok(new { items = page.Items.Select(ArticleResource.From), page.Total, page.Offset, page.Limit });
    }

    [HttpGet("mine")]
    [Authorize]
    public async Task<IActionResult> Mine(CancellationToken ct, int offset = 0, int limit = 20)
    {
        var page = await service.MineAsync(EditorialAccess.Actor(User)!, offset, limit, ct);
        return Ok(new { items = page.Items.Select(ArticleResource.From), page.Total, page.Offset, page.Limit });
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> Find(Guid id, CancellationToken ct) =>
        Ok(ArticleResource.From(await service.FindAsync(id, EditorialAccess.Actor(User), ct)));

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Submit(SubmitArticleRequest request, CancellationToken ct)
    {
        var article = await service.SubmitAsync(EditorialAccess.Actor(User)!, new SubmitArticle(request.Title,
            request.Subtitle, request.Content, request.Category, request.DayOfWeek, request.EditionDate), ct);
        return CreatedAtAction(nameof(Find), new { id = article.Id }, ArticleResource.From(article));
    }

    [HttpPost("{id:guid}/review")]
    [Authorize(Policy = EditorialAccess.Policy)]
    public async Task<IActionResult> Review(Guid id, ReviewArticleRequest request, CancellationToken ct) =>
        Ok(ArticleResource.From(await service.ReviewAsync(EditorialAccess.Actor(User)!, id, request.Decision, ct)));
}
