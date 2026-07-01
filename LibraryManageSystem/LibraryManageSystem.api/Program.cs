using LibraryManageSystem.api.Dtos;
using LibraryManageSystem.api.Endpoints;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

var app = builder.Build();

app.MapBooksEndpoints();
app.Run();
