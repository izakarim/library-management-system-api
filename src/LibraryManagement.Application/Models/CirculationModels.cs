using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Application.Models;

public sealed record LoanDto(
    Guid Id, Guid InventoryItemId, string Barcode, Guid MemberId,
    string MemberNo, DateTimeOffset BorrowedDate, DateTimeOffset DueDate,
    DateTimeOffset? ReturnedDate, string Status, int RenewalCount, string? Remarks);

public sealed record BorrowItemRequest(Guid MemberId, Guid InventoryItemId, string? Remarks, string PerformedBy);
public sealed record ReturnLoanRequest(Guid LoanId, ReturnOutcome Outcome, string? Remarks, string PerformedBy);
public sealed record RenewLoanRequest(string RenewedBy);

public sealed record ReservationDto(
    Guid Id, Guid CatalogItemId, string CatalogTitle, Guid MemberId,
    int QueueNumber, DateTimeOffset ReservedDate, DateTimeOffset ExpiryDate,
    string Status, string? Remarks);
public sealed record CreateReservationRequest(Guid CatalogItemId, Guid MemberId, string? Remarks);

public sealed record FineDto(
    Guid Id, Guid MemberId, Guid LoanId, decimal Amount, decimal PaidAmount,
    decimal OutstandingAmount, ChargeStatus Status, DateTimeOffset CreatedAt);
public sealed record PayFineRequest(
    decimal Amount, PaymentMethod PaymentMethod, string? ReferenceNo, string PaidBy);
public sealed record PaymentDto(
    Guid Id, Guid ChargeId, decimal Amount, PaymentMethod PaymentMethod,
    string? ReferenceNo, DateTimeOffset PaidAt, string PaidBy);
