using LibraryManageSystem.api.Domain.Common;
using LibraryManageSystem.api.Domain.Enums;
namespace LibraryManageSystem.api.Domain.Entities;


public class UserProfile : BaseEntity
{
    public required long UserId { get; set; }
    public string? RealName { get; set; }
    public Gender Gender { get; set; }
    public string? Address { get; set; }
    public string? Department { get; set; }
    public string? AvatarUrl { get; set; } 
}