using LibraryManageSystem.api.Application.Interfaces;
using LibraryManageSystem.api.Dtos;

namespace LibraryManageSystem.api.Endpoints;

public static class BorrowEndpoints
{
    public static void MapBorrowEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/borrow").WithParameterValidation();

        group.MapPost("/{bookCopyId}", async (long bookCopyId, IBorrowService borrowService, HttpContext httpContext) =>
        {
            var userIdClaim = httpContext.User.FindFirst("uid")?.Value;
            if (userIdClaim is null)
                return Results.Unauthorized();

            var userId = long.Parse(userIdClaim);
            await borrowService.BorrowAsync(userId, bookCopyId);
            return Results.Ok();
        });

        group.MapPost("/return/{bookCopyId}", async (long bookCopyId, IBorrowService borrowService, HttpContext httpContext) =>
        {
            var userIdClaim = httpContext.User.FindFirst("uid")?.Value;
            if (userIdClaim is null)
                return Results.Unauthorized();

            var userId = long.Parse(userIdClaim);
            await borrowService.ReturnAsync(userId, bookCopyId);
            return Results.Ok();
        });

        group.MapGet("/my", async (IBorrowService borrowService, HttpContext httpContext) =>
        {
            var userIdClaim = httpContext.User.FindFirst("uid")?.Value;
            if (userIdClaim is null)
                return Results.Unauthorized();

            var userId = long.Parse(userIdClaim);
            var records = await borrowService.GetMyBorrowRecordsAsync(userId);
            return Results.Ok(records);
        });
    }
}
