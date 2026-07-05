using LibraryManagement.Domain.Common;

namespace LibraryManagement.Domain.Entities;

public sealed class LoanStatus : Entity
{
    private LoanStatus() { }
    public LoanStatus(Guid id, string code, string name) =>
        (Id, Code, Name, IsActive) = (id, code, name, true);
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public bool IsActive { get; private set; }
}

public sealed class Loan : Entity
{
    private Loan() { }
    public Loan(
        Guid inventoryItemId, Guid memberId, DateTimeOffset borrowedDate,
        DateTimeOffset dueDate, Guid loanStatusId, string? remarks)
    {
        Id = Guid.NewGuid();
        (InventoryItemId, MemberId, BorrowedDate, DueDate, LoanStatusId, Remarks, CreatedAt) =
            (inventoryItemId, memberId, borrowedDate, dueDate, loanStatusId, remarks, borrowedDate);
    }

    public static Loan Borrow(
        Guid inventoryItemId, Guid memberId, DateTimeOffset borrowedDate,
        int loanDurationDays, Guid activeStatusId, string? remarks) =>
        new(inventoryItemId, memberId, borrowedDate,
            borrowedDate.AddDays(loanDurationDays), activeStatusId, remarks);
    public Guid InventoryItemId { get; private set; }
    public InventoryItem InventoryItem { get; private set; } = null!;
    public Guid MemberId { get; private set; }
    public Member Member { get; private set; } = null!;
    public DateTimeOffset BorrowedDate { get; private set; }
    public DateTimeOffset DueDate { get; private set; }
    public DateTimeOffset? ReturnedDate { get; private set; }
    public Guid LoanStatusId { get; private set; }
    public LoanStatus LoanStatus { get; private set; } = null!;
    public string? Remarks { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public ICollection<LoanRenewal> Renewals { get; private set; } = [];

    public void Return(Guid returnedStatusId, DateTimeOffset now, string? remarks)
    {
        if (ReturnedDate.HasValue)
            throw new BusinessRuleException("This loan has already been returned.");
        ReturnedDate = now;
        LoanStatusId = returnedStatusId;
        Remarks = remarks ?? Remarks;
    }

    public void MarkLost(Guid lostStatusId, DateTimeOffset now, string? remarks)
    {
        if (ReturnedDate.HasValue)
            throw new BusinessRuleException("A returned loan cannot be marked as lost.");
        ReturnedDate = now;
        LoanStatusId = lostStatusId;
        Remarks = remarks ?? Remarks;
    }

    public LoanRenewal Renew(int maximumRenewal, int loanDurationDays, Guid activeStatusId, string renewedBy, DateTimeOffset now)
    {
        if (ReturnedDate.HasValue || LoanStatusId != activeStatusId)
            throw new BusinessRuleException("Only an active loan can be renewed.");
        if (Renewals.Count >= maximumRenewal)
            throw new BusinessRuleException("Maximum renewal count has been reached.");

        var renewal = new LoanRenewal(Id, Renewals.Count + 1, DueDate,
            DueDate.AddDays(loanDurationDays), renewedBy, now);
        DueDate = renewal.NewDueDate;
        Renewals.Add(renewal);
        return renewal;
    }
}

public sealed class LoanRenewal : Entity
{
    private LoanRenewal() { }
    public LoanRenewal(
        Guid loanId, int renewalNo, DateTimeOffset oldDueDate,
        DateTimeOffset newDueDate, string renewedBy, DateTimeOffset renewedAt)
    {
        Id = Guid.NewGuid();
        (LoanId, RenewalNo, OldDueDate, NewDueDate, RenewedBy, RenewedAt) =
            (loanId, renewalNo, oldDueDate, newDueDate, renewedBy, renewedAt);
    }
    public Guid LoanId { get; private set; }
    public Loan Loan { get; private set; } = null!;
    public int RenewalNo { get; private set; }
    public DateTimeOffset OldDueDate { get; private set; }
    public DateTimeOffset NewDueDate { get; private set; }
    public string RenewedBy { get; private set; } = null!;
    public DateTimeOffset RenewedAt { get; private set; }
}

public sealed class ReservationStatus : Entity
{
    private ReservationStatus() { }
    public ReservationStatus(Guid id, string code, string name) =>
        (Id, Code, Name, IsActive) = (id, code, name, true);
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public bool IsActive { get; private set; }
}

public sealed class Reservation : Entity
{
    private Reservation() { }
    public Reservation(
        Guid catalogItemId, Guid memberId, int queueNumber,
        DateTimeOffset reservedDate, DateTimeOffset expiryDate,
        Guid reservationStatusId, string? remarks)
    {
        Id = Guid.NewGuid();
        (CatalogItemId, MemberId, QueueNumber, ReservedDate, ExpiryDate,
            ReservationStatusId, Remarks) =
            (catalogItemId, memberId, queueNumber, reservedDate, expiryDate,
                reservationStatusId, remarks);
    }
    public Guid CatalogItemId { get; private set; }
    public CatalogItem CatalogItem { get; private set; } = null!;
    public Guid MemberId { get; private set; }
    public Member Member { get; private set; } = null!;
    public int QueueNumber { get; private set; }
    public DateTimeOffset ReservedDate { get; private set; }
    public DateTimeOffset ExpiryDate { get; private set; }
    public Guid ReservationStatusId { get; private set; }
    public ReservationStatus ReservationStatus { get; private set; } = null!;
    public string? Remarks { get; private set; }

    public void Cancel(Guid cancelledStatusId)
    {
        ReservationStatusId = cancelledStatusId;
    }
}
