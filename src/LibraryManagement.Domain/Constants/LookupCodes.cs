namespace LibraryManagement.Domain.Constants;

public static class InventoryStatusCodes
{
    public const string Available = "AVAILABLE";
    public const string Borrowed = "BORROWED";
    public const string Reserved = "RESERVED";
    public const string Lost = "LOST";
    public const string Damaged = "DAMAGED";
    public const string UnderRepair = "UNDER_REPAIR";
    public const string Disposed = "DISPOSED";
}

public static class LoanStatusCodes
{
    public const string Active = "ACTIVE";
    public const string Returned = "RETURNED";
    public const string Overdue = "OVERDUE";
    public const string Lost = "LOST";
    public const string Cancelled = "CANCELLED";
}

public static class ReservationStatusCodes
{
    public const string Waiting = "WAITING";
    public const string ReadyForPickup = "READY_FOR_PICKUP";
    public const string Fulfilled = "FULFILLED";
    public const string Cancelled = "CANCELLED";
    public const string Expired = "EXPIRED";
}
