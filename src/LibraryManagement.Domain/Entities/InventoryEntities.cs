using LibraryManagement.Domain.Common;
using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Domain.Entities;

public sealed class InventoryStatus : Entity
{
    private InventoryStatus() { }
    public InventoryStatus(Guid id, string code, string name) =>
        (Id, Code, Name, IsActive) = (id, code, name, true);
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public bool IsActive { get; private set; }
}

public sealed class ItemCondition : Entity
{
    private ItemCondition() { }
    public ItemCondition(Guid id, string code, string name, string? description = null) =>
        (Id, Code, Name, Description, IsActive) = (id, code, name, description, true);
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
}

public sealed class LibraryBranch : Entity
{
    private LibraryBranch() { }
    public LibraryBranch(Guid id, string name, string address, string? phone, string? email) =>
        (Id, Name, Address, Phone, Email, IsActive) = (id, name, address, phone, email, true);
    public string Name { get; private set; } = null!;
    public string Address { get; private set; } = null!;
    public string? Phone { get; private set; }
    public string? Email { get; private set; }
    public bool IsActive { get; private set; }
    public ICollection<ShelfLocation> ShelfLocations { get; private set; } = [];
    public ICollection<InventoryItem> InventoryItems { get; private set; } = [];
}

public sealed class ShelfLocation : Entity
{
    private ShelfLocation() { }
    public ShelfLocation(Guid id, Guid branchId, string? floor, string? section, string? rack, string? shelf)
    {
        Id = id;
        LibraryBranchId = branchId;
        (Floor, Section, Rack, Shelf) = (floor, section, rack, shelf);
    }
    public Guid LibraryBranchId { get; private set; }
    public LibraryBranch LibraryBranch { get; private set; } = null!;
    public string? Floor { get; private set; }
    public string? Section { get; private set; }
    public string? Rack { get; private set; }
    public string? Shelf { get; private set; }
    public string? Remarks { get; private set; }
}

public sealed class InventoryItem : AuditableEntity
{
    private InventoryItem() { }
    public InventoryItem(
        Guid catalogItemId, Guid branchId, Guid shelfLocationId, string barcode,
        string? serialNumber, Guid inventoryStatusId, Guid itemConditionId,
        DateOnly? purchaseDate, decimal? purchasePrice, string? remarks, DateTimeOffset now)
        : base(Guid.NewGuid(), now)
    {
        CatalogItemId = catalogItemId;
        LibraryBranchId = branchId;
        Update(branchId, shelfLocationId, barcode, serialNumber, itemConditionId,
            purchaseDate, purchasePrice, remarks, now);
        InventoryStatusId = inventoryStatusId;
        IsActive = true;
    }

    public Guid CatalogItemId { get; private set; }
    public CatalogItem CatalogItem { get; private set; } = null!;
    public Guid LibraryBranchId { get; private set; }
    public LibraryBranch LibraryBranch { get; private set; } = null!;
    public Guid ShelfLocationId { get; private set; }
    public ShelfLocation ShelfLocation { get; private set; } = null!;
    public string Barcode { get; private set; } = null!;
    public string? SerialNumber { get; private set; }
    public Guid InventoryStatusId { get; private set; }
    public InventoryStatus InventoryStatus { get; private set; } = null!;
    public Guid ItemConditionId { get; private set; }
    public ItemCondition ItemCondition { get; private set; } = null!;
    public DateOnly? PurchaseDate { get; private set; }
    public decimal? PurchasePrice { get; private set; }
    public string? Remarks { get; private set; }
    public bool IsActive { get; private set; }
    public ICollection<Loan> Loans { get; private set; } = [];
    public ICollection<InventoryTransaction> Transactions { get; private set; } = [];
    public ICollection<ItemAttributeValue> AttributeValues { get; private set; } = [];

    public void Update(
        Guid branchId, Guid shelfLocationId, string barcode, string? serialNumber,
        Guid itemConditionId, DateOnly? purchaseDate, decimal? purchasePrice,
        string? remarks, DateTimeOffset now)
    {
        (LibraryBranchId, ShelfLocationId, Barcode, SerialNumber, ItemConditionId,
            PurchaseDate, PurchasePrice, Remarks) =
            (branchId, shelfLocationId, barcode, serialNumber, itemConditionId,
                purchaseDate, purchasePrice, remarks);
        Touch(now);
    }

    public Guid ChangeStatus(Guid statusId, DateTimeOffset now)
    {
        var previous = InventoryStatusId;
        InventoryStatusId = statusId;
        Touch(now);
        return previous;
    }

    public Guid Borrow(Guid availableStatusId, Guid borrowedStatusId, DateTimeOffset now)
    {
        if (!IsActive || InventoryStatusId != availableStatusId)
            throw new BusinessRuleException("Only active, available inventory can be borrowed.");
        return ChangeStatus(borrowedStatusId, now);
    }
}

public sealed class InventoryTransaction : Entity
{
    private InventoryTransaction() { }
    public InventoryTransaction(
        Guid inventoryItemId, InventoryTransactionType transactionType,
        Guid previousStatusId, Guid currentStatusId, Guid? referenceId,
        string? referenceType, string? remarks, string createdBy, DateTimeOffset now)
    {
        Id = Guid.NewGuid();
        (InventoryItemId, TransactionType, PreviousStatusId, CurrentStatusId,
            ReferenceId, ReferenceType, Remarks, CreatedBy, CreatedAt) =
            (inventoryItemId, transactionType, previousStatusId, currentStatusId,
                referenceId, referenceType, remarks, createdBy, now);
    }
    public Guid InventoryItemId { get; private set; }
    public InventoryItem InventoryItem { get; private set; } = null!;
    public InventoryTransactionType TransactionType { get; private set; }
    public Guid PreviousStatusId { get; private set; }
    public InventoryStatus PreviousStatus { get; private set; } = null!;
    public Guid CurrentStatusId { get; private set; }
    public InventoryStatus CurrentStatus { get; private set; } = null!;
    public Guid? ReferenceId { get; private set; }
    public string? ReferenceType { get; private set; }
    public string? Remarks { get; private set; }
    public string CreatedBy { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
}
