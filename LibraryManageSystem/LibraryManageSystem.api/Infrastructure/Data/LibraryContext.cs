using LibraryManageSystem.api.Domain.Common;
using LibraryManageSystem.api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManageSystem.api.Infrastructure.Data;


public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
        
    }

    public DbSet<User> Users { get; set; }

    public DbSet<UserRole> UserRoles { get; set; }

    public DbSet<UserProfile> UserProfiles { get; set; }

    public DbSet<BorrowRecord> BorrowRecords { get; set; }

    public DbSet<Book> Books { get; set; }

    public DbSet<BookCopy> BookCopies { get; set; }

    public DbSet<BookCategory> BookCategories { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        var entity = builder.Entity<Book>();

        entity.ToTable("Books");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Isbn).HasMaxLength(20).IsRequired();

        entity.Property(x => x.Title).HasMaxLength(200).IsRequired();

        entity.HasIndex(x => x.Isbn).IsUnique();

        entity.HasOne(x => x.Category)
            .WithMany(x => x.Books)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        ConfigureBookCopy(builder);

        ConfigureBookCategory(builder);
    }

    private void ConfigureBookCopy(ModelBuilder builder)
    {
        var entity = builder.Entity<BookCopy>();

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Barcode)
            .HasMaxLength(50)
            .IsRequired();

        entity.Property(x => x.SerialNumber)
            .HasMaxLength(50)
            .IsRequired();
        
        entity.Property(x => x.Status)
            .HasConversion<int>();

        entity.HasIndex(x => x.SerialNumber)
            .IsUnique();

        entity.HasOne(x => x.Book)
            .WithMany(x => x.Copies)
            .HasForeignKey(x => x.BookId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private void ConfigureBookCategory(ModelBuilder builder)
    {
        var entity = builder.Entity<BookCategory>();

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

        entity.HasOne(x => x.Parent)
            .WithMany(x => x.Children)
            .HasForeignKey(x => x.ParentId);
    }

    public override int SaveChanges()
    {
        var entities = ChangeTracker.Entries<BaseEntity>();

        foreach(var entry in entities)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreateDate = DateTime.Now;

                entry.Entity.UpdateDate = DateTime.Now;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdateDate = DateTime.Now;
            }
        }

        return base.SaveChanges();
    }
}