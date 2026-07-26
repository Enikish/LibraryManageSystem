namespace LibraryManageSystem.api.Dtos;

public record BookDetailDto(
    long Id,
    string Title,
    string Isbn,
    long? CategoryId,
    string? CategoryName,
    List<BookCopyDto> Copies
);
