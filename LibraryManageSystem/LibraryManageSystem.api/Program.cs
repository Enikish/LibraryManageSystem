using LibraryManageSystem.api.Dtos;
using LibraryManageSystem.api.Endpoints;


var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapBooksEndpoints();
app.Run();
