using FnafhsSchoolNews.Api.Kiosk.Application;
using FnafhsSchoolNews.Api.Kiosk.Domain.Repositories;
using FnafhsSchoolNews.Api.Kiosk.Infrastructure;

namespace FnafhsSchoolNews.Api.Kiosk;

public static class KioskRegistration
{
    public static IServiceCollection AddKioskContext(this IServiceCollection services) => services
        .AddSingleton<IKioskCatalog, JsonKioskCatalog>().AddScoped<KioskService>();
}
