using FnafhsSchoolNews.Api.IdentityAndAccess.Application.Contracts;
using FnafhsSchoolNews.Api.IdentityAndAccess.Infrastructure.Authentication;
using FnafhsSchoolNews.Api.IdentityAndAccess.Infrastructure.Supabase;
using FnafhsSchoolNews.Api.IdentityAndAccess.Interfaces.ACL;

namespace FnafhsSchoolNews.Api.IdentityAndAccess;

public static class IdentityAndAccessRegistration
{
    public static IServiceCollection AddIdentityAndAccessContext(this IServiceCollection services,
        IConfiguration configuration, IHostEnvironment environment)
    {
        services.Configure<SupabaseOptions>(configuration.GetSection("Supabase"));
        services.AddHttpClient<IIdentityProvider, SupabaseIdentityProvider>(client =>
            client.Timeout = TimeSpan.FromSeconds(10));
        services.AddCommunityAuthentication(configuration, environment);
        services.AddAuthorizationBuilder().AddPolicy(ActorAccess.Policy,
            policy => policy.RequireAuthenticatedUser().RequireAssertion(context => ActorAccess.CanReview(context.User)));
        services.AddAuthorizationBuilder().AddPolicy(ActorAccess.CommunityPolicy,
            policy => policy.RequireAuthenticatedUser().RequireAssertion(context => ActorAccess.CanManageCommunity(context.User)));
        return services;
    }
}
