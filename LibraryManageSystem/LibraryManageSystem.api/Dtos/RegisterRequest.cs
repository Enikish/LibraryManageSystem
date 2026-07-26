using System.ComponentModel.DataAnnotations;

namespace LibraryManageSystem.api.Dtos;

public record RegisterRequest(
    [Required][StringLength(50)] string UserName,
    [Required][StringLength(100)] string Password
);
