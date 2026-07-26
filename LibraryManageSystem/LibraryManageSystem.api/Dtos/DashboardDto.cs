namespace LibraryManageSystem.api.Dtos;

public record DashboardDto(
    int BorrowingCount,
    int OverdueCount,
    int AvailableCopyCount
);
