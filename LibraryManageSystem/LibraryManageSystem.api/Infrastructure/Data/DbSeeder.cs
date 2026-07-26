using LibraryManageSystem.api.Domain.Entities;
using LibraryManageSystem.api.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LibraryManageSystem.api.Infrastructure.Data;


public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<LibraryDbContext>();
        await context.Database.MigrateAsync();

        await SeedAdminUser(services);

        if (await context.Books.AnyAsync())
        {
            return;
        }

        await SeedCategories(context);

        await SeedBooks(context);

        await SeedBookCopies(context);
    }

    private static async Task SeedAdminUser(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<User>>();
        var context = services.GetRequiredService<LibraryDbContext>();

        if (await context.Users.AnyAsync())
            return;

        var admin = new User
        {
            UserName = "admin",
            Status = UserStatus.Active,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        var result = await userManager.CreateAsync(admin, "Admin@123");

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Failed to create admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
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