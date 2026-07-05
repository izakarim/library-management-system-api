using FluentValidation;
using LibraryManagement.Application.Models;

namespace LibraryManagement.Application.Validation;

public sealed class CatalogQueryValidator : AbstractValidator<CatalogQuery>
{
    public CatalogQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class InventoryQueryValidator : AbstractValidator<InventoryQuery>
{
    public InventoryQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class MemberQueryValidator : AbstractValidator<MemberQuery>
{
    public MemberQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class CreateItemTypeValidator : AbstractValidator<CreateItemTypeRequest>
{
    public CreateItemTypeValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50).Matches("^[A-Za-z0-9_]+$");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public sealed class UpdateItemTypeValidator : AbstractValidator<UpdateItemTypeRequest>
{
    public UpdateItemTypeValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50).Matches("^[A-Za-z0-9_]+$");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public sealed class CreateCatalogItemValidator : AbstractValidator<CreateCatalogItemRequest>
{
    public CreateCatalogItemValidator()
    {
        RuleFor(x => x.ItemTypeId).NotEmpty();
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.LanguageId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Subtitle).MaximumLength(300);
        RuleFor(x => x.ImageUrl).MaximumLength(1000);
    }
}

public sealed class UpdateCatalogItemValidator : AbstractValidator<UpdateCatalogItemRequest>
{
    public UpdateCatalogItemValidator()
    {
        RuleFor(x => x.ItemTypeId).NotEmpty();
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.LanguageId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
    }
}

public sealed class CreateInventoryItemValidator : AbstractValidator<CreateInventoryItemRequest>
{
    public CreateInventoryItemValidator()
    {
        RuleFor(x => x.CatalogItemId).NotEmpty();
        RuleFor(x => x.LibraryBranchId).NotEmpty();
        RuleFor(x => x.ShelfLocationId).NotEmpty();
        RuleFor(x => x.ItemConditionId).NotEmpty();
        RuleFor(x => x.Barcode).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PurchasePrice).GreaterThanOrEqualTo(0).When(x => x.PurchasePrice.HasValue);
    }
}

public sealed class UpdateInventoryItemValidator : AbstractValidator<UpdateInventoryItemRequest>
{
    public UpdateInventoryItemValidator()
    {
        RuleFor(x => x.LibraryBranchId).NotEmpty();
        RuleFor(x => x.ShelfLocationId).NotEmpty();
        RuleFor(x => x.ItemConditionId).NotEmpty();
        RuleFor(x => x.Barcode).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PurchasePrice).GreaterThanOrEqualTo(0).When(x => x.PurchasePrice.HasValue);
    }
}

public sealed class ChangeInventoryStatusValidator : AbstractValidator<ChangeInventoryStatusRequest>
{
    public ChangeInventoryStatusValidator()
    {
        RuleFor(x => x.StatusCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.TransactionType).IsInEnum();
        RuleFor(x => x.ChangedBy).NotEmpty().MaximumLength(100);
    }
}

public sealed class CreateMemberValidator : AbstractValidator<CreateMemberRequest>
{
    public CreateMemberValidator()
    {
        RuleFor(x => x.MembershipTypeId).NotEmpty();
        RuleFor(x => x.MemberNo).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254);
        RuleFor(x => x.ExpiredDate).GreaterThanOrEqualTo(x => x.JoinedDate);
    }
}

public sealed class UpdateMemberValidator : AbstractValidator<UpdateMemberRequest>
{
    public UpdateMemberValidator()
    {
        RuleFor(x => x.MembershipTypeId).NotEmpty();
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254);
    }
}

public sealed class BorrowItemValidator : AbstractValidator<BorrowItemRequest>
{
    public BorrowItemValidator()
    {
        RuleFor(x => x.MemberId).NotEmpty();
        RuleFor(x => x.InventoryItemId).NotEmpty();
        RuleFor(x => x.PerformedBy).NotEmpty().MaximumLength(100);
    }
}

public sealed class RenewLoanValidator : AbstractValidator<RenewLoanRequest>
{
    public RenewLoanValidator() => RuleFor(x => x.RenewedBy).NotEmpty().MaximumLength(100);
}

public sealed class ReturnLoanValidator : AbstractValidator<ReturnLoanRequest>
{
    public ReturnLoanValidator()
    {
        RuleFor(x => x.LoanId).NotEmpty();
        RuleFor(x => x.Outcome).IsInEnum();
        RuleFor(x => x.PerformedBy).NotEmpty().MaximumLength(100);
    }
}

public sealed class CreateReservationValidator : AbstractValidator<CreateReservationRequest>
{
    public CreateReservationValidator()
    {
        RuleFor(x => x.CatalogItemId).NotEmpty();
        RuleFor(x => x.MemberId).NotEmpty();
    }
}

public sealed class PayFineValidator : AbstractValidator<PayFineRequest>
{
    public PayFineValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.PaymentMethod).IsInEnum();
        RuleFor(x => x.PaidBy).NotEmpty().MaximumLength(100);
    }
}

public sealed class CreateAttributeDefinitionValidator : AbstractValidator<CreateAttributeDefinitionRequest>
{
    public CreateAttributeDefinitionValidator()
    {
        RuleFor(x => x.ItemTypeId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(80).Matches("^[A-Za-z0-9_]+$");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DataType).IsInEnum();
        RuleFor(x => x.AppliesTo).IsInEnum();
        RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
    }
}
