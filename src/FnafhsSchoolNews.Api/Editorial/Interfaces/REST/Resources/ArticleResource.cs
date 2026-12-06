using FnafhsSchoolNews.Api.Editorial.Domain.Model.Aggregates;

namespace FnafhsSchoolNews.Api.Editorial.Interfaces.REST.Resources;

public sealed record ArticleResource(Guid Id, Guid? AuthorId, string Title, string? Subtitle, string Content,
    string Category, string DayOfWeek, DateOnly EditionDate, string Status, DateTimeOffset? CreatedAt,
    string? ImageUrl, string? VideoUrl)
{
    public static ArticleResource From(Article a) => new(a.Id, a.AuthorId, a.Title, a.Subtitle, a.Content,
        a.Category, a.DayOfWeek, a.EditionDate, a.Status, a.CreatedAt, a.ImageUrl, a.VideoUrl);
}
