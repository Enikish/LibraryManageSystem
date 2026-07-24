using LibraryManageSystem.api.Domain.Entities;
using LibraryManageSystem.api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LibraryManageSystem.api.Infrastructure.Data;


public static class DbSeeder
{
    public static async Task SeedAsync(LibraryDbContext context)
    {
        await context.Database.MigrateAsync();

        if(await context.Books.AnyAsync())
        {
            return;
        }

        await SeedCategories(context);

        await SeedBooks(context);

        await SeedBookCopies(context);
    }

    private static async Task SeedCategories(LibraryDbContext context)
    {
        var categories = new List<BookCategory>
        {
            new()
            {
                Name = "计算机科学",
            },

            new()
            {
                Name = "文学"
            },

            new()
            {
                Name = "历史"
            },

            new()
            {
                Name = "经济"
            }
        };

        await context.BookCategories.AddRangeAsync(categories);

        await context.SaveChangesAsync();
    }

    private static async Task SeedBooks(LibraryDbContext context)
    {
        var categories = await context.BookCategories.ToListAsync();

        var books = new List<Book>();

        for(int i = 1; i <= 10000; i++)
        {
            books.Add(new Book
            {
               Isbn = $"978-{i:D10}",

               Title = $"测试图书{i}",

               CategoryId = categories[i % categories.Count].Id 
            });
        }

        await context.Books.AddRangeAsync(books);

        await context.SaveChangesAsync();
    }

    private static async Task SeedBookCopies(LibraryDbContext context)
    {
        var books = await context.Books.ToListAsync();

        var copies = new List<BookCopy>();

        foreach(var book in books)
        {
            for(int i = 1; i <= 5; i++)
            {
                copies.Add(new BookCopy
                {
                    BookId = book.Id,

                    Barcode = $"{book.Id:D6}-{i:D3}",
                    SerialNumber = Guid.NewGuid().ToString(),
                    Status = BookCopyStatus.Available,
                    Book = book
                });
            }
        }

        await context.BookCopies.AddRangeAsync(copies);

        await context.SaveChangesAsync();
    }
}