using LibraryManageSystem.api.Dtos;

namespace LibraryManageSystem.api.Endpoints;

public static class BooksEndpoints
{
    const string GetBookByIdRouteName = "GetBookById";

    private static readonly List<BookDto> books = [
        new (1, "百年孤独", 50M, "加西亚", new DateOnly(2026, 7, 1)),
        new (2, "活着", 30M, "余华", new DateOnly(2026, 6, 1)),
        new (3, "平凡的世界", 40M, "路遥", new DateOnly(2026, 5, 1))
    ];

    public static void MapBooksEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/books");

        // GET
        group.MapGet("/", () => books);

        group.MapGet("/{id}", (int id) =>
        {
            var book = books.Find(book => book.Id == id);
            return book is not null ? Results.Ok(book) : Results.NotFound();
        }).WithName(GetBookByIdRouteName);

        // POST
        group.MapPost("/", (CreateBookDto newBook) =>
        {

            BookDto book = new(
                books.Count + 1,
                newBook.Name,
                newBook.Price,
                newBook.Author,
                DateOnly.FromDateTime(DateTime.Now)
            );

            books.Add(book);

            return Results.CreatedAtRoute(GetBookByIdRouteName, new { id = book.Id }, book);
        });

        // PUT
        group.MapPut("/{id}", (int id, UpdateBookDto updatedBook) =>
        {
            var index = books.FindIndex(book => book.Id == id);

            if (index == -1)
            {
                return Results.NotFound();
            }

            books[index] = new BookDto(
                id,
                updatedBook.Name,
                updatedBook.Price,
                updatedBook.Author,
                DateOnly.FromDateTime(DateTime.Now)
            );

            return Results.NoContent();
        });

        // DELETE
        group.MapDelete("/{id}", (int id) =>
        {
            books.RemoveAll(book => book.Id == id);
            return Results.NoContent();
        });
    }
}