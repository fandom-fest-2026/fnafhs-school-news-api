namespace FnafhsSchoolNews.Api.SeasonalEvents.Domain;

public sealed record GalleryMedia(string Name, string Url, string Category);
public sealed record SeasonalGallery(string Slug, string Name, string Description, GalleryMedia[] Photos, GalleryMedia[] Videos);
public interface ISeasonalGalleryCatalog { SeasonalGallery Christmas { get; } }
