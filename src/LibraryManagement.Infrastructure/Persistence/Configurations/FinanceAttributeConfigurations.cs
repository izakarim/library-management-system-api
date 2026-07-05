using LibraryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.Infrastructure.Persistence.Configurations;

public sealed class ChargeConfiguration : IEntityTypeConfiguration<Charge>
{
    public void Configure(EntityTypeBuilder<Charge> b)
    {
        b.ToTable("Charges", t =>
        {
            t.HasCheckConstraint("CK_Charge_Amount", "`Amount` > 0");
            t.HasCheckConstraint("CK_Charge_Outstanding", "`OutstandingAmount` >= 0");
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.ReferenceType).HasMaxLength(50).IsRequired();
        b.Property(x => x.ChargeType).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Amount).HasPrecision(18, 2);
        b.Property(x => x.PaidAmount).HasPrecision(18, 2);
        b.Property(x => x.OutstandingAmount).HasPrecision(18, 2);
        b.HasOne(x => x.Member).WithMany(x => x.Charges)
            .HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> b)
    {
        b.ToTable("Payments", t => t.HasCheckConstraint("CK_Payment_Amount", "`Amount` > 0"));
        b.HasKey(x => x.Id);
        b.Property(x => x.Amount).HasPrecision(18, 2);
        b.Property(x => x.PaymentMethod).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.ReferenceNo).HasMaxLength(100);
        b.Property(x => x.PaidBy).HasMaxLength(100).IsRequired();
        b.HasOne(x => x.Charge).WithMany(x => x.Payments)
            .HasForeignKey(x => x.ChargeId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ItemAttributeDefinitionConfiguration : IEntityTypeConfiguration<ItemAttributeDefinition>
{
    public void Configure(EntityTypeBuilder<ItemAttributeDefinition> b)
    {
        b.ToTable("ItemAttributeDefinitions");
        b.HasKey(x => x.Id);
        b.Property(x => x.Code).HasMaxLength(80).IsRequired();
        b.Property(x => x.Name).HasMaxLength(150).IsRequired();
        b.Property(x => x.Description).HasMaxLength(500);
        b.Property(x => x.DataType).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.AppliesTo).HasConversion<string>().HasMaxLength(30);
        b.HasIndex(x => new { x.ItemTypeId, x.Code }).IsUnique();
        b.HasOne(x => x.ItemType).WithMany(x => x.AttributeDefinitions)
            .HasForeignKey(x => x.ItemTypeId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ItemAttributeOptionConfiguration : IEntityTypeConfiguration<ItemAttributeOption>
{
    public void Configure(EntityTypeBuilder<ItemAttributeOption> b)
    {
        b.ToTable("ItemAttributeOptions");
        b.HasKey(x => x.Id);
        b.Property(x => x.Value).HasMaxLength(250).IsRequired();
        b.Property(x => x.DisplayText).HasMaxLength(250).IsRequired();
        b.HasIndex(x => new { x.ItemAttributeDefinitionId, x.Value }).IsUnique();
        b.HasOne(x => x.ItemAttributeDefinition).WithMany(x => x.Options)
            .HasForeignKey(x => x.ItemAttributeDefinitionId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ItemAttributeValueConfiguration : IEntityTypeConfiguration<ItemAttributeValue>
{
    public void Configure(EntityTypeBuilder<ItemAttributeValue> b)
    {
        b.ToTable("ItemAttributeValues", t =>
            t.HasCheckConstraint("CK_ItemAttributeValue_OneOwner",
                "(`CatalogItemId` IS NOT NULL AND `InventoryItemId` IS NULL) OR (`CatalogItemId` IS NULL AND `InventoryItemId` IS NOT NULL)"));
        b.HasKey(x => x.Id);
        b.Property(x => x.ValueString).HasMaxLength(2000);
        b.Property(x => x.ValueDecimal).HasPrecision(18, 4);
        b.Property(x => x.ValueDate)
            .HasConversion(DateOnlyConverters.Optional).HasColumnType("date");
        b.HasIndex(x => new { x.ItemAttributeDefinitionId, x.CatalogItemId }).IsUnique();
        b.HasIndex(x => new { x.ItemAttributeDefinitionId, x.InventoryItemId }).IsUnique();
        b.HasOne(x => x.ItemAttributeDefinition).WithMany(x => x.Values)
            .HasForeignKey(x => x.ItemAttributeDefinitionId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CatalogItem).WithMany(x => x.AttributeValues)
            .HasForeignKey(x => x.CatalogItemId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.InventoryItem).WithMany(x => x.AttributeValues)
            .HasForeignKey(x => x.InventoryItemId).OnDelete(DeleteBehavior.Cascade);
    }
}
