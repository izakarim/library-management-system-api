using LibraryManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure.Persistence;

internal static class SeedData
{
    private static readonly DateTimeOffset SeededAt = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public static readonly Guid BookTypeId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    public static readonly Guid DvdTypeId = Guid.Parse("10000000-0000-0000-0000-000000000002");
    public static readonly Guid EquipmentTypeId = Guid.Parse("10000000-0000-0000-0000-000000000003");
    public static readonly Guid GeneralCategoryId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public static readonly Guid EnglishLanguageId = Guid.Parse("30000000-0000-0000-0000-000000000001");
    public static readonly Guid MalayLanguageId = Guid.Parse("30000000-0000-0000-0000-000000000002");
    public static readonly Guid AvailableStatusId = Guid.Parse("40000000-0000-0000-0000-000000000001");
    public static readonly Guid BorrowedStatusId = Guid.Parse("40000000-0000-0000-0000-000000000002");
    public static readonly Guid ReservedStatusId = Guid.Parse("40000000-0000-0000-0000-000000000003");
    public static readonly Guid LostStatusId = Guid.Parse("40000000-0000-0000-0000-000000000004");
    public static readonly Guid DamagedStatusId = Guid.Parse("40000000-0000-0000-0000-000000000005");
    public static readonly Guid RepairStatusId = Guid.Parse("40000000-0000-0000-0000-000000000006");
    public static readonly Guid DisposedStatusId = Guid.Parse("40000000-0000-0000-0000-000000000007");
    public static readonly Guid GoodConditionId = Guid.Parse("50000000-0000-0000-0000-000000000001");
    public static readonly Guid NewConditionId = Guid.Parse("50000000-0000-0000-0000-000000000002");
    public static readonly Guid FairConditionId = Guid.Parse("50000000-0000-0000-0000-000000000003");
    public static readonly Guid DamagedConditionId = Guid.Parse("50000000-0000-0000-0000-000000000004");
    public static readonly Guid BranchId = Guid.Parse("60000000-0000-0000-0000-000000000001");
    public static readonly Guid ShelfId = Guid.Parse("61000000-0000-0000-0000-000000000001");
    public static readonly Guid StandardPolicyId = Guid.Parse("70000000-0000-0000-0000-000000000001");
    public static readonly Guid StudentMembershipId = Guid.Parse("71000000-0000-0000-0000-000000000001");
    public static readonly Guid PublicMembershipId = Guid.Parse("71000000-0000-0000-0000-000000000002");
    public static readonly Guid ActiveLoanStatusId = Guid.Parse("80000000-0000-0000-0000-000000000001");
    public static readonly Guid ReturnedLoanStatusId = Guid.Parse("80000000-0000-0000-0000-000000000002");
    public static readonly Guid OverdueLoanStatusId = Guid.Parse("80000000-0000-0000-0000-000000000003");
    public static readonly Guid LostLoanStatusId = Guid.Parse("80000000-0000-0000-0000-000000000004");
    public static readonly Guid CancelledLoanStatusId = Guid.Parse("80000000-0000-0000-0000-000000000005");
    public static readonly Guid WaitingReservationStatusId = Guid.Parse("90000000-0000-0000-0000-000000000001");
    public static readonly Guid ReadyReservationStatusId = Guid.Parse("90000000-0000-0000-0000-000000000002");
    public static readonly Guid FulfilledReservationStatusId = Guid.Parse("90000000-0000-0000-0000-000000000003");
    public static readonly Guid CancelledReservationStatusId = Guid.Parse("90000000-0000-0000-0000-000000000004");
    public static readonly Guid ExpiredReservationStatusId = Guid.Parse("90000000-0000-0000-0000-000000000005");

    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Domain.Entities.ItemType>().HasData(
            new { Id = BookTypeId, Code = "BOOK", Name = "Book", Description = "Printed or electronic book", IsActive = true, CreatedAt = SeededAt },
            new { Id = DvdTypeId, Code = "DVD", Name = "DVD", Description = "DVD media", IsActive = true, CreatedAt = SeededAt },
            new { Id = EquipmentTypeId, Code = "EQUIPMENT", Name = "Equipment", Description = "Loanable equipment", IsActive = true, CreatedAt = SeededAt });

        modelBuilder.Entity<Domain.Entities.Category>().HasData(
            new { Id = GeneralCategoryId, ParentCategoryId = (Guid?)null, Name = "General", Description = "General collection", IsActive = true, CreatedAt = SeededAt });

