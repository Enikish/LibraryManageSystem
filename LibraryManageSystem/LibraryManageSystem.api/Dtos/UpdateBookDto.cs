namespace LibraryManageSystem.api.Dtos;

public record UpdateBookDto(
    string Name,
    decimal? Price,
    string Author
);