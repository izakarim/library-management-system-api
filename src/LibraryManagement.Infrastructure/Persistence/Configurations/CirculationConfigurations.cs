using LibraryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.Infrastructure.Persistence.Configurations;

public sealed class BorrowingPolicyConfiguration : IEntityTypeConfiguration<BorrowingPolicy>
{
    public void Configure(EntityTypeBuilder<BorrowingPolicy> b)
    {
        b.ToTable("BorrowingPolicies", t =>
        {
            t.HasCheckConstraint("CK_BorrowingPolicy_MaximumLoanItems", "`MaximumLoanItems` > 0");
            t.HasCheckConstraint("CK_BorrowingPolicy_LoanDurationDays", "`LoanDurationDays` > 0");
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).HasMaxLength(150).IsRequired();
        b.Property(x => x.FinePerDay).HasPrecision(18, 2);
        b.Property(x => x.MaximumFine).HasPrecision(18, 2);
    }
}

public sealed class MembershipTypeConfiguration : IEntityTypeConfiguration<MembershipType>
{
    public void Configure(EntityTypeBuilder<MembershipType> b)
    {
        b.ToTable("MembershipTypes");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.Property(x => x.Description).HasMaxLength(500);
        b.HasOne(x => x.BorrowingPolicy).WithMany(x => x.MembershipTypes)
            .HasForeignKey(x => x.BorrowingPolicyId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> b)
    {
        b.ToTable("Members");
        b.HasKey(x => x.Id);
        b.Property(x => x.MemberNo).HasMaxLength(50).IsRequired();
        b.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        b.Property(x => x.LastName).HasMaxLength(100).IsRequired();
        b.Property(x => x.Email).HasMaxLength(254).IsRequired();
        b.Property(x => x.Phone).HasMaxLength(30);
        b.Property(x => x.Address).HasMaxLength(500);
        b.Property(x => x.JoinedDate)
            .HasConversion(DateOnlyConverters.Required).HasColumnType("date");
        b.Property(x => x.ExpiredDate)
            .HasConversion(DateOnlyConverters.Required).HasColumnType("date");
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.HasIndex(x => x.MemberNo).IsUnique();
        b.HasIndex(x => x.Email).IsUnique();
        b.HasOne(x => x.MembershipType).WithMany(x => x.Members)
            .HasForeignKey(x => x.MembershipTypeId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class LoanStatusConfiguration : IEntityTypeConfiguration<LoanStatus>
{
    public void Configure(EntityTypeBuilder<LoanStatus> b)
    {
        b.ToTable("LoanStatuses");
        b.HasKey(x => x.Id);
        b.Property(x => x.Code).HasMaxLength(30).IsRequired();
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.Code).IsUnique();
    }
}

public sealed class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> b)
    {
        b.ToTable("Loans");
        b.HasKey(x => x.Id);
        b.Property(x => x.Remarks).HasMaxLength(1000);
        b.HasOne(x => x.InventoryItem).WithMany(x => x.Loans)
            .HasForeignKey(x => x.InventoryItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Member).WithMany(x => x.Loans)
            .HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LoanStatus).WithMany()
            .HasForeignKey(x => x.LoanStatusId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.InventoryItemId, x.ReturnedDate });
        b.HasIndex(x => new { x.MemberId, x.ReturnedDate });
    }
}

public sealed class LoanRenewalConfiguration : IEntityTypeConfiguration<LoanRenewal>
{
    public void Configure(EntityTypeBuilder<LoanRenewal> b)
    {
        b.ToTable("LoanRenewals");
        b.HasKey(x => x.Id);
        b.Property(x => x.RenewedBy).HasMaxLength(100).IsRequired();
        b.HasIndex(x => new { x.LoanId, x.RenewalNo }).IsUnique();
        b.HasOne(x => x.Loan).WithMany(x => x.Renewals)
            .HasForeignKey(x => x.LoanId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ReservationStatusConfiguration : IEntityTypeConfiguration<ReservationStatus>
{
    public void Configure(EntityTypeBuilder<ReservationStatus> b)
    {
        b.ToTable("ReservationStatuses");
        b.HasKey(x => x.Id);
        b.Property(x => x.Code).HasMaxLength(30).IsRequired();
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.Code).IsUnique();
    }
}

public sealed class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> b)
    {
        b.ToTable("Reservations");
        b.HasKey(x => x.Id);
        b.Property(x => x.Remarks).HasMaxLength(1000);
        b.HasOne(x => x.CatalogItem).WithMany(x => x.Reservations)
            .HasForeignKey(x => x.CatalogItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Member).WithMany(x => x.Reservations)
            .HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ReservationStatus).WithMany()
            .HasForeignKey(x => x.ReservationStatusId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CatalogItemId, x.QueueNumber }).IsUnique();
    }
}
