using System.Text;
using LibraryManageSystem.api.Endpoints;
using LibraryManageSystem.api.Infrastructure;
using LibraryManageSystem.api.Infrastructure.Data;
using LibraryManageSystem.api.Application.Interfaces;
using LibraryManageSystem.api.Application.Services;
using LibraryManageSystem.api.Application.Filters;
using LibraryManageSystem.api.Domain.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddIdentityCore<User>()
    .AddEntityFrameworkStores<LibraryDbContext>()
    .AddDefaultTokenProviders();

var jwtSection = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!))
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.AddScoped<IBorrowService, BorrowService>();
builder.Services.AddScoped<UserStatusFilter>();

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    await DbSeeder.SeedAsync(scope.ServiceProvider);
}

app.MapAuthEndpoints();

var authGroup = app.MapGroup("").RequireAuthorization();
authGroup.MapDashboardEndpoints();
authGroup.MapBooksEndpoints();
authGroup.MapBorrowEndpoints();

app.Run();
