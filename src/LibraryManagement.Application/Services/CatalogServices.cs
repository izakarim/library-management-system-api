using LibraryManagement.Application.Abstractions;
using LibraryManagement.Application.Models;
using LibraryManagement.Domain.Common;
using LibraryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Application.Services;

internal sealed class ItemTypeService(
    IRepository<ItemType> itemTypes, IUnitOfWork unitOfWork, IClock clock) : IItemTypeService
{
    public async Task<IReadOnlyCollection<ItemTypeDto>> GetAllAsync(CancellationToken ct) =>
        await itemTypes.Query().OrderBy(x => x.Name)
            .Select(x => new ItemTypeDto(x.Id, x.Code, x.Name, x.Description, x.IsActive))
            .ToListAsync(ct);

    public async Task<ItemTypeDto> GetAsync(Guid id, CancellationToken ct)
    {
        var item = await itemTypes.Query().Where(x => x.Id == id)
            .Select(x => new ItemTypeDto(x.Id, x.Code, x.Name, x.Description, x.IsActive))
            .SingleOrDefaultAsync(ct);
        return item ?? throw new NotFoundException(nameof(ItemType), id);
    }

    public async Task<ItemTypeDto> CreateAsync(CreateItemTypeRequest request, CancellationToken ct)
    {
        var code = request.Code.Trim().ToUpperInvariant();
        if (await itemTypes.AnyAsync(x => x.Code == code, ct))
            throw new ConflictException($"Item type code '{code}' already exists.");
        var entity = new ItemType(code, request.Name.Trim(), request.Description, clock.UtcNow);
        await itemTypes.AddAsync(entity, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return new(entity.Id, entity.Code, entity.Name, entity.Description, entity.IsActive);
    }

    public async Task UpdateAsync(Guid id, UpdateItemTypeRequest request, CancellationToken ct)
    {
        var entity = await itemTypes.GetByIdAsync(id, ct) ?? throw new NotFoundException(nameof(ItemType), id);
        var code = request.Code.Trim().ToUpperInvariant();
        if (await itemTypes.AnyAsync(x => x.Code == code && x.Id != id, ct))
            throw new ConflictException($"Item type code '{code}' already exists.");
        entity.Update(code, request.Name.Trim(), request.Description, clock.UtcNow);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await itemTypes.GetByIdAsync(id, ct) ?? throw new NotFoundException(nameof(ItemType), id);
        entity.Deactivate(clock.UtcNow);
        await unitOfWork.SaveChangesAsync(ct);
    }
}

internal sealed class CatalogService(
    IRepository<CatalogItem> catalogItems,
    IRepository<ItemType> itemTypes,
    IRepository<Category> categories,
    IRepository<Publisher> publishers,
    IRepository<Language> languages,
    IUnitOfWork unitOfWork,
    IClock clock) : ICatalogService
{
    public async Task<PagedResult<CatalogItemDto>> GetAllAsync(CatalogQuery query, CancellationToken ct)
    {
        var source = catalogItems.Query()
            .Include(x => x.ItemType)
            .Include(x => x.AttributeValues).ThenInclude(x => x.ItemAttributeDefinition)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Search))
            source = source.Where(x => x.Title.Contains(query.Search) ||
                (x.Subtitle != null && x.Subtitle.Contains(query.Search)));
        if (query.ItemTypeId.HasValue)
            source = source.Where(x => x.ItemTypeId == query.ItemTypeId);

        var total = await source.CountAsync(ct);
        var entities = await source.OrderBy(x => x.Title)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);
        return new(entities.Select(Map).ToList(), query.Page, query.PageSize, total);
    }

    public async Task<CatalogItemDto> GetAsync(Guid id, CancellationToken ct)
    {
        var entity = await catalogItems.Query()
            .Include(x => x.ItemType)
            .Include(x => x.AttributeValues).ThenInclude(x => x.ItemAttributeDefinition)
            .SingleOrDefaultAsync(x => x.Id == id, ct);
        return entity is null ? throw new NotFoundException(nameof(CatalogItem), id) : Map(entity);
    }

    public async Task<CatalogItemDto> CreateAsync(CreateCatalogItemRequest request, CancellationToken ct)
    {
        await ValidateReferences(request.ItemTypeId, request.CategoryId, request.PublisherId, request.LanguageId, ct);
        var entity = new CatalogItem(
            request.ItemTypeId, request.CategoryId, request.PublisherId, request.LanguageId,
            request.Title.Trim(), request.Subtitle, request.Description, request.ImageUrl,
            request.PublishedDate, request.IsLoanable, request.IsReferenceOnly, clock.UtcNow);
        await catalogItems.AddAsync(entity, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(entity.Id, ct);
    }

    public async Task UpdateAsync(Guid id, UpdateCatalogItemRequest request, CancellationToken ct)
    {
        var entity = await catalogItems.GetByIdAsync(id, ct) ??
            throw new NotFoundException(nameof(CatalogItem), id);
        await ValidateReferences(request.ItemTypeId, request.CategoryId, request.PublisherId, request.LanguageId, ct);
        entity.Update(
            request.ItemTypeId, request.CategoryId, request.PublisherId, request.LanguageId,
            request.Title.Trim(), request.Subtitle, request.Description, request.ImageUrl,
            request.PublishedDate, request.IsLoanable, request.IsReferenceOnly, clock.UtcNow);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await catalogItems.GetByIdAsync(id, ct) ??
            throw new NotFoundException(nameof(CatalogItem), id);
        entity.Deactivate(clock.UtcNow);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task ValidateReferences(
        Guid itemTypeId, Guid categoryId, Guid? publisherId, Guid languageId, CancellationToken ct)
    {
        if (!await itemTypes.AnyAsync(x => x.Id == itemTypeId && x.IsActive, ct))
            throw new NotFoundException(nameof(ItemType), itemTypeId);
        if (!await categories.AnyAsync(x => x.Id == categoryId && x.IsActive, ct))
            throw new NotFoundException(nameof(Category), categoryId);
        if (publisherId.HasValue && !await publishers.AnyAsync(x => x.Id == publisherId && x.IsActive, ct))
            throw new NotFoundException(nameof(Publisher), publisherId.Value);
        if (!await languages.AnyAsync(x => x.Id == languageId && x.IsActive, ct))
            throw new NotFoundException(nameof(Language), languageId);
    }

    private static CatalogItemDto Map(CatalogItem x) => new(
        x.Id, x.ItemTypeId, x.ItemType.Name, x.CategoryId, x.PublisherId, x.LanguageId,
        x.Title, x.Subtitle, x.Description, x.ImageUrl, x.PublishedDate,
        x.IsLoanable, x.IsReferenceOnly, x.IsActive,
        x.AttributeValues.OrderBy(v => v.ItemAttributeDefinition.SortOrder)
            .Select(AttributeService.MapValue).ToList());
}
