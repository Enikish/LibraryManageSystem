namespace LibraryManageSystem.api.Dtos;


public record BookDto(
    long Id,
    string Title,
    string Isbn,
    long? CategoryId,
    string? CategoryName
);