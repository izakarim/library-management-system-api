using LibraryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure.Persistence;

public sealed class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<ItemType> ItemTypes => Set<ItemType>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<CatalogItem> CatalogItems => Set<CatalogItem>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<InventoryStatus> InventoryStatuses => Set<InventoryStatus>();
    public DbSet<ItemCondition> ItemConditions => Set<ItemCondition>();
    public DbSet<LibraryBranch> LibraryBranches => Set<LibraryBranch>();
    public DbSet<ShelfLocation> ShelfLocations => Set<ShelfLocation>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<MembershipType> MembershipTypes => Set<MembershipType>();
    public DbSet<BorrowingPolicy> BorrowingPolicies => Set<BorrowingPolicy>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<LoanStatus> LoanStatuses => Set<LoanStatus>();
    public DbSet<LoanRenewal> LoanRenewals => Set<LoanRenewal>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationStatus> ReservationStatuses => Set<ReservationStatus>();
    public DbSet<Charge> Charges => Set<Charge>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<ItemAttributeDefinition> ItemAttributeDefinitions => Set<ItemAttributeDefinition>();
    public DbSet<ItemAttributeOption> ItemAttributeOptions => Set<ItemAttributeOption>();
    public DbSet<ItemAttributeValue> ItemAttributeValues => Set<ItemAttributeValue>();
    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LibraryDbContext).Assembly);
        SeedData.Apply(modelBuilder);
    }
}
