using LibraryManageSystem.api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManageSystem.api.Infrastructure;

public static class DataExtensions
{
    public static async Task MigrateDbAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
        await dbContext.Database.MigrateAsync();
    }
}