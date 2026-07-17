using LibraryManageSystem.api.Dtos;
using Microsoft.EntityFrameworkCore;
using LibraryManageSystem.api.Infrastructure.Data;

namespace LibraryManageSystem.api.Endpoints;

public static class BooksEndpoints
{
    const string GetBookByIdRouteName = "GetBookById";

    public static void MapBooksEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/books").WithParameterValidation();

        // GET
        group.MapGet("/", async (LibraryDbContext dbContext) =>
        {
            var books = await dbContext.Books.ToListAsync();
            return Results.Ok(books);
        });

        group.MapGet("/{id}", (int id, LibraryDbContext dbContext) =>
        {
            return Results.NotFound();
        }).WithName(GetBookByIdRouteName);

        // POST
        group.MapPost("/", (CreateBookDto newBook, LibraryDbContext dbContext) =>
        {

            return Results.CreatedAtRoute();
        });

        // PUT
        group.MapPut("/{id}", (int id, UpdateBookDto updatedBook) =>
        {
            return Results.NoContent();
        });

        // DELETE
        group.MapDelete("/{id}", (int id) =>
        {
            return Results.NoContent();
        });
    }
}