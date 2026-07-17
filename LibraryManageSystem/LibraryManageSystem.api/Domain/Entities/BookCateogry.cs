using LibraryManageSystem.api.Domain.Common;

namespace LibraryManageSystem.api.Domain.Entities;


public class BookCategory : BaseEntity
{
    public long? ParentId { get; set; }

    public BookCategory? Parent;

    public required string Name { get; set; }

    public string? Code { get; set; }

    public string? Description { get; set; }

    public int status { get; set; }

    public ICollection<BookCategory> Children { get; set; } = new List<BookCategory>();

    public ICollection<Book> Books { get; set; } = new List<Book>();
}