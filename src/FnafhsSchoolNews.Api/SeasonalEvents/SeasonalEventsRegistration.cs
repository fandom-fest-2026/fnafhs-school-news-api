using FnafhsSchoolNews.Api.SeasonalEvents.Domain;
using FnafhsSchoolNews.Api.SeasonalEvents.Infrastructure;

namespace FnafhsSchoolNews.Api.SeasonalEvents;

public static class SeasonalEventsRegistration
{
    public static IServiceCollection AddSeasonalEventsContext(this IServiceCollection services) => services.AddSingleton<ISeasonalGalleryCatalog, SeasonalGalleryCatalog>();
}
