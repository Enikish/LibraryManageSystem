using LibraryManageSystem.api.Domain.Common;
using LibraryManageSystem.api.Domain.Enums;
namespace LibraryManageSystem.api.Domain.Entities;

public class BorrowRecord : BaseEntity
{
    public long BookCopyId { get; set; }
    public DateTime BorrowTime { get; set; }
    public DateTime DueTime { get; set; }
    public DateTime? ReturnTime { get; set; }
    public BorrowStatus Status { get; set; }    
    public User? user { get; set; }
    public BookCopy? BookCopy { get; set; }
}
