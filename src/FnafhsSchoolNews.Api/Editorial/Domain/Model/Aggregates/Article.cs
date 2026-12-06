using System.Collections.Frozen;
using FnafhsSchoolNews.Api.Shared.Domain.Exceptions;

namespace FnafhsSchoolNews.Api.Editorial.Domain.Model.Aggregates;

public sealed class Article
{
    public const string Pending = "pending";
    public const string Published = "published";
    public const string Rejected = "rejected";
    public static IReadOnlySet<string> Categories { get; } = new[]
        { "noticia", "rumor", "entrevista", "evento", "aviso", "carta", "batalla", "ship" }.ToFrozenSet();
    public static IReadOnlySet<string> Days { get; } = new[]
        { "lunes", "martes", "miercoles", "jueves", "viernes", "sabado", "domingo" }.ToFrozenSet();

    private Article() { }
    public Guid Id { get; private set; }
    public Guid? AuthorId { get; private set; }
    public string Title { get; private set; } = "";
    public string? Subtitle { get; private set; }
    public string Content { get; private set; } = "";
    public string Category { get; private set; } = "";
    public string DayOfWeek { get; private set; } = "";
    public DateOnly EditionDate { get; private set; }
    public string Status { get; private set; } = Pending;
    public DateTimeOffset? CreatedAt { get; private set; }
    public string? ImageUrl { get; private set; }
    public string? VideoUrl { get; private set; }

    public static Article Submit(Guid authorId, string title, string? subtitle, string content,
        string category, string dayOfWeek, DateOnly editionDate, DateTimeOffset now)
    {
        if (authorId == Guid.Empty) throw new DomainException("El autor es obligatorio.");
        title = (title ?? "").Trim();
        content = (content ?? "").Trim();
        subtitle = string.IsNullOrWhiteSpace(subtitle) ? null : subtitle.Trim();
        if (title.Length is < 3 or > 160) throw new DomainException("El titular debe tener entre 3 y 160 caracteres.");
        if (content.Length is < 10 or > 20000) throw new DomainException("El contenido debe tener entre 10 y 20000 caracteres.");
        if (subtitle?.Length > 300) throw new DomainException("El subtítulo no puede superar 300 caracteres.");
        if (!Categories.Contains(category)) throw new DomainException("La categoría no es válida.");
        if (!Days.Contains(dayOfWeek)) throw new DomainException("El día no es válido.");
        if (editionDate == default) throw new DomainException("La fecha de edición es obligatoria.");
        return new Article
        {
            Id = Guid.NewGuid(), AuthorId = authorId, Title = title, Subtitle = subtitle,
            Content = content, Category = category, DayOfWeek = dayOfWeek,
            EditionDate = editionDate, Status = Pending, CreatedAt = now
        };
    }

    public void Review(string decision)
    {
        if (Status != Pending) throw new DomainException("Solo se puede revisar una publicación pendiente.");
        Status = decision switch
        {
            "approved" => Published,
            "rejected" => Rejected,
            _ => throw new DomainException("La decisión debe ser approved o rejected.")
        };
    }

    public Article Copy() => (Article)MemberwiseClone();
}
