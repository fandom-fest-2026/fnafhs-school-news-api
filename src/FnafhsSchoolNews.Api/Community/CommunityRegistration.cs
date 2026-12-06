using FnafhsSchoolNews.Api.Community.Application;
using FnafhsSchoolNews.Api.Community.Domain.Repositories;
using FnafhsSchoolNews.Api.Community.Infrastructure;

namespace FnafhsSchoolNews.Api.Community;

public static class CommunityRegistration
{
    public static IServiceCollection AddCommunityContext(this IServiceCollection services) => services
        .AddSingleton<IHouseCatalog, HouseCatalog>().AddScoped<IProfileRepository, ProfileRepository>().AddScoped<ProfileService>();
}
