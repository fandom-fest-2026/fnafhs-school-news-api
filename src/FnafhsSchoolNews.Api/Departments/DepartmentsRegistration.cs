using FnafhsSchoolNews.Api.Departments.Application;
using FnafhsSchoolNews.Api.Departments.Domain;
using FnafhsSchoolNews.Api.Departments.Infrastructure;

namespace FnafhsSchoolNews.Api.Departments;

public static class DepartmentsRegistration
{
    public static IServiceCollection AddDepartmentsContext(this IServiceCollection services) => services
        .AddSingleton<IDepartmentCatalog, DepartmentCatalog>().AddScoped<IDepartmentRepository, DepartmentRepository>().AddScoped<DepartmentService>();
}
