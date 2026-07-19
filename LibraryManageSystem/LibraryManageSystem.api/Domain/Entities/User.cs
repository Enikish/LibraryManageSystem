using LibraryManageSystem.api.Domain.Common;
using LibraryManageSystem.api.Domain.Enums;

namespace LibraryManageSystem.api.Domain.Entities;


public class User: ApplicationUserBase
{
    public UserStatus Status { get; set; }
    public UserProfile? Profile { get; set; }
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>(); 
}