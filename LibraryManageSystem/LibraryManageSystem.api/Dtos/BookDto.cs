namespace LibraryManageSystem.api.Dtos;


public record BookDto(
    int Id,
    string Name,
    decimal Price,
    string Author,
    DateOnly BorrowDate
    );