using System.ComponentModel.DataAnnotations;

namespace FnafhsSchoolNews.Api.Editorial.Interfaces.REST.Resources;

public sealed record SubmitArticleRequest(
    [Required, StringLength(160, MinimumLength = 3)] string Title,
    [StringLength(300)] string? Subtitle,
    [Required, StringLength(20000, MinimumLength = 10)] string Content,
    [Required] string Category,
    [Required] string DayOfWeek,
    DateOnly EditionDate);

public sealed record ReviewArticleRequest([Required] string Decision);
