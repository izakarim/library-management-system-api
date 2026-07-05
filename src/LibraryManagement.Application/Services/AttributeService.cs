using LibraryManagement.Application.Abstractions;
using LibraryManagement.Application.Models;
using LibraryManagement.Domain.Common;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Application.Services;

internal sealed class AttributeService(
    IRepository<ItemAttributeDefinition> definitions,
    IRepository<ItemAttributeOption> options,
    IRepository<ItemAttributeValue> values,
    IRepository<ItemType> itemTypes,
    IRepository<CatalogItem> catalogItems,
    IRepository<InventoryItem> inventoryItems,
    IUnitOfWork unitOfWork) : IAttributeService
{
    public async Task<IReadOnlyCollection<AttributeDefinitionDto>> GetDefinitionsAsync(CancellationToken ct) =>
        await definitions.Query().Where(x => x.IsActive)
            .OrderBy(x => x.ItemTypeId).ThenBy(x => x.SortOrder)
            .Select(x => new AttributeDefinitionDto(
                x.Id, x.ItemTypeId, x.Code, x.Name, x.Description, x.DataType,
                x.AppliesTo, x.IsRequired, x.IsSearchable, x.IsFilterable, x.SortOrder))
            .ToListAsync(ct);

    public async Task<AttributeDefinitionDto> CreateDefinitionAsync(
        CreateAttributeDefinitionRequest request, CancellationToken ct)
    {
        if (!await itemTypes.AnyAsync(x => x.Id == request.ItemTypeId && x.IsActive, ct))
            throw new NotFoundException(nameof(ItemType), request.ItemTypeId);
        var code = request.Code.Trim().ToUpperInvariant();
        if (await definitions.AnyAsync(x => x.ItemTypeId == request.ItemTypeId && x.Code == code, ct))
            throw new ConflictException($"Attribute code '{code}' already exists for this item type.");
        var entity = new ItemAttributeDefinition(
            request.ItemTypeId, code, request.Name.Trim(), request.Description,
            request.DataType, request.AppliesTo, request.IsRequired,
            request.IsSearchable, request.IsFilterable, request.SortOrder);
        await definitions.AddAsync(entity, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return new(entity.Id, entity.ItemTypeId, entity.Code, entity.Name, entity.Description,
            entity.DataType, entity.AppliesTo, entity.IsRequired, entity.IsSearchable,
            entity.IsFilterable, entity.SortOrder);
    }

    public async Task SetCatalogValuesAsync(
        Guid catalogItemId, IReadOnlyCollection<AttributeValueRequest> requests, CancellationToken ct)
    {
        var owner = await catalogItems.GetByIdAsync(catalogItemId, ct) ??
            throw new NotFoundException(nameof(CatalogItem), catalogItemId);
        await ReplaceValues(owner.ItemTypeId, AttributeAppliesTo.CatalogItem,
            catalogItemId, null, requests, ct);
    }

    public async Task SetInventoryValuesAsync(
        Guid inventoryItemId, IReadOnlyCollection<AttributeValueRequest> requests, CancellationToken ct)
    {
        var owner = await inventoryItems.Query().Include(x => x.CatalogItem)
            .SingleOrDefaultAsync(x => x.Id == inventoryItemId, ct) ??
            throw new NotFoundException(nameof(InventoryItem), inventoryItemId);
        await ReplaceValues(owner.CatalogItem.ItemTypeId, AttributeAppliesTo.InventoryItem,
            null, inventoryItemId, requests, ct);
    }

    private async Task ReplaceValues(
        Guid itemTypeId, AttributeAppliesTo appliesTo, Guid? catalogId,
        Guid? inventoryId, IReadOnlyCollection<AttributeValueRequest> requests,
        CancellationToken ct)
    {
        if (requests.Select(x => x.DefinitionId).Distinct().Count() != requests.Count)
            throw new BusinessRuleException("An attribute definition can only appear once.");
        var applicable = await definitions.Query()
            .Where(x => x.ItemTypeId == itemTypeId && x.AppliesTo == appliesTo && x.IsActive)
            .ToListAsync(ct);
        var requestedIds = requests.Select(x => x.DefinitionId).ToHashSet();
        var missingRequired = applicable.Where(x => x.IsRequired && !requestedIds.Contains(x.Id)).ToList();
        if (missingRequired.Count != 0)
            throw new BusinessRuleException($"Required attributes are missing: {string.Join(", ", missingRequired.Select(x => x.Code))}.");
        if (requests.Any(x => applicable.All(d => d.Id != x.DefinitionId)))
            throw new BusinessRuleException("One or more attributes do not apply to this item.");

        var current = await values.Query(true)
            .Where(x => x.CatalogItemId == catalogId && x.InventoryItemId == inventoryId)
            .ToListAsync(ct);
        foreach (var old in current) values.Remove(old);

        foreach (var request in requests)
        {
            var definition = applicable.Single(x => x.Id == request.DefinitionId);
            await ValidateValue(definition, request, ct);
            await values.AddAsync(new ItemAttributeValue(
                request.DefinitionId, catalogId, inventoryId, request.ValueString,
                request.ValueNumber, request.ValueDecimal, request.ValueDate,
                request.ValueBoolean), ct);
        }
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task ValidateValue(
        ItemAttributeDefinition definition, AttributeValueRequest value, CancellationToken ct)
    {
        var supplied = new object?[]
        {
            value.ValueString, value.ValueNumber, value.ValueDecimal,
            value.ValueDate, value.ValueBoolean
        }.Count(x => x is not null);
        if (supplied != 1)
            throw new BusinessRuleException($"Attribute '{definition.Code}' requires exactly one typed value.");
        var valid = definition.DataType switch
        {
            AttributeDataType.String or AttributeDataType.Dropdown => value.ValueString is not null,
            AttributeDataType.Number => value.ValueNumber.HasValue,
            AttributeDataType.Decimal => value.ValueDecimal.HasValue,
            AttributeDataType.Date => value.ValueDate.HasValue,
            AttributeDataType.Boolean => value.ValueBoolean.HasValue,
            _ => false
        };
        if (!valid) throw new BusinessRuleException($"Attribute '{definition.Code}' has an invalid value type.");
        if (definition.DataType == AttributeDataType.Dropdown &&
            !await options.AnyAsync(
                x => x.ItemAttributeDefinitionId == definition.Id &&
                     x.Value == value.ValueString && x.IsActive, ct))
            throw new BusinessRuleException($"Attribute '{definition.Code}' has an invalid dropdown option.");
    }

    internal static AttributeValueDto MapValue(ItemAttributeValue x) => new(
        x.ItemAttributeDefinitionId, x.ItemAttributeDefinition.Code,
        x.ItemAttributeDefinition.Name,
        x.ItemAttributeDefinition.DataType switch
        {
            AttributeDataType.String or AttributeDataType.Dropdown => x.ValueString,
            AttributeDataType.Number => x.ValueNumber,
            AttributeDataType.Decimal => x.ValueDecimal,
            AttributeDataType.Date => x.ValueDate,
            AttributeDataType.Boolean => x.ValueBoolean,
            _ => null
        });
}