        modelBuilder.Entity<Domain.Entities.Language>().HasData(
            new { Id = EnglishLanguageId, Code = "EN", Name = "English", IsActive = true },
            new { Id = MalayLanguageId, Code = "MS", Name = "Malay", IsActive = true });

        modelBuilder.Entity<Domain.Entities.InventoryStatus>().HasData(
            Status(AvailableStatusId, "AVAILABLE", "Available"),
            Status(BorrowedStatusId, "BORROWED", "Borrowed"),
            Status(ReservedStatusId, "RESERVED", "Reserved"),
            Status(LostStatusId, "LOST", "Lost"),
            Status(DamagedStatusId, "DAMAGED", "Damaged"),
            Status(RepairStatusId, "UNDER_REPAIR", "Under Repair"),
            Status(DisposedStatusId, "DISPOSED", "Disposed"));

        modelBuilder.Entity<Domain.Entities.ItemCondition>().HasData(
            Condition(NewConditionId, "NEW", "New"),
            Condition(GoodConditionId, "GOOD", "Good"),
            Condition(FairConditionId, "FAIR", "Fair"),
            Condition(DamagedConditionId, "DAMAGED", "Damaged"));

        modelBuilder.Entity<Domain.Entities.LibraryBranch>().HasData(
            new { Id = BranchId, Name = "Main Library", Address = "Main Campus", Phone = (string?)null, Email = "library@example.com", IsActive = true });
        modelBuilder.Entity<Domain.Entities.ShelfLocation>().HasData(
            new { Id = ShelfId, LibraryBranchId = BranchId, Floor = "Ground", Section = "General", Rack = "A", Shelf = "1", Remarks = (string?)null });

        modelBuilder.Entity<Domain.Entities.BorrowingPolicy>().HasData(
            new
            {
                Id = StandardPolicyId, Name = "Standard Policy", MaximumLoanItems = 5,
                LoanDurationDays = 14, MaximumRenewal = 2, ReservationExpiryDays = 3,
                GracePeriodDays = 0, FinePerDay = 1.00m, MaximumFine = 50.00m,
                AllowReservation = true, AllowRenewal = true, IsActive = true
            });
        modelBuilder.Entity<Domain.Entities.MembershipType>().HasData(
            new { Id = StudentMembershipId, Name = "Student", Description = "Student membership", BorrowingPolicyId = StandardPolicyId, IsActive = true },
            new { Id = PublicMembershipId, Name = "Public", Description = "Public membership", BorrowingPolicyId = StandardPolicyId, IsActive = true });

        modelBuilder.Entity<Domain.Entities.LoanStatus>().HasData(
            Status(ActiveLoanStatusId, "ACTIVE", "Active"),
            Status(ReturnedLoanStatusId, "RETURNED", "Returned"),
            Status(OverdueLoanStatusId, "OVERDUE", "Overdue"),
            Status(LostLoanStatusId, "LOST", "Lost"),
            Status(CancelledLoanStatusId, "CANCELLED", "Cancelled"));
        modelBuilder.Entity<Domain.Entities.ReservationStatus>().HasData(
            Status(WaitingReservationStatusId, "WAITING", "Waiting"),
            Status(ReadyReservationStatusId, "READY_FOR_PICKUP", "Ready for Pickup"),
            Status(FulfilledReservationStatusId, "FULFILLED", "Fulfilled"),
            Status(CancelledReservationStatusId, "CANCELLED", "Cancelled"),
            Status(ExpiredReservationStatusId, "EXPIRED", "Expired"));

        modelBuilder.Entity<Domain.Entities.ItemAttributeDefinition>().HasData(
            Attribute(Guid.Parse("A0000000-0000-0000-0000-000000000001"), "ISBN", "ISBN", true, 1),
            Attribute(Guid.Parse("A0000000-0000-0000-0000-000000000002"), "AUTHOR", "Author", true, 2));
    }

    private static object Status(Guid id, string code, string name) =>
        new { Id = id, Code = code, Name = name, IsActive = true };

    private static object Condition(Guid id, string code, string name) =>
        new { Id = id, Code = code, Name = name, Description = (string?)null, IsActive = true };

    private static object Attribute(Guid id, string code, string name, bool required, int sortOrder) =>
        new
        {
            Id = id, ItemTypeId = BookTypeId, Code = code, Name = name,
            Description = (string?)null, DataType = AttributeDataType.String,
            AppliesTo = AttributeAppliesTo.CatalogItem, IsRequired = required,
            IsSearchable = true, IsFilterable = true, SortOrder = sortOrder, IsActive = true
        };
}
