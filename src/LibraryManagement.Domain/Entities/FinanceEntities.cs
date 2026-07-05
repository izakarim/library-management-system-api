using LibraryManagement.Domain.Common;
using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Domain.Entities;

public sealed class Charge : AuditableEntity
{
    private Charge() { }
    public Charge(
        Guid memberId, string referenceType, Guid referenceId,
        ChargeType chargeType, decimal amount, DateTimeOffset now)
        : base(Guid.NewGuid(), now)
    {
        if (amount <= 0) throw new BusinessRuleException("Charge amount must be greater than zero.");
        (MemberId, ReferenceType, ReferenceId, ChargeType, Amount,
            PaidAmount, OutstandingAmount, Status) =
            (memberId, referenceType, referenceId, chargeType, amount,
                0, amount, ChargeStatus.Pending);
    }
    public Guid MemberId { get; private set; }
    public Member Member { get; private set; } = null!;
    public string ReferenceType { get; private set; } = null!;
    public Guid ReferenceId { get; private set; }
    public ChargeType ChargeType { get; private set; }
    public decimal Amount { get; private set; }
    public decimal PaidAmount { get; private set; }
    public decimal OutstandingAmount { get; private set; }
    public ChargeStatus Status { get; private set; }
    public ICollection<Payment> Payments { get; private set; } = [];

    public Payment Pay(decimal amount, PaymentMethod method, string? referenceNo, string paidBy, DateTimeOffset now)
    {
        if (Status == ChargeStatus.Waived || Status == ChargeStatus.Paid)
            throw new BusinessRuleException("This charge cannot accept payments.");
        if (amount <= 0 || amount > OutstandingAmount)
            throw new BusinessRuleException("Payment must be positive and cannot exceed the outstanding amount.");

        var payment = new Payment(Id, amount, method, referenceNo, paidBy, now);
        PaidAmount += amount;
        OutstandingAmount -= amount;
        Status = OutstandingAmount == 0 ? ChargeStatus.Paid : ChargeStatus.PartiallyPaid;
        Payments.Add(payment);
        Touch(now, paidBy);
        return payment;
    }
}

public sealed class Payment : Entity
{
    private Payment() { }
    public Payment(
        Guid chargeId, decimal amount, PaymentMethod paymentMethod,
        string? referenceNo, string paidBy, DateTimeOffset paidAt)
    {
        Id = Guid.NewGuid();
        (ChargeId, Amount, PaymentMethod, ReferenceNo, PaidBy, PaidAt) =
            (chargeId, amount, paymentMethod, referenceNo, paidBy, paidAt);
    }
    public Guid ChargeId { get; private set; }
    public Charge Charge { get; private set; } = null!;
    public decimal Amount { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    public string? ReferenceNo { get; private set; }
    public DateTimeOffset PaidAt { get; private set; }
    public string PaidBy { get; private set; } = null!;
}
