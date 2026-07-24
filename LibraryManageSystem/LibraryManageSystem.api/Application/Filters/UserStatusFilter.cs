using LibraryManageSystem.api.Infrastructure.Data;
using LibraryManageSystem.api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LibraryManageSystem.api.Application.Filters;
public class UserStatusFilter : IEndpointFilter
{
    private readonly LibraryDbContext _db;

    public UserStatusFilter(LibraryDbContext db)
    {
        _db = db;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var userId = context.HttpContext.User.FindFirst("uid")?.Value;

        if(userId == null)
        {
            return Results.Unauthorized();
        }

        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == long.Parse(userId));

        if(user == null)
        {
            return Results.NotFound();
        }

        if(user.Status != UserStatus.Active)
        {
            return Results.BadRequest("用户状态不可用");
        }

        return await next(context);
    }
}