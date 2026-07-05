using LibraryManagement.Application.Abstractions;
using LibraryManagement.Application.Models;
using LibraryManagement.Domain.Common;
using LibraryManagement.Domain.Constants;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Application.Services;

internal sealed class LoanService(
    IRepository<Loan> loans,
    IRepository<Member> members,
    IRepository<InventoryItem> inventoryItems,
    IRepository<InventoryStatus> inventoryStatuses,
    IRepository<LoanStatus> loanStatuses,
    IRepository<LoanRenewal> loanRenewals,
    IRepository<Reservation> reservations,
    IRepository<InventoryTransaction> transactions,
    IRepository<Charge> charges,
    IUnitOfWork unitOfWork,
    IClock clock) : ILoanService
{
    public async Task<LoanDto> BorrowAsync(BorrowItemRequest request, CancellationToken ct)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);
        var now = clock.UtcNow;
        var member = await members.Query(true)
            .Include(x => x.MembershipType).ThenInclude(x => x.BorrowingPolicy)
            .SingleOrDefaultAsync(x => x.Id == request.MemberId, ct) ??
            throw new NotFoundException(nameof(Member), request.MemberId);
        if (!member.CanBorrow(DateOnly.FromDateTime(now.UtcDateTime)))
            throw new BusinessRuleException("Member must be active and unexpired to borrow.");
        var policy = member.MembershipType.BorrowingPolicy;
        if (!policy.IsActive) throw new BusinessRuleException("The member's borrowing policy is inactive.");
        var activeCount = await loans.Query().CountAsync(
            x => x.MemberId == member.Id && x.ReturnedDate == null, ct);
        if (activeCount >= policy.MaximumLoanItems)
            throw new BusinessRuleException("Member has reached the maximum loan limit.");

        var inventory = await inventoryItems.Query(true)
            .Include(x => x.InventoryStatus).Include(x => x.CatalogItem)
            .SingleOrDefaultAsync(x => x.Id == request.InventoryItemId, ct) ??
            throw new NotFoundException(nameof(InventoryItem), request.InventoryItemId);
        if (!inventory.IsActive || inventory.InventoryStatus.Code != InventoryStatusCodes.Available)
            throw new BusinessRuleException("Inventory item is not available.");
        if (!inventory.CatalogItem.IsActive || !inventory.CatalogItem.IsLoanable ||
            inventory.CatalogItem.IsReferenceOnly)
            throw new BusinessRuleException("Catalog item is not loanable.");

        var availableStatus = await InventoryStatus(InventoryStatusCodes.Available, ct);
        var borrowedStatus = await InventoryStatus(InventoryStatusCodes.Borrowed, ct);
        var activeStatus = await LoanStatus(LoanStatusCodes.Active, ct);
        var loan = Loan.Borrow(inventory.Id, member.Id, now,
            policy.LoanDurationDays, activeStatus.Id, request.Remarks);
        var previous = inventory.Borrow(availableStatus.Id, borrowedStatus.Id, now);
        await loans.AddAsync(loan, ct);
        await transactions.AddAsync(new InventoryTransaction(
            inventory.Id, InventoryTransactionType.Borrow, previous, borrowedStatus.Id,
            loan.Id, "LOAN", request.Remarks, request.PerformedBy, now), ct);

        try
        {
            await unitOfWork.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("The inventory item was changed by another request. Please retry.");
        }
        return await GetAsync(loan.Id, ct);
    }

    public async Task<LoanDto> ReturnAsync(ReturnLoanRequest request, CancellationToken ct)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);
        var now = clock.UtcNow;
        var loan = await loans.Query(true)
            .Include(x => x.InventoryItem).ThenInclude(x => x.InventoryStatus)
            .Include(x => x.Member).ThenInclude(x => x.MembershipType)
                .ThenInclude(x => x.BorrowingPolicy)
            .SingleOrDefaultAsync(x => x.Id == request.LoanId, ct) ??
            throw new NotFoundException(nameof(Loan), request.LoanId);
        if (loan.ReturnedDate.HasValue) throw new BusinessRuleException("Loan has already been closed.");

        var previous = loan.InventoryItem.InventoryStatusId;
        if (request.Outcome == ReturnOutcome.Lost)
        {
            var lostInventory = await InventoryStatus(InventoryStatusCodes.Lost, ct);
            var lostLoan = await LoanStatus(LoanStatusCodes.Lost, ct);
            loan.MarkLost(lostLoan.Id, now, request.Remarks);
            loan.InventoryItem.ChangeStatus(lostInventory.Id, now);
            await transactions.AddAsync(new InventoryTransaction(
                loan.InventoryItemId, InventoryTransactionType.Lost, previous, lostInventory.Id,
                loan.Id, "LOAN", request.Remarks, request.PerformedBy, now), ct);
        }
        else
        {
            var available = await InventoryStatus(InventoryStatusCodes.Available, ct);
            var returned = await LoanStatus(LoanStatusCodes.Returned, ct);
            loan.Return(returned.Id, now, request.Remarks);
            loan.InventoryItem.ChangeStatus(available.Id, now);
            await transactions.AddAsync(new InventoryTransaction(
                loan.InventoryItemId, InventoryTransactionType.Return, previous, available.Id,
                loan.Id, "LOAN", request.Remarks, request.PerformedBy, now), ct);

            if (request.Outcome == ReturnOutcome.Damaged)
            {
                var damaged = await InventoryStatus(InventoryStatusCodes.Damaged, ct);
                loan.InventoryItem.ChangeStatus(damaged.Id, now);
                await transactions.AddAsync(new InventoryTransaction(
                    loan.InventoryItemId, InventoryTransactionType.Damaged, available.Id, damaged.Id,
                    loan.Id, "LOAN", request.Remarks, request.PerformedBy, now), ct);
            }
        }

        await CreateOverdueCharge(loan, now, ct);
        try
        {
            await unitOfWork.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("The loan or inventory item was changed by another request.");
        }
        return await GetAsync(loan.Id, ct);
    }

    public async Task<LoanDto> RenewAsync(Guid id, RenewLoanRequest request, CancellationToken ct)
    {
        var loan = await loans.Query(true)
            .Include(x => x.Renewals)
            .Include(x => x.InventoryItem)
            .Include(x => x.Member).ThenInclude(x => x.MembershipType)
                .ThenInclude(x => x.BorrowingPolicy)
            .SingleOrDefaultAsync(x => x.Id == id, ct) ??
            throw new NotFoundException(nameof(Loan), id);
        var policy = loan.Member.MembershipType.BorrowingPolicy;
        if (!policy.AllowRenewal) throw new BusinessRuleException("Renewals are not allowed by this policy.");
        if (loan.DueDate < clock.UtcNow) throw new BusinessRuleException("An overdue loan cannot be renewed.");
        var hasReservation = await reservations.Query().AnyAsync(
            x => x.CatalogItemId == loan.InventoryItem.CatalogItemId &&
                 x.MemberId != loan.MemberId &&
                 (x.ReservationStatus.Code == ReservationStatusCodes.Waiting ||
                  x.ReservationStatus.Code == ReservationStatusCodes.ReadyForPickup), ct);
        if (hasReservation) throw new BusinessRuleException("Loan cannot be renewed because another member has reserved this item.");

        var active = await LoanStatus(LoanStatusCodes.Active, ct);
        var renewal = loan.Renew(
            policy.MaximumRenewal, policy.LoanDurationDays, active.Id,
            request.RenewedBy, clock.UtcNow);
        await loanRenewals.AddAsync(renewal, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<LoanDto> GetAsync(Guid id, CancellationToken ct)
    {
        var loan = await DetailQuery().SingleOrDefaultAsync(x => x.Id == id, ct);
        return loan is null ? throw new NotFoundException(nameof(Loan), id) : Map(loan, clock.UtcNow);
    }

    public async Task<IReadOnlyCollection<LoanDto>> GetMemberLoansAsync(Guid memberId, CancellationToken ct)
    {
        if (!await members.AnyAsync(x => x.Id == memberId, ct))
            throw new NotFoundException(nameof(Member), memberId);
        return (await DetailQuery().Where(x => x.MemberId == memberId)
            .OrderByDescending(x => x.BorrowedDate).ToListAsync(ct))
            .Select(x => Map(x, clock.UtcNow)).ToList();
    }

    public async Task<IReadOnlyCollection<LoanDto>> GetOverdueAsync(CancellationToken ct) =>
        (await DetailQuery().Where(x => x.ReturnedDate == null && x.DueDate < clock.UtcNow)
            .OrderBy(x => x.DueDate).ToListAsync(ct))
            .Select(x => Map(x, clock.UtcNow)).ToList();

    private IQueryable<Loan> DetailQuery() => loans.Query()
        .Include(x => x.InventoryItem)
        .Include(x => x.Member)
        .Include(x => x.LoanStatus)
        .Include(x => x.Renewals);

    private async Task CreateOverdueCharge(Loan loan, DateTimeOffset returnedAt, CancellationToken ct)
    {
        var policy = loan.Member.MembershipType.BorrowingPolicy;
        var chargeStarts = loan.DueDate.AddDays(policy.GracePeriodDays);
        if (returnedAt <= chargeStarts) return;
        if (await charges.AnyAsync(
            x => x.ReferenceType == "LOAN" && x.ReferenceId == loan.Id &&
                 x.ChargeType == ChargeType.OverdueFine, ct)) return;
        var overdueDays = (int)Math.Ceiling((returnedAt - chargeStarts).TotalDays);
        var amount = Math.Min(overdueDays * policy.FinePerDay, policy.MaximumFine);
        if (amount > 0)
            await charges.AddAsync(new Charge(
                loan.MemberId, "LOAN", loan.Id, ChargeType.OverdueFine, amount, returnedAt), ct);
    }

    private async Task<InventoryStatus> InventoryStatus(string code, CancellationToken ct) =>
        await inventoryStatuses.Query().SingleAsync(x => x.Code == code, ct);
    private async Task<LoanStatus> LoanStatus(string code, CancellationToken ct) =>
        await loanStatuses.Query().SingleAsync(x => x.Code == code, ct);

    private static LoanDto Map(Loan x, DateTimeOffset now) => new(
        x.Id, x.InventoryItemId, x.InventoryItem.Barcode, x.MemberId, x.Member.MemberNo,
        x.BorrowedDate, x.DueDate, x.ReturnedDate,
        x.ReturnedDate is null && x.DueDate < now ? LoanStatusCodes.Overdue : x.LoanStatus.Code,
        x.Renewals.Count, x.Remarks);
}

internal sealed class ReservationService(
    IRepository<Reservation> reservations,
    IRepository<ReservationStatus> statuses,
    IRepository<Member> members,
    IRepository<CatalogItem> catalogItems,
    IUnitOfWork unitOfWork,
    IClock clock) : IReservationService
{
    public async Task<ReservationDto> CreateAsync(CreateReservationRequest request, CancellationToken ct)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);
        var member = await members.Query()
            .Include(x => x.MembershipType).ThenInclude(x => x.BorrowingPolicy)
            .SingleOrDefaultAsync(x => x.Id == request.MemberId, ct) ??
            throw new NotFoundException(nameof(Member), request.MemberId);
        var now = clock.UtcNow;
        if (!member.CanBorrow(DateOnly.FromDateTime(now.UtcDateTime)))
            throw new BusinessRuleException("Member must be active and unexpired to reserve.");
        var policy = member.MembershipType.BorrowingPolicy;
        if (!policy.AllowReservation) throw new BusinessRuleException("Reservations are not allowed by this policy.");
        if (!await catalogItems.AnyAsync(x => x.Id == request.CatalogItemId && x.IsActive, ct))
            throw new NotFoundException(nameof(CatalogItem), request.CatalogItemId);
        var waiting = await statuses.Query().SingleAsync(x => x.Code == ReservationStatusCodes.Waiting, ct);
        if (await reservations.AnyAsync(
            x => x.MemberId == request.MemberId && x.CatalogItemId == request.CatalogItemId &&
                 x.ReservationStatusId == waiting.Id, ct))
            throw new ConflictException("Member already has an active reservation for this catalog item.");
        var queue = (await reservations.Query()
            .Where(x => x.CatalogItemId == request.CatalogItemId)
            .MaxAsync(x => (int?)x.QueueNumber, ct) ?? 0) + 1;
        var entity = new Reservation(
            request.CatalogItemId, request.MemberId, queue, now,
            now.AddDays(policy.ReservationExpiryDays), waiting.Id, request.Remarks);
        await reservations.AddAsync(entity, ct);
        await unitOfWork.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return await Get(entity.Id, ct);
    }

    public async Task<IReadOnlyCollection<ReservationDto>> GetMemberAsync(Guid memberId, CancellationToken ct)
    {
        if (!await members.AnyAsync(x => x.Id == memberId, ct))
            throw new NotFoundException(nameof(Member), memberId);
        return (await Query().Where(x => x.MemberId == memberId)
            .OrderByDescending(x => x.ReservedDate).ToListAsync(ct)).Select(Map).ToList();
    }

    public async Task CancelAsync(Guid id, CancellationToken ct)
    {
        var entity = await reservations.Query(true).Include(x => x.ReservationStatus)
            .SingleOrDefaultAsync(x => x.Id == id, ct) ??
            throw new NotFoundException(nameof(Reservation), id);
        if (entity.ReservationStatus.Code is ReservationStatusCodes.Cancelled or ReservationStatusCodes.Fulfilled)
            throw new BusinessRuleException("Reservation can no longer be cancelled.");
        var cancelled = await statuses.Query().SingleAsync(x => x.Code == ReservationStatusCodes.Cancelled, ct);
        entity.Cancel(cancelled.Id);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<ReservationDto> Get(Guid id, CancellationToken ct) =>
        Map(await Query().SingleAsync(x => x.Id == id, ct));

    private IQueryable<Reservation> Query() => reservations.Query()
        .Include(x => x.CatalogItem).Include(x => x.ReservationStatus);
    private static ReservationDto Map(Reservation x) => new(
        x.Id, x.CatalogItemId, x.CatalogItem.Title, x.MemberId, x.QueueNumber,
        x.ReservedDate, x.ExpiryDate, x.ReservationStatus.Code, x.Remarks);
}

