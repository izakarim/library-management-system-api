using LibraryManagement.Domain.Common;
using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Domain.Entities;

public sealed class ItemAttributeDefinition : Entity
{
    private ItemAttributeDefinition() { }
    public ItemAttributeDefinition(
        Guid itemTypeId, string code, string name, string? description,
        AttributeDataType dataType, AttributeAppliesTo appliesTo,
        bool isRequired, bool isSearchable, bool isFilterable, int sortOrder)
    {
        Id = Guid.NewGuid();
        (ItemTypeId, Code, Name, Description, DataType, AppliesTo,
            IsRequired, IsSearchable, IsFilterable, SortOrder, IsActive) =
            (itemTypeId, code, name, description, dataType, appliesTo,
                isRequired, isSearchable, isFilterable, sortOrder, true);
    }
    public Guid ItemTypeId { get; private set; }
    public ItemType ItemType { get; private set; } = null!;
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public AttributeDataType DataType { get; private set; }
    public AttributeAppliesTo AppliesTo { get; private set; }
    public bool IsRequired { get; private set; }
    public bool IsSearchable { get; private set; }
    public bool IsFilterable { get; private set; }
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; }
    public ICollection<ItemAttributeOption> Options { get; private set; } = [];
    public ICollection<ItemAttributeValue> Values { get; private set; } = [];
}

public sealed class ItemAttributeOption : Entity
{
    private ItemAttributeOption() { }
    public ItemAttributeOption(
        Guid definitionId, string value, string displayText, int sortOrder)
    {
        Id = Guid.NewGuid();
        (ItemAttributeDefinitionId, Value, DisplayText, SortOrder, IsActive) =
            (definitionId, value, displayText, sortOrder, true);
    }
    public Guid ItemAttributeDefinitionId { get; private set; }
    public ItemAttributeDefinition ItemAttributeDefinition { get; private set; } = null!;
    public string Value { get; private set; } = null!;
    public string DisplayText { get; private set; } = null!;
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; }
}

public sealed class ItemAttributeValue : Entity
{
    private ItemAttributeValue() { }
    public ItemAttributeValue(
        Guid definitionId, Guid? catalogItemId, Guid? inventoryItemId,
        string? valueString, long? valueNumber, decimal? valueDecimal,
        DateOnly? valueDate, bool? valueBoolean)
    {
        if (catalogItemId.HasValue == inventoryItemId.HasValue)
            throw new BusinessRuleException("An attribute value must have exactly one owner.");
        Id = Guid.NewGuid();
        (ItemAttributeDefinitionId, CatalogItemId, InventoryItemId,
            ValueString, ValueNumber, ValueDecimal, ValueDate, ValueBoolean) =
            (definitionId, catalogItemId, inventoryItemId,
                valueString, valueNumber, valueDecimal, valueDate, valueBoolean);
    }
    public Guid ItemAttributeDefinitionId { get; private set; }
    public ItemAttributeDefinition ItemAttributeDefinition { get; private set; } = null!;
    public Guid? CatalogItemId { get; private set; }
    public CatalogItem? CatalogItem { get; private set; }
    public Guid? InventoryItemId { get; private set; }
    public InventoryItem? InventoryItem { get; private set; }
    public string? ValueString { get; private set; }
    public long? ValueNumber { get; private set; }
    public decimal? ValueDecimal { get; private set; }
    public DateOnly? ValueDate { get; private set; }
    public bool? ValueBoolean { get; private set; }
}
