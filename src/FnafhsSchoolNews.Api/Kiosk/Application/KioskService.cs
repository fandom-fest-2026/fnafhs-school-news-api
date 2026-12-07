using FnafhsSchoolNews.Api.Kiosk.Domain.Models;
using FnafhsSchoolNews.Api.Kiosk.Domain.Repositories;
using FnafhsSchoolNews.Api.Shared.Application.Exceptions;

namespace FnafhsSchoolNews.Api.Kiosk.Application;

public sealed class KioskService(IKioskCatalog catalog)
{
    public IReadOnlyList<Shop> Shops() => catalog.Shops;
    public ShopCatalog Find(string slug) => catalog.Find(slug) ?? throw new NotFoundException();
}
