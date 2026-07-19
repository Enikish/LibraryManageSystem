using LibraryManageSystem.api.Endpoints;
using LibraryManageSystem.api.Infrastructure;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
app.MapBooksEndpoints();

app.Run();
