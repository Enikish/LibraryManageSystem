using LibraryManageSystem.api.Dtos;
namespace LibraryManageSystem.api.Application.Interfaces;


public interface IBorrowService
{
    Task BorrowAsync(long userId, long bookCopyId);

    Task ReturnAsync(long userId, long bookCopyId);

    Task<List<BorrowDto>> GetMyBorrowRecordsAsync(long userId);
}