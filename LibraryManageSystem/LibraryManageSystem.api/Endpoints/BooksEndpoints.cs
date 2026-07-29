using LibraryManageSystem.api.Dtos;
using LibraryManageSystem.api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using LibraryManageSystem.api.Infrastructure.Data;

namespace LibraryManageSystem.api.Endpoints;

public static class BooksEndpoints
{
    const string GetBookByIdRouteName = "GetBookById";

    public static void MapBooksEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/books").WithParameterValidation();

        // GET — 图书列表（支持搜索筛选 + 分页）
        group.MapGet("/", async (
            string? title,
            string? isbn,
            long? categoryId,
            LibraryDbContext db,
            int page = 1,
            int pageSize = 40) =>
        {
            var query = db.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(b => b.Title.Contains(title));

            if (!string.IsNullOrWhiteSpace(isbn))
                query = query.Where(b => b.Isbn.Contains(isbn));

            if (categoryId.HasValue)
                query = query.Where(b => b.CategoryId == categoryId.Value);

            var totalCount = await query.CountAsync();

            var books = await query
                .Include(b => b.Category)
                .OrderBy(b => b.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BookDto(
                    b.Id,
                    b.Title,
                    b.Isbn,
                    b.CategoryId,
                    b.Category != null ? b.Category.Name : null
                ))
                .ToListAsync();

            return Results.Ok(new PagedResultDto<BookDto>(books, page, pageSize, totalCount));
        });

        // GET — 图书详情（含副本列表）
        group.MapGet("/{id:long}", async (long id, LibraryDbContext db) =>
        {
            var book = await db.Books
                .Include(b => b.Category)
                .Include(b => b.Copies)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book is null)
                return Results.NotFound();

            return Results.Ok(new BookDetailDto(
                book.Id,
                book.Title,
                book.Isbn,
                book.CategoryId,
                book.Category?.Name,
                book.Copies.Select(c => new BookCopyDto(
                    c.Id,
                    c.Barcode,
                    c.SerialNumber,
                    c.Status
                )).ToList()
            ));
        }).WithName(GetBookByIdRouteName);

        // POST
        group.MapPost("/", async (CreateBookDto newBook, LibraryDbContext db) =>
        {
            var book = new Book
            {
                Isbn = newBook.Isbn,
                Title = newBook.Title,
                CategoryId = newBook.CategoryId
            };

            db.Books.Add(book);
            await db.SaveChangesAsync();

            return Results.CreatedAtRoute(GetBookByIdRouteName, new { id = book.Id }, new BookDto(
                book.Id,
                book.Title,
                book.Isbn,
                book.CategoryId,
                null
            ));
        });

        // PUT
        group.MapPut("/{id:long}", async (long id, UpdateBookDto updatedBook, LibraryDbContext db) =>
        {
            var book = await db.Books.FindAsync(id);
            if (book is null)
                return Results.NotFound();

            if (!string.IsNullOrWhiteSpace(updatedBook.Title))
                book.Title = updatedBook.Title;

            await db.SaveChangesAsync();

            return Results.NoContent();
        });

        // DELETE
        group.MapDelete("/{id:long}", async (long id, LibraryDbContext db) =>
        {
            var book = await db.Books.FindAsync(id);
            if (book is null)
                return Results.NotFound();

            db.Books.Remove(book);
            await db.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}