using System.ComponentModel.DataAnnotations;

namespace LibraryManageSystem.api.Dtos;

public record LoginRequest(
    [Required] string UserName,
    [Required] string Password
);
