namespace LibraryManageSystem.api.Dtos;

public record LoginResponse(
    string Token,
    DateTime ExpiresAt,
    long UserId,
    string UserName
);
