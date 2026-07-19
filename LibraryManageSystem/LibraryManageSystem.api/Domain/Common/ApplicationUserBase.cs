using Microsoft.AspNetCore.Identity;

namespace LibraryManageSystem.api.Domain.Common;


public abstract class ApplicationUserBase : IdentityUser<long>
{   
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}