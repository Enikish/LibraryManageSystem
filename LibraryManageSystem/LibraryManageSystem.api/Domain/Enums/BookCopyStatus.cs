namespace LibraryManageSystem.api.Domain.Enums;

public enum BookCopyStatus
{
    Available = 1,
    Borrowed = 2,
    Damaged = 3,
    Lost = 4, 
    Repairing = 5,
    Sold = 6
}

public enum UserStatus
{
    Active = 1,
    Disabled = 2,
    Locked = 3,
    Deleted = 4,
}

public enum Gender
{
    Male = 0,
    Female = 1,
}

public enum BorrowStatus
{
    Borrowing = 1,
    Returned = 2,
    Overdue = 3
}