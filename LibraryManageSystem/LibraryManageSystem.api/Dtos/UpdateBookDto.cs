namespace LibraryManageSystem.api.Dtos;

public record UpdateBookDto(
    string? Title,
    decimal? Price,
    string? Author
);