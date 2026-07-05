using LibraryManagement.Application.Models;

namespace LibraryManagement.Application.Services;

public interface IItemTypeService
{
    Task<IReadOnlyCollection<ItemTypeDto>> GetAllAsync(CancellationToken ct);
    Task<ItemTypeDto> GetAsync(Guid id, CancellationToken ct);
    Task<ItemTypeDto> CreateAsync(CreateItemTypeRequest request, CancellationToken ct);
    Task UpdateAsync(Guid id, UpdateItemTypeRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}

public interface ICatalogService
{
    Task<PagedResult<CatalogItemDto>> GetAllAsync(CatalogQuery query, CancellationToken ct);
    Task<CatalogItemDto> GetAsync(Guid id, CancellationToken ct);
    Task<CatalogItemDto> CreateAsync(CreateCatalogItemRequest request, CancellationToken ct);
    Task UpdateAsync(Guid id, UpdateCatalogItemRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}

public interface IInventoryService
{
    Task<PagedResult<InventoryItemDto>> GetAllAsync(InventoryQuery query, CancellationToken ct);
    Task<InventoryItemDto> GetAsync(Guid id, CancellationToken ct);
    Task<InventoryItemDto> CreateAsync(CreateInventoryItemRequest request, CancellationToken ct);
    Task UpdateAsync(Guid id, UpdateInventoryItemRequest request, CancellationToken ct);
    Task ChangeStatusAsync(Guid id, ChangeInventoryStatusRequest request, CancellationToken ct);
    Task<IReadOnlyCollection<InventoryTransactionDto>> GetTransactionsAsync(Guid id, CancellationToken ct);
}

public interface IMemberService
{
    Task<PagedResult<MemberDto>> GetAllAsync(MemberQuery query, CancellationToken ct);
    Task<MemberDto> GetAsync(Guid id, CancellationToken ct);
    Task<MemberDto> CreateAsync(CreateMemberRequest request, CancellationToken ct);
    Task UpdateAsync(Guid id, UpdateMemberRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}

public interface ILoanService
{
    Task<LoanDto> BorrowAsync(BorrowItemRequest request, CancellationToken ct);
    Task<LoanDto> ReturnAsync(ReturnLoanRequest request, CancellationToken ct);
    Task<LoanDto> RenewAsync(Guid id, RenewLoanRequest request, CancellationToken ct);
    Task<LoanDto> GetAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyCollection<LoanDto>> GetMemberLoansAsync(Guid memberId, CancellationToken ct);
    Task<IReadOnlyCollection<LoanDto>> GetOverdueAsync(CancellationToken ct);
}

public interface IReservationService
{
    Task<ReservationDto> CreateAsync(CreateReservationRequest request, CancellationToken ct);
    Task<IReadOnlyCollection<ReservationDto>> GetMemberAsync(Guid memberId, CancellationToken ct);
    Task CancelAsync(Guid id, CancellationToken ct);
}

public interface IFineService
{
    Task<IReadOnlyCollection<FineDto>> GetMemberAsync(Guid memberId, CancellationToken ct);
    Task<PaymentDto> PayAsync(Guid id, PayFineRequest request, CancellationToken ct);
}

public interface IAttributeService
{
    Task<IReadOnlyCollection<AttributeDefinitionDto>> GetDefinitionsAsync(CancellationToken ct);
    Task<AttributeDefinitionDto> CreateDefinitionAsync(CreateAttributeDefinitionRequest request, CancellationToken ct);
    Task SetCatalogValuesAsync(Guid catalogItemId, IReadOnlyCollection<AttributeValueRequest> values, CancellationToken ct);
    Task SetInventoryValuesAsync(Guid inventoryItemId, IReadOnlyCollection<AttributeValueRequest> values, CancellationToken ct);
}
