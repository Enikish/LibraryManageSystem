using LibraryManageSystem.api.Domain.Entities;
using LibraryManageSystem.api.Domain.Enums;

namespace LibraryManageSystem.api.Dtos;


public record BorrowDto
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long BookId { get; set; }

    public string? BookTitle { get; set; }

    public string? Isbn { get; set; }

    public string? SerialNumber { get; set; }

    public DateTime DueTime { get; set; }

    public DateTime BorrowTime { get; set; }

    public DateTime? ReturnTime { get; set; }

    public BorrowStatus Status { get; set; }

}