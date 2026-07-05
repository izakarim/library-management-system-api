using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Application.Models;

public sealed record InventoryItemDto(
    Guid Id, Guid CatalogItemId, string CatalogTitle, Guid LibraryBranchId,
    Guid ShelfLocationId, string Barcode, string? SerialNumber,
    string Status, Guid ItemConditionId, DateOnly? PurchaseDate,
    decimal? PurchasePrice, string? Remarks, bool IsActive,
    IReadOnlyCollection<AttributeValueDto> Attributes);

public sealed record CreateInventoryItemRequest(
    Guid CatalogItemId, Guid LibraryBranchId, Guid ShelfLocationId,
    string Barcode, string? SerialNumber, Guid ItemConditionId,
    DateOnly? PurchaseDate, decimal? PurchasePrice, string? Remarks);

public sealed record UpdateInventoryItemRequest(
    Guid LibraryBranchId, Guid ShelfLocationId, string Barcode,
    string? SerialNumber, Guid ItemConditionId, DateOnly? PurchaseDate,
    decimal? PurchasePrice, string? Remarks);

public sealed record ChangeInventoryStatusRequest(
    string StatusCode, InventoryTransactionType TransactionType,
    string? Remarks, string ChangedBy);

public sealed record InventoryTransactionDto(
    Guid Id, InventoryTransactionType TransactionType, string PreviousStatus,
    string CurrentStatus, Guid? ReferenceId, string? ReferenceType,
    string? Remarks, string CreatedBy, DateTimeOffset CreatedAt);

public sealed record InventoryQuery(
    string? Search, Guid? CatalogItemId, string? StatusCode,
    int Page = 1, int PageSize = 20);

public sealed record MemberDto(
    Guid Id, Guid MembershipTypeId, string MembershipType, string MemberNo,
    string FirstName, string LastName, string Email, string? Phone,
    string? Address, DateOnly JoinedDate, DateOnly ExpiredDate, MemberStatus Status);

public sealed record CreateMemberRequest(
    Guid MembershipTypeId, string MemberNo, string FirstName, string LastName,
    string Email, string? Phone, string? Address,
    DateOnly JoinedDate, DateOnly ExpiredDate);

public sealed record UpdateMemberRequest(
    Guid MembershipTypeId, string FirstName, string LastName, string Email,
    string? Phone, string? Address, DateOnly ExpiredDate);

public sealed record MemberQuery(string? Search, MemberStatus? Status, int Page = 1, int PageSize = 20);
