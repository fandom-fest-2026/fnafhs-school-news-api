using FnafhsSchoolNews.Api.Shared.Application.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FnafhsSchoolNews.Api.Shared.Infrastructure.Persistence;

public static class ModulePersistenceRegistration
{
    public static IServiceCollection AddModulePersistence(this IServiceCollection services, IConfiguration config, IHostEnvironment environment)
    {
        var provider = config["Database:Provider"] ?? "InMemory";
        if (provider == "InMemory")
        {
            if (!environment.IsDevelopment() && !environment.IsEnvironment("Testing")) throw new InvalidOperationException("InMemory solo se permite en Development o Testing.");
            services.AddSingleton<IModuleDocumentStore, InMemoryModuleDocumentStore>();
        }
        else if (provider == "Postgres")
        {
            var connection = config.GetConnectionString("Database");
            if (string.IsNullOrWhiteSpace(connection)) throw new InvalidOperationException("Falta ConnectionStrings:Database.");
            var parsed = new NpgsqlConnectionStringBuilder(connection);
            if (environment.IsDevelopment() && parsed.Host is not ("localhost" or "127.0.0.1" or "::1")) throw new InvalidOperationException("En Development solo se permite PostgreSQL local.");
            services.AddDbContext<ModuleDbContext>(options => options.UseNpgsql(connection));
            services.AddScoped<IModuleDocumentStore, PostgresModuleDocumentStore>();
        }
        else throw new InvalidOperationException("Database:Provider debe ser InMemory o Postgres.");
        return services;
    }
}
