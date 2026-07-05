using LibraryManagement.Domain.Common;

namespace LibraryManagement.Domain.Entities;

public sealed class ItemType : AuditableEntity
{
    private ItemType() { }
    public ItemType(string code, string name, string? description, DateTimeOffset now)
        : base(Guid.NewGuid(), now) => (Code, Name, Description, IsActive) = (code, name, description, true);

    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    public ICollection<CatalogItem> CatalogItems { get; private set; } = [];
    public ICollection<ItemAttributeDefinition> AttributeDefinitions { get; private set; } = [];

    public void Update(string code, string name, string? description, DateTimeOffset now)
    {
        (Code, Name, Description) = (code, name, description);
        Touch(now);
    }
    public void Deactivate(DateTimeOffset now) { IsActive = false; Touch(now); }
}

public sealed class Category : AuditableEntity
{
    private Category() { }
    public Category(string name, string? description, Guid? parentCategoryId, DateTimeOffset now)
        : base(Guid.NewGuid(), now) =>
        (Name, Description, ParentCategoryId, IsActive) = (name, description, parentCategoryId, true);

    public Guid? ParentCategoryId { get; private set; }
    public Category? ParentCategory { get; private set; }
    public ICollection<Category> Children { get; private set; } = [];
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
}

public sealed class Publisher : AuditableEntity
{
    private Publisher() { }
    public string Name { get; private set; } = null!;
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? Website { get; private set; }
    public string? Country { get; private set; }
    public bool IsActive { get; private set; }
    public ICollection<CatalogItem> CatalogItems { get; private set; } = [];
}

public sealed class Language : Entity
{
    private Language() { }
    public Language(Guid id, string code, string name) => (Id, Code, Name, IsActive) = (id, code, name, true);
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public bool IsActive { get; private set; }
    public ICollection<CatalogItem> CatalogItems { get; private set; } = [];
}

public sealed class CatalogItem : AuditableEntity
{
    private CatalogItem() { }
    public CatalogItem(
        Guid itemTypeId, Guid categoryId, Guid? publisherId, Guid languageId,
        string title, string? subtitle, string? description, string? imageUrl,
        DateOnly? publishedDate, bool isLoanable, bool isReferenceOnly, DateTimeOffset now)
        : base(Guid.NewGuid(), now)
    {
        ItemTypeId = itemTypeId;
        CategoryId = categoryId;
        PublisherId = publisherId;
        LanguageId = languageId;
        UpdateDetails(title, subtitle, description, imageUrl, publishedDate, isLoanable, isReferenceOnly, now);
        IsActive = true;
    }

    public Guid ItemTypeId { get; private set; }
    public ItemType ItemType { get; private set; } = null!;
    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;
    public Guid? PublisherId { get; private set; }
    public Publisher? Publisher { get; private set; }
    public Guid LanguageId { get; private set; }
    public Language Language { get; private set; } = null!;
    public string Title { get; private set; } = null!;
    public string? Subtitle { get; private set; }
    public string? Description { get; private set; }
    public string? ImageUrl { get; private set; }
    public DateOnly? PublishedDate { get; private set; }
    public bool IsLoanable { get; private set; }
    public bool IsReferenceOnly { get; private set; }
    public bool IsActive { get; private set; }
    public ICollection<InventoryItem> InventoryItems { get; private set; } = [];
    public ICollection<Reservation> Reservations { get; private set; } = [];
    public ICollection<ItemAttributeValue> AttributeValues { get; private set; } = [];

    public void Update(
        Guid itemTypeId, Guid categoryId, Guid? publisherId, Guid languageId,
        string title, string? subtitle, string? description, string? imageUrl,
        DateOnly? publishedDate, bool isLoanable, bool isReferenceOnly, DateTimeOffset now)
    {
        (ItemTypeId, CategoryId, PublisherId, LanguageId) =
            (itemTypeId, categoryId, publisherId, languageId);
        UpdateDetails(title, subtitle, description, imageUrl, publishedDate, isLoanable, isReferenceOnly, now);
    }

    private void UpdateDetails(
        string title, string? subtitle, string? description, string? imageUrl,
        DateOnly? publishedDate, bool isLoanable, bool isReferenceOnly, DateTimeOffset now)
    {
        (Title, Subtitle, Description, ImageUrl, PublishedDate, IsLoanable, IsReferenceOnly) =
            (title, subtitle, description, imageUrl, publishedDate, isLoanable, isReferenceOnly);
        Touch(now);
    }

    public void Deactivate(DateTimeOffset now) { IsActive = false; Touch(now); }
}
