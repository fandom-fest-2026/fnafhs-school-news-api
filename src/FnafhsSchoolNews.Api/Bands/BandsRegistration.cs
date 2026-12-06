using FnafhsSchoolNews.Api.Bands.Application;
using FnafhsSchoolNews.Api.Bands.Domain.Repositories;
using FnafhsSchoolNews.Api.Bands.Infrastructure;

namespace FnafhsSchoolNews.Api.Bands;

public static class BandsRegistration
{
    public static IServiceCollection AddBandsContext(this IServiceCollection services) => services
        .AddSingleton<IMusicCatalog, MusicCatalog>().AddScoped<IBandRepository, BandRepository>().AddScoped<BandService>();
}
