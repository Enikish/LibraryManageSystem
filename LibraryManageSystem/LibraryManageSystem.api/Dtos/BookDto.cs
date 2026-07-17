namespace LibraryManageSystem.api.Dtos;


public record BookDto(
    int Id,
    string Name,
    string Isbn,
    decimal? Price,
    string Author,
    DateOnly PublishDate
    );