using FnafhsSchoolNews.Api.Editorial.Domain.Model.Commands;
using FnafhsSchoolNews.Api.Editorial.Interfaces.REST.Resources;
using FnafhsSchoolNews.Api.IdentityAndAccess.Interfaces.ACL;
using FnafhsSchoolNews.Api.Editorial.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FnafhsSchoolNews.Api.Editorial.Interfaces.REST;

[ApiController]
[Route("api/v1/articles")]
[RequestSizeLimit(128 * 1024)]
public sealed class ArticlesController(ArticleService service) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Feed(CancellationToken ct, string? category = null, int offset = 0, int limit = 20,
        string? q = null, string? day = null, DateOnly? date = null)
    {
        var page = await service.SearchFeedAsync(category, q, day, date, offset, limit, ct);
        return Ok(new { items = page.Items.Select(ArticleResource.From), page.Total, page.Offset, page.Limit });
    }

    [HttpGet("pending"), Authorize(Policy = ActorAccess.Policy)]
    public async Task<IActionResult> Pending(CancellationToken ct, int offset = 0, int limit = 20)
    {
        var page = await service.PendingAsync(ActorAccess.Actor(User)!, offset, limit, ct);
        return Ok(new { items = page.Items.Select(ArticleResource.From), page.Total, page.Offset, page.Limit });
    }

    [HttpGet("mine")]
    [Authorize]
    public async Task<IActionResult> Mine(CancellationToken ct, int offset = 0, int limit = 20)
    {
        var page = await service.MineAsync(ActorAccess.Actor(User)!, offset, limit, ct);
        return Ok(new { items = page.Items.Select(ArticleResource.From), page.Total, page.Offset, page.Limit });
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> Find(Guid id, CancellationToken ct) =>
        Ok(ArticleResource.From(await service.FindAsync(id, ActorAccess.Actor(User), ct)));

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Submit(SubmitArticleRequest request, CancellationToken ct)
    {
        var article = await service.SubmitAsync(ActorAccess.Actor(User)!, new SubmitArticle(request.Title,
            request.Subtitle, request.Content, request.Category, request.DayOfWeek, request.EditionDate), ct);
        return CreatedAtAction(nameof(Find), new { id = article.Id }, ArticleResource.From(article));
    }

    [HttpPost("{id:guid}/review")]
    [Authorize(Policy = ActorAccess.Policy)]
    public async Task<IActionResult> Review(Guid id, ReviewArticleRequest request, CancellationToken ct) =>
        Ok(ArticleResource.From(await service.ReviewAsync(ActorAccess.Actor(User)!, id, request.Decision, ct)));
}
