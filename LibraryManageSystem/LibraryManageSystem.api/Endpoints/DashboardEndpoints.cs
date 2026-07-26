using LibraryManageSystem.api.Domain.Enums;
using LibraryManageSystem.api.Dtos;
using LibraryManageSystem.api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManageSystem.api.Endpoints;

public static class DashboardEndpoints
{
    public static void MapDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/dashboard", async (HttpContext httpContext, LibraryDbContext db) =>
        {
            var userIdClaim = httpContext.User.FindFirst("uid")?.Value;
            if (userIdClaim is null)
                return Results.Unauthorized();

            var userId = long.Parse(userIdClaim);

            var borrowingCount = await db.BorrowRecords
                .CountAsync(r => r.UserId == userId && r.Status == BorrowStatus.Borrowing);

            var overdueCount = await db.BorrowRecords
                .CountAsync(r => r.UserId == userId && r.Status == BorrowStatus.Overdue);

            var availableCopyCount = await db.BookCopies
                .CountAsync(c => c.Status == BookCopyStatus.Available);

            return Results.Ok(new DashboardDto(borrowingCount, overdueCount, availableCopyCount));
        });
    }
}
