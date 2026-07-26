using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LibraryManageSystem.api.Domain.Entities;
using LibraryManageSystem.api.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace LibraryManageSystem.api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth");

        group.MapPost("/login", async (LoginRequest request, UserManager<User> userManager, IConfiguration config) =>
        {
            var user = await userManager.FindByNameAsync(request.UserName);
            if (user is null)
                return Results.Unauthorized();

            var passwordValid = await userManager.CheckPasswordAsync(user, request.Password);
            if (!passwordValid)
                return Results.Unauthorized();

            var token = GenerateJwtToken(user, config);
            return Results.Ok(token);
        });

        group.MapPost("/register", async (RegisterRequest request, UserManager<User> userManager) =>
        {
            var user = new User
            {
                UserName = request.UserName,
                Status = Domain.Enums.UserStatus.Active,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Results.BadRequest(new { error = errors });
            }

            return Results.Ok(new { userId = user.Id, userName = user.UserName });
        });
    }

    private static LoginResponse GenerateJwtToken(User user, IConfiguration config)
    {
        var jwtSection = config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expireMinutes = int.Parse(jwtSection["ExpireMinutes"] ?? "120");
        var expiresAt = DateTime.UtcNow.AddMinutes(expireMinutes);

        var claims = new[]
        {
            new Claim("uid", user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName ?? ""),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        return new LoginResponse(
            Token: new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt: expiresAt,
            UserId: user.Id,
            UserName: user.UserName ?? ""
        );
    }
}
