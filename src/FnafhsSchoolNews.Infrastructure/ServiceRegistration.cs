using FnafhsSchoolNews.Application.Editorial;
using FnafhsSchoolNews.Application.IdentityAndAccess;
using FnafhsSchoolNews.Infrastructure.Editorial;
using FnafhsSchoolNews.Infrastructure.IdentityAndAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;

namespace FnafhsSchoolNews.Infrastructure;

public static class ServiceRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config, IHostEnvironment environment)
    {
        var provider = config["Database:Provider"] ?? "InMemory";
        if (provider == "InMemory")
        {
            if (!environment.IsDevelopment() && !environment.IsEnvironment("Testing"))
                throw new InvalidOperationException("El almacenamiento temporal solo se permite en Development o Testing.");
            services.AddSingleton<IArticleRepository, InMemoryArticleRepository>();
        }
        else if (provider == "Postgres")
        {
            var connection = config.GetConnectionString("Database");
            if (string.IsNullOrWhiteSpace(connection)) throw new InvalidOperationException("Falta ConnectionStrings:Database.");
            var parsed = new NpgsqlConnectionStringBuilder(connection);
            if (environment.IsDevelopment() && parsed.Host is not ("localhost" or "127.0.0.1" or "::1"))
                throw new InvalidOperationException("En Development solo se permite PostgreSQL local. Usa un entorno separado para una base remota.");
            services.AddDbContext<EditorialDbContext>(options => options.UseNpgsql(connection));
            services.AddScoped<IArticleRepository, PostgresArticleRepository>();
        }
        else throw new InvalidOperationException("Database:Provider debe ser InMemory o Postgres.");

        services.Configure<SupabaseOptions>(config.GetSection("Supabase"));
        services.AddHttpClient<IIdentityProvider, SupabaseIdentityProvider>(client => client.Timeout = TimeSpan.FromSeconds(10));
        return services;
    }
}
