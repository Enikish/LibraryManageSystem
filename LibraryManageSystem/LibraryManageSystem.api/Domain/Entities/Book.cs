using LibraryManageSystem.api.Domain.Common;

namespace LibraryManageSystem.api.Domain.Entities;



public class Book : BaseEntity
{
    public required string Isbn { get; set; }

    public required string Title { get; set; }

    public long? CategoryId { get; set; } 

    public BookCategory? Category { get; set; }

    public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
}