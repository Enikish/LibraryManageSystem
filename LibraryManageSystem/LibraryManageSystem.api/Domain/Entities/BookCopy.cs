using LibraryManageSystem.api.Domain.Common;
using LibraryManageSystem.api.Domain.Enums;

namespace LibraryManageSystem.api.Domain.Entities;


public class BookCopy : BaseEntity
{
    public long BookId { get; set; }

    public required string Barcode { get; set; }

    public required string SerialNumber { get; set; }

    public BookCopyStatus Status { get; set; }

    public required Book Book { get; set; }
}