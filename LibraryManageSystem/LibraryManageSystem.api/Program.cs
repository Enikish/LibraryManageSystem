using LibraryManageSystem.api.Endpoints;
using LibraryManageSystem.api.Infrastructure;
using LibraryManageSystem.api.Infrastructure.Data;
using LibraryManageSystem.api.Application.Interfaces;
using LibraryManageSystem.api.Application.Services;
using LibraryManageSystem.api.Application.Filters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IBorrowService, BorrowService>();
builder.Services.AddScoped<UserStatusFilter>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    await DbSeeder.SeedAsync(context);
}

app.MapBooksEndpoints();
app.MapBorrowEndpoints();

app.Run();
