using LibraryManageSystem.api.Infrastructure.Data;
using LibraryManageSystem.api.Dtos;
using LibraryManageSystem.api.Endpoints;
using Microsoft.EntityFrameworkCore;
using LibraryManageSystem.api.Infrastructure;


var builder = WebApplication.CreateBuilder(args);

<<<<<<< HEAD
=======
builder.Services.AddInfrastructure(builder.Configuration);

>>>>>>> 2aecc13ecd01fe5f3c6ef9a41ac977df5f8e941c
var app = builder.Build();
app.MapBooksEndpoints();

app.Run();
