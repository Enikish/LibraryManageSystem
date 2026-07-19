using LibraryManageSystem.api.Endpoints;
using LibraryManageSystem.api.Infrastructure;


var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();
app.MapBooksEndpoints();

app.Run();
