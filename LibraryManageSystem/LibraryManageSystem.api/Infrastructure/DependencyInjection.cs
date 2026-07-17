using Microsoft.EntityFrameworkCore;
using LibraryManageSystem.api.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

namespace LibraryManageSystem.api.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connString = configuration.GetConnectionString("Default");

        services.AddDbContext<LibraryDbContext>(options =>
        {
            options.UseMySql(connString, ServerVersion.AutoDetect(connString));
        });
        return services;
    }
}