internal sealed class FineService(
    IRepository<Charge> charges,
    IRepository<Payment> payments,
    IRepository<Member> members,
    IUnitOfWork unitOfWork,
    IClock clock) : IFineService
{
    public async Task<IReadOnlyCollection<FineDto>> GetMemberAsync(Guid memberId, CancellationToken ct)
    {
        if (!await members.AnyAsync(x => x.Id == memberId, ct))
            throw new NotFoundException(nameof(Member), memberId);
        return await charges.Query().Where(x => x.MemberId == memberId && x.ChargeType == ChargeType.OverdueFine)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new FineDto(x.Id, x.MemberId, x.ReferenceId, x.Amount,
                x.PaidAmount, x.OutstandingAmount, x.Status, x.CreatedAt)).ToListAsync(ct);
    }

    public async Task<PaymentDto> PayAsync(Guid id, PayFineRequest request, CancellationToken ct)
    {
        var charge = await charges.Query(true).Include(x => x.Payments)
            .SingleOrDefaultAsync(x => x.Id == id && x.ChargeType == ChargeType.OverdueFine, ct) ??
            throw new NotFoundException("Fine", id);
        var payment = charge.Pay(
            request.Amount, request.PaymentMethod, request.ReferenceNo,
            request.PaidBy, clock.UtcNow);
        await payments.AddAsync(payment, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return new(payment.Id, payment.ChargeId, payment.Amount, payment.PaymentMethod,
            payment.ReferenceNo, payment.PaidAt, payment.PaidBy);
    }
}
