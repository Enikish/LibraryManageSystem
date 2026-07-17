using LibraryManageSystem.api.Infrastructure.Data;
using LibraryManageSystem.api.Dtos;
using LibraryManageSystem.api.Endpoints;
using Microsoft.EntityFrameworkCore;
using LibraryManageSystem.api.Infrastructure;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
app.MapBooksEndpoints();

app.Run();
