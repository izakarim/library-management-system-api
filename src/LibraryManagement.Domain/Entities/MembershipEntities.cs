using LibraryManagement.Domain.Common;
using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Domain.Entities;

public sealed class BorrowingPolicy : Entity
{
    private BorrowingPolicy() { }
    public BorrowingPolicy(
        Guid id, string name, int maximumLoanItems, int loanDurationDays,
        int maximumRenewal, int reservationExpiryDays, int gracePeriodDays,
        decimal finePerDay, decimal maximumFine, bool allowReservation, bool allowRenewal)
    {
        Id = id;
        (Name, MaximumLoanItems, LoanDurationDays, MaximumRenewal,
            ReservationExpiryDays, GracePeriodDays, FinePerDay, MaximumFine,
            AllowReservation, AllowRenewal, IsActive) =
            (name, maximumLoanItems, loanDurationDays, maximumRenewal,
                reservationExpiryDays, gracePeriodDays, finePerDay, maximumFine,
                allowReservation, allowRenewal, true);
    }
    public string Name { get; private set; } = null!;
    public int MaximumLoanItems { get; private set; }
    public int LoanDurationDays { get; private set; }
    public int MaximumRenewal { get; private set; }
    public int ReservationExpiryDays { get; private set; }
    public int GracePeriodDays { get; private set; }
    public decimal FinePerDay { get; private set; }
    public decimal MaximumFine { get; private set; }
    public bool AllowReservation { get; private set; }
    public bool AllowRenewal { get; private set; }
    public bool IsActive { get; private set; }
    public ICollection<MembershipType> MembershipTypes { get; private set; } = [];
}

public sealed class MembershipType : Entity
{
    private MembershipType() { }
    public MembershipType(Guid id, string name, string? description, Guid borrowingPolicyId) =>
        (Id, Name, Description, BorrowingPolicyId, IsActive) =
        (id, name, description, borrowingPolicyId, true);
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public Guid BorrowingPolicyId { get; private set; }
    public BorrowingPolicy BorrowingPolicy { get; private set; } = null!;
    public bool IsActive { get; private set; }
    public ICollection<Member> Members { get; private set; } = [];
}

public sealed class Member : AuditableEntity
{
    private Member() { }
    public Member(
        Guid membershipTypeId, string memberNo, string firstName, string lastName,
        string email, string? phone, string? address, DateOnly joinedDate,
        DateOnly expiredDate, DateTimeOffset now)
        : base(Guid.NewGuid(), now)
    {
        MembershipTypeId = membershipTypeId;
        MemberNo = memberNo;
        Update(firstName, lastName, email, phone, address, expiredDate, now);
        JoinedDate = joinedDate;
        Status = MemberStatus.Active;
    }
    public Guid MembershipTypeId { get; private set; }
    public MembershipType MembershipType { get; private set; } = null!;
    public string MemberNo { get; private set; } = null!;
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string? Phone { get; private set; }
    public string? Address { get; private set; }
    public DateOnly JoinedDate { get; private set; }
    public DateOnly ExpiredDate { get; private set; }
    public MemberStatus Status { get; private set; }
    public ICollection<Loan> Loans { get; private set; } = [];
    public ICollection<Reservation> Reservations { get; private set; } = [];
    public ICollection<Charge> Charges { get; private set; } = [];

    public void Update(
        string firstName, string lastName, string email, string? phone,
        string? address, DateOnly expiredDate, DateTimeOffset now)
    {
        (FirstName, LastName, Email, Phone, Address, ExpiredDate) =
            (firstName, lastName, email, phone, address, expiredDate);
        Touch(now);
    }
    public void SetMembershipType(Guid membershipTypeId, DateTimeOffset now)
    {
        MembershipTypeId = membershipTypeId;
        Touch(now);
    }
    public void Deactivate(DateTimeOffset now) { Status = MemberStatus.Expired; Touch(now); }
    public bool CanBorrow(DateOnly today) => Status == MemberStatus.Active && ExpiredDate >= today;
}
