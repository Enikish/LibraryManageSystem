namespace LibraryManageSystem.stress;

public record StressUser(long UserId, string UserName, string Password, string? Token = null);
