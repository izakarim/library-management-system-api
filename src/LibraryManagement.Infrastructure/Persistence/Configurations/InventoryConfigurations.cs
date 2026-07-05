using LibraryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.Infrastructure.Persistence.Configurations;

public sealed class InventoryStatusConfiguration : IEntityTypeConfiguration<InventoryStatus>
{
    public void Configure(EntityTypeBuilder<InventoryStatus> b)
    {
        b.ToTable("InventoryStatuses");
        b.HasKey(x => x.Id);
        b.Property(x => x.Code).HasMaxLength(30).IsRequired();
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.Code).IsUnique();
    }
}

public sealed class ItemConditionConfiguration : IEntityTypeConfiguration<ItemCondition>
{
    public void Configure(EntityTypeBuilder<ItemCondition> b)
    {
        b.ToTable("ItemConditions");
        b.HasKey(x => x.Id);
        b.Property(x => x.Code).HasMaxLength(30).IsRequired();
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.Property(x => x.Description).HasMaxLength(500);
        b.HasIndex(x => x.Code).IsUnique();
    }
}

public sealed class LibraryBranchConfiguration : IEntityTypeConfiguration<LibraryBranch>
{
    public void Configure(EntityTypeBuilder<LibraryBranch> b)
    {
        b.ToTable("LibraryBranches");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Property(x => x.Address).HasMaxLength(500).IsRequired();
        b.Property(x => x.Phone).HasMaxLength(30);
        b.Property(x => x.Email).HasMaxLength(254);
    }
}

public sealed class ShelfLocationConfiguration : IEntityTypeConfiguration<ShelfLocation>
{
    public void Configure(EntityTypeBuilder<ShelfLocation> b)
    {
        b.ToTable("ShelfLocations");
        b.HasKey(x => x.Id);
        b.Property(x => x.Floor).HasMaxLength(50);
        b.Property(x => x.Section).HasMaxLength(100);
        b.Property(x => x.Rack).HasMaxLength(50);
        b.Property(x => x.Shelf).HasMaxLength(50);
        b.Property(x => x.Remarks).HasMaxLength(500);
        b.HasOne(x => x.LibraryBranch).WithMany(x => x.ShelfLocations)
            .HasForeignKey(x => x.LibraryBranchId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
{
    public void Configure(EntityTypeBuilder<InventoryItem> b)
    {
        b.ToTable("InventoryItems");
        b.HasKey(x => x.Id);
        b.Property(x => x.Barcode).HasMaxLength(100).IsRequired();
        b.Property(x => x.SerialNumber).HasMaxLength(150);
        b.Property(x => x.PurchaseDate)
            .HasConversion(DateOnlyConverters.Optional).HasColumnType("date");
        b.Property(x => x.PurchasePrice).HasPrecision(18, 2);
        b.Property(x => x.Remarks).HasMaxLength(1000);
        b.Property(x => x.UpdatedAt).IsConcurrencyToken();
        b.HasIndex(x => x.Barcode).IsUnique();
        b.HasOne(x => x.CatalogItem).WithMany(x => x.InventoryItems)
            .HasForeignKey(x => x.CatalogItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LibraryBranch).WithMany(x => x.InventoryItems)
            .HasForeignKey(x => x.LibraryBranchId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ShelfLocation).WithMany()
            .HasForeignKey(x => x.ShelfLocationId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.InventoryStatus).WithMany()
            .HasForeignKey(x => x.InventoryStatusId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ItemCondition).WithMany()
            .HasForeignKey(x => x.ItemConditionId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class InventoryTransactionConfiguration : IEntityTypeConfiguration<InventoryTransaction>
{
    public void Configure(EntityTypeBuilder<InventoryTransaction> b)
    {
        b.ToTable("InventoryTransactions");
        b.HasKey(x => x.Id);
        b.Property(x => x.TransactionType).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.ReferenceType).HasMaxLength(50);
        b.Property(x => x.Remarks).HasMaxLength(1000);
        b.Property(x => x.CreatedBy).HasMaxLength(100).IsRequired();
        b.HasOne(x => x.InventoryItem).WithMany(x => x.Transactions)
            .HasForeignKey(x => x.InventoryItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.PreviousStatus).WithMany()
            .HasForeignKey(x => x.PreviousStatusId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CurrentStatus).WithMany()
            .HasForeignKey(x => x.CurrentStatusId).OnDelete(DeleteBehavior.Restrict);
    }
}
