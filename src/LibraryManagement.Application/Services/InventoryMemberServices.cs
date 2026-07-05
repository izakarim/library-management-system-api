using LibraryManagement.Application.Abstractions;
using LibraryManagement.Application.Models;
using LibraryManagement.Domain.Common;
using LibraryManagement.Domain.Constants;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Application.Services;

internal sealed class InventoryService(
    IRepository<InventoryItem> inventoryItems,
    IRepository<InventoryStatus> statuses,
    IRepository<ItemCondition> conditions,
    IRepository<CatalogItem> catalogItems,
    IRepository<LibraryBranch> branches,
    IRepository<ShelfLocation> shelves,
    IRepository<InventoryTransaction> transactions,
    IUnitOfWork unitOfWork,
    IClock clock) : IInventoryService
{
    public async Task<PagedResult<InventoryItemDto>> GetAllAsync(InventoryQuery query, CancellationToken ct)
    {
        var source = BaseQuery();
        if (!string.IsNullOrWhiteSpace(query.Search))
            source = source.Where(x => x.Barcode.Contains(query.Search) ||
                x.CatalogItem.Title.Contains(query.Search));
        if (query.CatalogItemId.HasValue)
            source = source.Where(x => x.CatalogItemId == query.CatalogItemId);
        if (!string.IsNullOrWhiteSpace(query.StatusCode))
            source = source.Where(x => x.InventoryStatus.Code == query.StatusCode.ToUpper());

        var total = await source.CountAsync(ct);
        var values = await source.OrderBy(x => x.Barcode)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);
        return new(values.Select(Map).ToList(), query.Page, query.PageSize, total);
    }

    public async Task<InventoryItemDto> GetAsync(Guid id, CancellationToken ct)
    {
        var entity = await BaseQuery().SingleOrDefaultAsync(x => x.Id == id, ct);
        return entity is null ? throw new NotFoundException(nameof(InventoryItem), id) : Map(entity);
    }

    public async Task<InventoryItemDto> CreateAsync(CreateInventoryItemRequest request, CancellationToken ct)
    {
        await ValidateReferences(request.CatalogItemId, request.LibraryBranchId,
            request.ShelfLocationId, request.ItemConditionId, ct);
        if (await inventoryItems.AnyAsync(x => x.Barcode == request.Barcode.Trim(), ct))
            throw new ConflictException($"Barcode '{request.Barcode}' already exists.");
        var available = await GetStatus(InventoryStatusCodes.Available, ct);
        var now = clock.UtcNow;
        var entity = new InventoryItem(
            request.CatalogItemId, request.LibraryBranchId, request.ShelfLocationId,
            request.Barcode.Trim(), request.SerialNumber, available.Id,
            request.ItemConditionId, request.PurchaseDate, request.PurchasePrice,
            request.Remarks, now);
        await inventoryItems.AddAsync(entity, ct);
        await transactions.AddAsync(new InventoryTransaction(
            entity.Id, InventoryTransactionType.Purchase, available.Id, available.Id,
            null, null, "Inventory item acquired", "system", now), ct);
        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(entity.Id, ct);
    }

    public async Task UpdateAsync(Guid id, UpdateInventoryItemRequest request, CancellationToken ct)
    {
        var entity = await inventoryItems.GetByIdAsync(id, ct) ??
            throw new NotFoundException(nameof(InventoryItem), id);
        await ValidateLocation(request.LibraryBranchId, request.ShelfLocationId, request.ItemConditionId, ct);
        if (await inventoryItems.AnyAsync(x => x.Barcode == request.Barcode.Trim() && x.Id != id, ct))
            throw new ConflictException($"Barcode '{request.Barcode}' already exists.");
        entity.Update(
            request.LibraryBranchId, request.ShelfLocationId, request.Barcode.Trim(),
            request.SerialNumber, request.ItemConditionId, request.PurchaseDate,
            request.PurchasePrice, request.Remarks, clock.UtcNow);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ChangeStatusAsync(Guid id, ChangeInventoryStatusRequest request, CancellationToken ct)
    {
        var entity = await inventoryItems.Query(true).Include(x => x.InventoryStatus)
            .SingleOrDefaultAsync(x => x.Id == id, ct) ??
            throw new NotFoundException(nameof(InventoryItem), id);
        if (entity.InventoryStatus.Code == InventoryStatusCodes.Disposed)
            throw new BusinessRuleException("A disposed item cannot change status.");
        if (request.TransactionType is InventoryTransactionType.Borrow or InventoryTransactionType.Return or InventoryTransactionType.Purchase)
            throw new BusinessRuleException("Borrow, return and purchase transitions must use their dedicated workflows.");

        var target = await GetStatus(request.StatusCode.ToUpperInvariant(), ct);
        if (target.Code == InventoryStatusCodes.Borrowed)
            throw new BusinessRuleException("BORROWED status can only be set by the borrow workflow.");
        ValidateTransition(request.TransactionType, target.Code);
        var previous = entity.ChangeStatus(target.Id, clock.UtcNow);
        await transactions.AddAsync(new InventoryTransaction(
            entity.Id, request.TransactionType, previous, target.Id, null, null,
            request.Remarks, request.ChangedBy, clock.UtcNow), ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyCollection<InventoryTransactionDto>> GetTransactionsAsync(Guid id, CancellationToken ct)
    {
        if (!await inventoryItems.AnyAsync(x => x.Id == id, ct))
            throw new NotFoundException(nameof(InventoryItem), id);
        return await transactions.Query()
            .Where(x => x.InventoryItemId == id)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new InventoryTransactionDto(
                x.Id, x.TransactionType, x.PreviousStatus.Code, x.CurrentStatus.Code,
                x.ReferenceId, x.ReferenceType, x.Remarks, x.CreatedBy, x.CreatedAt))
            .ToListAsync(ct);
    }

    private IQueryable<InventoryItem> BaseQuery() => inventoryItems.Query()
        .Include(x => x.CatalogItem)
        .Include(x => x.InventoryStatus)
        .Include(x => x.AttributeValues).ThenInclude(x => x.ItemAttributeDefinition);

    private async Task ValidateReferences(
        Guid catalogId, Guid branchId, Guid shelfId, Guid conditionId, CancellationToken ct)
    {
        if (!await catalogItems.AnyAsync(x => x.Id == catalogId && x.IsActive, ct))
            throw new NotFoundException(nameof(CatalogItem), catalogId);
        await ValidateLocation(branchId, shelfId, conditionId, ct);
    }

    private async Task ValidateLocation(Guid branchId, Guid shelfId, Guid conditionId, CancellationToken ct)
    {
        if (!await branches.AnyAsync(x => x.Id == branchId && x.IsActive, ct))
            throw new NotFoundException(nameof(LibraryBranch), branchId);
        if (!await shelves.AnyAsync(x => x.Id == shelfId && x.LibraryBranchId == branchId, ct))
            throw new BusinessRuleException("Shelf location does not belong to the selected branch.");
        if (!await conditions.AnyAsync(x => x.Id == conditionId && x.IsActive, ct))
            throw new NotFoundException(nameof(ItemCondition), conditionId);
    }

    private async Task<InventoryStatus> GetStatus(string code, CancellationToken ct) =>
        await statuses.Query().SingleOrDefaultAsync(x => x.Code == code && x.IsActive, ct) ??
        throw new NotFoundException(nameof(InventoryStatus), code);

    private static void ValidateTransition(InventoryTransactionType transactionType, string targetCode)
    {
        var expected = transactionType switch
        {
            InventoryTransactionType.Lost => InventoryStatusCodes.Lost,
            InventoryTransactionType.Damaged => InventoryStatusCodes.Damaged,
            InventoryTransactionType.Repair => InventoryStatusCodes.UnderRepair,
            InventoryTransactionType.Dispose => InventoryStatusCodes.Disposed,
            _ => null
        };
        if (expected is not null && targetCode != expected)
            throw new BusinessRuleException($"{transactionType} requires target status {expected}.");
    }

    private static InventoryItemDto Map(InventoryItem x) => new(
        x.Id, x.CatalogItemId, x.CatalogItem.Title, x.LibraryBranchId,
        x.ShelfLocationId, x.Barcode, x.SerialNumber, x.InventoryStatus.Code,
        x.ItemConditionId, x.PurchaseDate, x.PurchasePrice, x.Remarks, x.IsActive,
        x.AttributeValues.OrderBy(v => v.ItemAttributeDefinition.SortOrder)
            .Select(AttributeService.MapValue).ToList());
}

internal sealed class MemberService(
    IRepository<Member> members,
    IRepository<MembershipType> membershipTypes,
    IUnitOfWork unitOfWork,
    IClock clock) : IMemberService
{
    public async Task<PagedResult<MemberDto>> GetAllAsync(MemberQuery query, CancellationToken ct)
    {
        var source = members.Query().Include(x => x.MembershipType).AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Search))
            source = source.Where(x => x.MemberNo.Contains(query.Search) ||
                x.FirstName.Contains(query.Search) || x.LastName.Contains(query.Search) ||
                x.Email.Contains(query.Search));
        if (query.Status.HasValue) source = source.Where(x => x.Status == query.Status);
        var total = await source.CountAsync(ct);
        var values = await source.OrderBy(x => x.MemberNo)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);
        return new(values.Select(Map).ToList(), query.Page, query.PageSize, total);
    }

    public async Task<MemberDto> GetAsync(Guid id, CancellationToken ct)
    {
        var entity = await members.Query().Include(x => x.MembershipType)
            .SingleOrDefaultAsync(x => x.Id == id, ct);
        return entity is null ? throw new NotFoundException(nameof(Member), id) : Map(entity);
    }

    public async Task<MemberDto> CreateAsync(CreateMemberRequest request, CancellationToken ct)
    {
        await ValidateMembership(request.MembershipTypeId, ct);
        if (await members.AnyAsync(x => x.MemberNo == request.MemberNo.Trim(), ct))
            throw new ConflictException($"Member number '{request.MemberNo}' already exists.");
        if (await members.AnyAsync(x => x.Email == request.Email.Trim(), ct))
            throw new ConflictException($"Email '{request.Email}' already exists.");
        var entity = new Member(
            request.MembershipTypeId, request.MemberNo.Trim(), request.FirstName.Trim(),
            request.LastName.Trim(), request.Email.Trim(), request.Phone, request.Address,
            request.JoinedDate, request.ExpiredDate, clock.UtcNow);
        await members.AddAsync(entity, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(entity.Id, ct);
    }

    public async Task UpdateAsync(Guid id, UpdateMemberRequest request, CancellationToken ct)
    {
        var entity = await members.GetByIdAsync(id, ct) ?? throw new NotFoundException(nameof(Member), id);
        await ValidateMembership(request.MembershipTypeId, ct);
        if (await members.AnyAsync(x => x.Email == request.Email.Trim() && x.Id != id, ct))
            throw new ConflictException($"Email '{request.Email}' already exists.");
        entity.SetMembershipType(request.MembershipTypeId, clock.UtcNow);
        entity.Update(request.FirstName.Trim(), request.LastName.Trim(), request.Email.Trim(),
            request.Phone, request.Address, request.ExpiredDate, clock.UtcNow);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await members.GetByIdAsync(id, ct) ?? throw new NotFoundException(nameof(Member), id);
        entity.Deactivate(clock.UtcNow);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task ValidateMembership(Guid id, CancellationToken ct)
    {
        if (!await membershipTypes.AnyAsync(x => x.Id == id && x.IsActive, ct))
            throw new NotFoundException(nameof(MembershipType), id);
    }

    private static MemberDto Map(Member x) => new(
        x.Id, x.MembershipTypeId, x.MembershipType.Name, x.MemberNo,
        x.FirstName, x.LastName, x.Email, x.Phone, x.Address,
        x.JoinedDate, x.ExpiredDate, x.Status);
}
