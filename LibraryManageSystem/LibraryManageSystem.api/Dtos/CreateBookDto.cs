using System.ComponentModel.DataAnnotations;

namespace LibraryManageSystem.api.Dtos;

public record CreateBookDto(
    [Required][StringLength(50)] string Name,
    string Author,
    [Range(1, 100)]decimal? Price
);