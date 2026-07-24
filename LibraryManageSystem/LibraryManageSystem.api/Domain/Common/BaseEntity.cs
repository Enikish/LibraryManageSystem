namespace LibraryManageSystem.api.Domain.Common;

public abstract class BaseEntity
{
    public long Id { get; set; }

    public DateTime CreateDate { get; set; } = DateTime.Now;

    public DateTime UpdateDate { get; set; } = DateTime.Now;
}
