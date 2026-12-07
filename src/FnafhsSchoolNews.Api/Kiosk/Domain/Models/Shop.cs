namespace FnafhsSchoolNews.Api.Kiosk.Domain.Models;

public sealed record Shop(string Slug, string Name, string Description, bool IsPlaceholder);
public sealed record CatalogItem(string Slug, string Name, string Description);
public sealed record ShopCatalog(Shop Shop, IReadOnlyList<CatalogItem> Items);
