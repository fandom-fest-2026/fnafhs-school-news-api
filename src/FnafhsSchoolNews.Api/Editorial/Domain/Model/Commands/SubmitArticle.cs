namespace FnafhsSchoolNews.Api.Editorial.Domain.Model.Commands;

public sealed record SubmitArticle(string Title, string? Subtitle, string Content,
    string Category, string DayOfWeek, DateOnly EditionDate);
