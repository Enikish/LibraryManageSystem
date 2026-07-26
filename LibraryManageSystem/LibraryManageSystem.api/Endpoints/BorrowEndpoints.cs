using LibraryManageSystem.api.Application.Interfaces;
using LibraryManageSystem.api.Dtos;

namespace LibraryManageSystem.api.Endpoints;

public static class BorrowEndpoints
{
    private static long GetUserId(HttpContext ctx) =>
        long.Parse(ctx.User.FindFirst("uid")!.Value);

    public static void MapBorrowEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/borrow").WithParameterValidation();

        group.MapPost("/{bookCopyId:long}", async (long bookCopyId, IBorrowService service, HttpContext ctx) =>
        {
            var userId = GetUserId(ctx);
            var result = await service.BorrowAsync(userId, bookCopyId);
            return Results.Ok(result);
        });

        group.MapPost("/return", async (string bookTitle, IBorrowService service, HttpContext ctx) =>
        {
            var userId = GetUserId(ctx);
            var result = await service.ReturnByTitleAsync(userId, bookTitle);
            return Results.Ok(result);
        });

        group.MapPost("/return/{recordId:long}", async (long recordId, IBorrowService service, HttpContext ctx) =>
        {
            var userId = GetUserId(ctx);
            var result = await service.ReturnByIdAsync(userId, recordId);
            return Results.Ok(result);
        });

        group.MapGet("/my", async (IBorrowService service, HttpContext ctx) =>
        {
            var userId = GetUserId(ctx);
            var records = await service.GetMyBorrowRecordsAsync(userId);
            return Results.Ok(records);
        });
    }
}
