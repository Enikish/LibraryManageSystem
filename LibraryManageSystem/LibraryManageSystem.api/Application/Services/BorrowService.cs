using LibraryManageSystem.api.Application.Interfaces;
using LibraryManageSystem.api.Infrastructure.Data;
using LibraryManageSystem.api.Dtos;
using LibraryManageSystem.api.Domain.Entities;
using LibraryManageSystem.api.Domain.Enums;
using Microsoft.EntityFrameworkCore;


namespace LibraryManageSystem.api.Application.Services;

public class BorrowService : IBorrowService
{
    private readonly LibraryDbContext _db;

    public BorrowService(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task<BorrowDto> BorrowAsync(long userId, long bookCopyId)
    {
        var copy = await _db.BookCopies
            .Include(c => c.Book)
            .FirstOrDefaultAsync(c => c.Id == bookCopyId);

        if (copy is null)
            throw new InvalidOperationException("图书副本不存在");

        if (copy.Status != BookCopyStatus.Available)
            throw new InvalidOperationException("该图书副本当前不可借阅");

        copy.Status = BookCopyStatus.Borrowed;

        var record = new BorrowRecord
        {
            UserId = userId,
            BookCopyId = bookCopyId,
            BorrowTime = DateTime.Now,
            DueTime = DateTime.Now.AddDays(14),
            Status = BorrowStatus.Borrowing
        };

        _db.BorrowRecords.Add(record);
        await _db.SaveChangesAsync();

        return new BorrowDto
        {
            Id = record.Id,
            UserId = record.UserId,
            BookId = copy.BookId,
            BookTitle = copy.Book.Title,
            Isbn = copy.Book.Isbn,
            SerialNumber = copy.SerialNumber,
            BorrowTime = record.BorrowTime,
            DueTime = record.DueTime,
            ReturnTime = null,
            Status = record.Status
        };
    }

    public async Task<BorrowDto> ReturnByTitleAsync(long userId, string bookTitle)
    {
        var record = await _db.BorrowRecords
            .Include(r => r.BookCopy)
            .ThenInclude(c => c!.Book)
            .FirstOrDefaultAsync(r =>
                r.UserId == userId &&
                r.BookCopy!.Book.Title.Contains(bookTitle) &&
                r.Status == BorrowStatus.Borrowing);

        if (record is null)
            throw new InvalidOperationException("未找到该用户借阅的匹配图书记录");

        record.Status = BorrowStatus.Returned;
        record.ReturnTime = DateTime.Now;

        record.BookCopy!.Status = BookCopyStatus.Available;

        await _db.SaveChangesAsync();

        return new BorrowDto
        {
            Id = record.Id,
            UserId = record.UserId,
            BookId = record.BookCopy!.BookId,
            BookTitle = record.BookCopy.Book.Title,
            Isbn = record.BookCopy.Book.Isbn,
            SerialNumber = record.BookCopy.SerialNumber,
            BorrowTime = record.BorrowTime,
            DueTime = record.DueTime,
            ReturnTime = record.ReturnTime,
            Status = record.Status
        };
    }

    public async Task<BorrowDto> ReturnByIdAsync(long userId, long recordId)
    {
        var record = await _db.BorrowRecords
            .Include(r => r.BookCopy)
            .ThenInclude(c => c!.Book)
            .FirstOrDefaultAsync(r =>
                r.Id == recordId &&
                r.UserId == userId &&
                r.Status == BorrowStatus.Borrowing);

        if (record is null)
            throw new InvalidOperationException("未找到该借阅记录或已归还");

        record.Status = BorrowStatus.Returned;
        record.ReturnTime = DateTime.Now;

        record.BookCopy!.Status = BookCopyStatus.Available;

        await _db.SaveChangesAsync();

        return new BorrowDto
        {
            Id = record.Id,
            UserId = record.UserId,
            BookId = record.BookCopy!.BookId,
            BookTitle = record.BookCopy.Book.Title,
            Isbn = record.BookCopy.Book.Isbn,
            SerialNumber = record.BookCopy.SerialNumber,
            BorrowTime = record.BorrowTime,
            DueTime = record.DueTime,
            ReturnTime = record.ReturnTime,
            Status = record.Status
        };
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