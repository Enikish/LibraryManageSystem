using LibraryManageSystem.api.Application.Interfaces;
using LibraryManageSystem.api.Infrastructure.Data;
using LibraryManageSystem.api.Dtos;
using Microsoft.EntityFrameworkCore;


namespace LibraryManageSystem.api.Application.Services;

public class BorrowService : IBorrowService
{
    private readonly LibraryDbContext _db;

    public BorrowService(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task BorrowAsync(long userId, long bookCopyId)
    {
        
    }

    public async Task ReturnAsync(long userId, long bookCopyId)
    {
        
    }

    public async Task<List<BorrowDto>> GetMyBorrowRecordsAsync(long userId)
    {
        return await _db.BorrowRecords.Where(x => x.UserId == userId).Select( x => new BorrowDto
        {
           Id = x.Id,
           UserId = x.UserId,
           BookId = x.BookCopy!.BookId,
           BookTitle = x.BookCopy.Book.Title,
           Isbn = x.BookCopy.Book.Isbn,
           SerialNumber = x.BookCopy.SerialNumber,
           BorrowTime = x.BorrowTime,
           DueTime = x.DueTime,
           ReturnTime = x.ReturnTime,
           Status = x.Status 
        }).ToListAsync();
    }
}