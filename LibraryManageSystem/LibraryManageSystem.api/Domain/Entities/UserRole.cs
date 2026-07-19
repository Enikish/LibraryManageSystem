using LibraryManageSystem.api.Domain.Common;

namespace LibraryManageSystem.api.Domain.Entities;

public class UserRole : BaseEntity
{
    public required string Name { get; set; }
    public required string Code { get; set; }
    public string? Description { get; set; }
}