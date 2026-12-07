using FnafhsSchoolNews.Api.SeasonalEvents.Domain;
using FnafhsSchoolNews.Api.SeasonalEvents.Infrastructure;

namespace FnafhsSchoolNews.Api.SeasonalEvents;

public static class SeasonalEventsRegistration
{
    public static IServiceCollection AddSeasonalEventsContext(this IServiceCollection services) => services
        .AddSingleton(provider => new SeasonalAccessPolicy(provider.GetRequiredService<IConfiguration>().GetValue<bool>("SeasonalEvents:Christmas:Enabled")))
        .AddSingleton<ISeasonalGalleryCatalog, SeasonalGalleryCatalog>();
}
