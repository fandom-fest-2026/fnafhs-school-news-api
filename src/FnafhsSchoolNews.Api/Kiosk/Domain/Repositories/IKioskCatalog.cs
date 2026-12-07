using FnafhsSchoolNews.Api.Kiosk.Domain.Models;

namespace FnafhsSchoolNews.Api.Kiosk.Domain.Repositories;

public interface IKioskCatalog
{
    IReadOnlyList<Shop> Shops { get; }
    ShopCatalog? Find(string slug);
}
