using System.ComponentModel.DataAnnotations;

namespace LibraryManageSystem.api.Dtos;

public record CreateBookDto(
    [Required][StringLength(20)] string Isbn,
    [Required][StringLength(200)] string Title,
    long? CategoryId,
    string? Author,
    [Range(1, 100)] decimal? Price
);