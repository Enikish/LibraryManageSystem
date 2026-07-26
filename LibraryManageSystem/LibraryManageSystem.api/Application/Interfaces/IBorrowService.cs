using LibraryManageSystem.api.Dtos;
namespace LibraryManageSystem.api.Application.Interfaces;


public interface IBorrowService
{
    Task<BorrowDto> BorrowAsync(long userId, long bookCopyId);

    Task<BorrowDto> ReturnByTitleAsync(long userId, string bookTitle);

    Task<BorrowDto> ReturnByIdAsync(long userId, long recordId);

    Task<List<BorrowDto>> GetMyBorrowRecordsAsync(long userId);
}