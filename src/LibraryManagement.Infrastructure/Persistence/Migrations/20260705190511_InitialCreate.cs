using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "BorrowingPolicies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    MaximumLoanItems = table.Column<int>(type: "int", nullable: false),
                    LoanDurationDays = table.Column<int>(type: "int", nullable: false),
                    MaximumRenewal = table.Column<int>(type: "int", nullable: false),
                    ReservationExpiryDays = table.Column<int>(type: "int", nullable: false),
                    GracePeriodDays = table.Column<int>(type: "int", nullable: false),
                    FinePerDay = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MaximumFine = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AllowReservation = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    AllowRenewal = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BorrowingPolicies", x => x.Id);
                    table.CheckConstraint("CK_BorrowingPolicy_LoanDurationDays", "`LoanDurationDays` > 0");
                    table.CheckConstraint("CK_BorrowingPolicy_MaximumLoanItems", "`MaximumLoanItems` > 0");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    ParentCategoryId = table.Column<Guid>(type: "char(36)", nullable: true),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "longtext", nullable: true),
                    UpdatedBy = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Categories_Categories_ParentCategoryId",
                        column: x => x.ParentCategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "InventoryStatuses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    Code = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryStatuses", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ItemConditions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    Code = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemConditions", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ItemTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    Code = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "longtext", nullable: true),
                    UpdatedBy = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemTypes", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Languages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    Code = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Languages", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LibraryBranches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    Phone = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LibraryBranches", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LoanStatuses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    Code = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoanStatuses", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Publishers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: true),
                    Phone = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    Website = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    Country = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "longtext", nullable: true),
                    UpdatedBy = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publishers", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ReservationStatuses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    Code = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservationStatuses", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MembershipTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    BorrowingPolicyId = table.Column<Guid>(type: "char(36)", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembershipTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MembershipTypes_BorrowingPolicies_BorrowingPolicyId",
                        column: x => x.BorrowingPolicyId,
                        principalTable: "BorrowingPolicies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ItemAttributeDefinitions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    ItemTypeId = table.Column<Guid>(type: "char(36)", nullable: false),
                    Code = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    DataType = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    AppliesTo = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    IsRequired = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsSearchable = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsFilterable = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemAttributeDefinitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemAttributeDefinitions_ItemTypes_ItemTypeId",
                        column: x => x.ItemTypeId,
                        principalTable: "ItemTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ShelfLocations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    LibraryBranchId = table.Column<Guid>(type: "char(36)", nullable: false),
                    Floor = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Section = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Rack = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Shelf = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Remarks = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShelfLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShelfLocations_LibraryBranches_LibraryBranchId",
                        column: x => x.LibraryBranchId,
                        principalTable: "LibraryBranches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CatalogItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    ItemTypeId = table.Column<Guid>(type: "char(36)", nullable: false),
                    CategoryId = table.Column<Guid>(type: "char(36)", nullable: false),
                    PublisherId = table.Column<Guid>(type: "char(36)", nullable: true),
                    LanguageId = table.Column<Guid>(type: "char(36)", nullable: false),
                    Title = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: false),
                    Subtitle = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true),
                    Description = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true),
                    ImageUrl = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true),
                    PublishedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    IsLoanable = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsReferenceOnly = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "longtext", nullable: true),
                    UpdatedBy = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatalogItems_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CatalogItems_ItemTypes_ItemTypeId",
                        column: x => x.ItemTypeId,
                        principalTable: "ItemTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CatalogItems_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CatalogItems_Publishers_PublisherId",
                        column: x => x.PublisherId,
                        principalTable: "Publishers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    MembershipTypeId = table.Column<Guid>(type: "char(36)", nullable: false),
                    MemberNo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    FirstName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: false),
                    Phone = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    Address = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    JoinedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ExpiredDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "longtext", nullable: true),
                    UpdatedBy = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Members_MembershipTypes_MembershipTypeId",
                        column: x => x.MembershipTypeId,
                        principalTable: "MembershipTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ItemAttributeOptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    ItemAttributeDefinitionId = table.Column<Guid>(type: "char(36)", nullable: false),
                    Value = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false),
                    DisplayText = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemAttributeOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemAttributeOptions_ItemAttributeDefinitions_ItemAttributeD~",
                        column: x => x.ItemAttributeDefinitionId,
                        principalTable: "ItemAttributeDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "InventoryItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    CatalogItemId = table.Column<Guid>(type: "char(36)", nullable: false),
                    LibraryBranchId = table.Column<Guid>(type: "char(36)", nullable: false),
                    ShelfLocationId = table.Column<Guid>(type: "char(36)", nullable: false),
                    Barcode = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    SerialNumber = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
                    InventoryStatusId = table.Column<Guid>(type: "char(36)", nullable: false),
                    ItemConditionId = table.Column<Guid>(type: "char(36)", nullable: false),
                    PurchaseDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PurchasePrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "longtext", nullable: true),
                    UpdatedBy = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryItems_CatalogItems_CatalogItemId",
                        column: x => x.CatalogItemId,
                        principalTable: "CatalogItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryItems_InventoryStatuses_InventoryStatusId",
                        column: x => x.InventoryStatusId,
                        principalTable: "InventoryStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryItems_ItemConditions_ItemConditionId",
                        column: x => x.ItemConditionId,
                        principalTable: "ItemConditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryItems_LibraryBranches_LibraryBranchId",
                        column: x => x.LibraryBranchId,
                        principalTable: "LibraryBranches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryItems_ShelfLocations_ShelfLocationId",
                        column: x => x.ShelfLocationId,
                        principalTable: "ShelfLocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Charges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    MemberId = table.Column<Guid>(type: "char(36)", nullable: false),
                    ReferenceType = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    ReferenceId = table.Column<Guid>(type: "char(36)", nullable: false),
                    ChargeType = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OutstandingAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "longtext", nullable: true),
                    UpdatedBy = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Charges", x => x.Id);
                    table.CheckConstraint("CK_Charge_Amount", "`Amount` > 0");
                    table.CheckConstraint("CK_Charge_Outstanding", "`OutstandingAmount` >= 0");
                    table.ForeignKey(
                        name: "FK_Charges_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    CatalogItemId = table.Column<Guid>(type: "char(36)", nullable: false),
                    MemberId = table.Column<Guid>(type: "char(36)", nullable: false),
                    QueueNumber = table.Column<int>(type: "int", nullable: false),
                    ReservedDate = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    ExpiryDate = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    ReservationStatusId = table.Column<Guid>(type: "char(36)", nullable: false),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservations_CatalogItems_CatalogItemId",
                        column: x => x.CatalogItemId,
                        principalTable: "CatalogItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_ReservationStatuses_ReservationStatusId",
                        column: x => x.ReservationStatusId,
                        principalTable: "ReservationStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "InventoryTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    InventoryItemId = table.Column<Guid>(type: "char(36)", nullable: false),
                    TransactionType = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    PreviousStatusId = table.Column<Guid>(type: "char(36)", nullable: false),
                    CurrentStatusId = table.Column<Guid>(type: "char(36)", nullable: false),
                    ReferenceId = table.Column<Guid>(type: "char(36)", nullable: true),
                    ReferenceType = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryTransactions_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalTable: "InventoryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryTransactions_InventoryStatuses_CurrentStatusId",
                        column: x => x.CurrentStatusId,
                        principalTable: "InventoryStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryTransactions_InventoryStatuses_PreviousStatusId",
                        column: x => x.PreviousStatusId,
                        principalTable: "InventoryStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ItemAttributeValues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    ItemAttributeDefinitionId = table.Column<Guid>(type: "char(36)", nullable: false),
                    CatalogItemId = table.Column<Guid>(type: "char(36)", nullable: true),
                    InventoryItemId = table.Column<Guid>(type: "char(36)", nullable: true),
                    ValueString = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true),
                    ValueNumber = table.Column<long>(type: "bigint", nullable: true),
                    ValueDecimal = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    ValueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ValueBoolean = table.Column<bool>(type: "tinyint(1)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemAttributeValues", x => x.Id);
                    table.CheckConstraint("CK_ItemAttributeValue_OneOwner", "(`CatalogItemId` IS NOT NULL AND `InventoryItemId` IS NULL) OR (`CatalogItemId` IS NULL AND `InventoryItemId` IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_ItemAttributeValues_CatalogItems_CatalogItemId",
                        column: x => x.CatalogItemId,
                        principalTable: "CatalogItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemAttributeValues_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalTable: "InventoryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemAttributeValues_ItemAttributeDefinitions_ItemAttributeDe~",
                        column: x => x.ItemAttributeDefinitionId,
                        principalTable: "ItemAttributeDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Loans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    InventoryItemId = table.Column<Guid>(type: "char(36)", nullable: false),
                    MemberId = table.Column<Guid>(type: "char(36)", nullable: false),
                    BorrowedDate = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    DueDate = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    ReturnedDate = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    LoanStatusId = table.Column<Guid>(type: "char(36)", nullable: false),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Loans_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalTable: "InventoryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Loans_LoanStatuses_LoanStatusId",
                        column: x => x.LoanStatusId,
                        principalTable: "LoanStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Loans_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    ChargeId = table.Column<Guid>(type: "char(36)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentMethod = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    ReferenceNo = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    PaidAt = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    PaidBy = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.CheckConstraint("CK_Payment_Amount", "`Amount` > 0");
                    table.ForeignKey(
                        name: "FK_Payments_Charges_ChargeId",
                        column: x => x.ChargeId,
                        principalTable: "Charges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LoanRenewals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    LoanId = table.Column<Guid>(type: "char(36)", nullable: false),
                    RenewalNo = table.Column<int>(type: "int", nullable: false),
                    OldDueDate = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    NewDueDate = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    RenewedBy = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    RenewedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoanRenewals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoanRenewals_Loans_LoanId",
                        column: x => x.LoanId,
                        principalTable: "Loans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "BorrowingPolicies",
                columns: new[] { "Id", "AllowRenewal", "AllowReservation", "FinePerDay", "GracePeriodDays", "IsActive", "LoanDurationDays", "MaximumFine", "MaximumLoanItems", "MaximumRenewal", "Name", "ReservationExpiryDays" },
                values: new object[] { new Guid("70000000-0000-0000-0000-000000000001"), true, true, 1.00m, 0, true, 14, 50.00m, 5, 2, "Standard Policy", 3 });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Description", "IsActive", "Name", "ParentCategoryId", "UpdatedAt", "UpdatedBy" },
                values: new object[] { new Guid("20000000-0000-0000-0000-000000000001"), new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "General collection", true, "General", null, null, null });

            migrationBuilder.InsertData(
                table: "InventoryStatuses",
                columns: new[] { "Id", "Code", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("40000000-0000-0000-0000-000000000001"), "AVAILABLE", true, "Available" },
                    { new Guid("40000000-0000-0000-0000-000000000002"), "BORROWED", true, "Borrowed" },
                    { new Guid("40000000-0000-0000-0000-000000000003"), "RESERVED", true, "Reserved" },
                    { new Guid("40000000-0000-0000-0000-000000000004"), "LOST", true, "Lost" },
                    { new Guid("40000000-0000-0000-0000-000000000005"), "DAMAGED", true, "Damaged" },
                    { new Guid("40000000-0000-0000-0000-000000000006"), "UNDER_REPAIR", true, "Under Repair" },
                    { new Guid("40000000-0000-0000-0000-000000000007"), "DISPOSED", true, "Disposed" }
                });

            migrationBuilder.InsertData(
                table: "ItemConditions",
                columns: new[] { "Id", "Code", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("50000000-0000-0000-0000-000000000001"), "GOOD", null, true, "Good" },
                    { new Guid("50000000-0000-0000-0000-000000000002"), "NEW", null, true, "New" },
                    { new Guid("50000000-0000-0000-0000-000000000003"), "FAIR", null, true, "Fair" },
                    { new Guid("50000000-0000-0000-0000-000000000004"), "DAMAGED", null, true, "Damaged" }
                });

            migrationBuilder.InsertData(
                table: "ItemTypes",
                columns: new[] { "Id", "Code", "CreatedAt", "CreatedBy", "Description", "IsActive", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), "BOOK", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Printed or electronic book", true, "Book", null, null },
                    { new Guid("10000000-0000-0000-0000-000000000002"), "DVD", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "DVD media", true, "DVD", null, null },
                    { new Guid("10000000-0000-0000-0000-000000000003"), "EQUIPMENT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Loanable equipment", true, "Equipment", null, null }
                });

            migrationBuilder.InsertData(
                table: "Languages",
                columns: new[] { "Id", "Code", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("30000000-0000-0000-0000-000000000001"), "EN", true, "English" },
                    { new Guid("30000000-0000-0000-0000-000000000002"), "MS", true, "Malay" }
                });

            migrationBuilder.InsertData(
                table: "LibraryBranches",
                columns: new[] { "Id", "Address", "Email", "IsActive", "Name", "Phone" },
                values: new object[] { new Guid("60000000-0000-0000-0000-000000000001"), "Main Campus", "library@example.com", true, "Main Library", null });

            migrationBuilder.InsertData(
                table: "LoanStatuses",
                columns: new[] { "Id", "Code", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("80000000-0000-0000-0000-000000000001"), "ACTIVE", true, "Active" },
                    { new Guid("80000000-0000-0000-0000-000000000002"), "RETURNED", true, "Returned" },
                    { new Guid("80000000-0000-0000-0000-000000000003"), "OVERDUE", true, "Overdue" },
                    { new Guid("80000000-0000-0000-0000-000000000004"), "LOST", true, "Lost" },
                    { new Guid("80000000-0000-0000-0000-000000000005"), "CANCELLED", true, "Cancelled" }
                });

            migrationBuilder.InsertData(
                table: "ReservationStatuses",
                columns: new[] { "Id", "Code", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("90000000-0000-0000-0000-000000000001"), "WAITING", true, "Waiting" },
                    { new Guid("90000000-0000-0000-0000-000000000002"), "READY_FOR_PICKUP", true, "Ready for Pickup" },
                    { new Guid("90000000-0000-0000-0000-000000000003"), "FULFILLED", true, "Fulfilled" },
                    { new Guid("90000000-0000-0000-0000-000000000004"), "CANCELLED", true, "Cancelled" },
                    { new Guid("90000000-0000-0000-0000-000000000005"), "EXPIRED", true, "Expired" }
                });

            migrationBuilder.InsertData(
                table: "ItemAttributeDefinitions",
                columns: new[] { "Id", "AppliesTo", "Code", "DataType", "Description", "IsActive", "IsFilterable", "IsRequired", "IsSearchable", "ItemTypeId", "Name", "SortOrder" },
                values: new object[,]
                {
                    { new Guid("a0000000-0000-0000-0000-000000000001"), "CatalogItem", "ISBN", "String", null, true, true, true, true, new Guid("10000000-0000-0000-0000-000000000001"), "ISBN", 1 },
                    { new Guid("a0000000-0000-0000-0000-000000000002"), "CatalogItem", "AUTHOR", "String", null, true, true, true, true, new Guid("10000000-0000-0000-0000-000000000001"), "Author", 2 }
                });

            migrationBuilder.InsertData(
                table: "MembershipTypes",
                columns: new[] { "Id", "BorrowingPolicyId", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("71000000-0000-0000-0000-000000000001"), new Guid("70000000-0000-0000-0000-000000000001"), "Student membership", true, "Student" },
                    { new Guid("71000000-0000-0000-0000-000000000002"), new Guid("70000000-0000-0000-0000-000000000001"), "Public membership", true, "Public" }
                });

            migrationBuilder.InsertData(
                table: "ShelfLocations",
                columns: new[] { "Id", "Floor", "LibraryBranchId", "Rack", "Remarks", "Section", "Shelf" },
                values: new object[] { new Guid("61000000-0000-0000-0000-000000000001"), "Ground", new Guid("60000000-0000-0000-0000-000000000001"), "A", null, "General", "1" });

            migrationBuilder.CreateIndex(
                name: "IX_CatalogItems_CategoryId",
                table: "CatalogItems",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CatalogItems_ItemTypeId",
                table: "CatalogItems",
                column: "ItemTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CatalogItems_LanguageId",
                table: "CatalogItems",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_CatalogItems_PublisherId",
                table: "CatalogItems",
                column: "PublisherId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_ParentCategoryId",
                table: "Categories",
                column: "ParentCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Charges_MemberId",
                table: "Charges",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_Barcode",
                table: "InventoryItems",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_CatalogItemId",
                table: "InventoryItems",
                column: "CatalogItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_InventoryStatusId",
                table: "InventoryItems",
                column: "InventoryStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_ItemConditionId",
                table: "InventoryItems",
                column: "ItemConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_LibraryBranchId",
                table: "InventoryItems",
                column: "LibraryBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_ShelfLocationId",
                table: "InventoryItems",
                column: "ShelfLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStatuses_Code",
                table: "InventoryStatuses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_CurrentStatusId",
                table: "InventoryTransactions",
                column: "CurrentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_InventoryItemId",
                table: "InventoryTransactions",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_PreviousStatusId",
                table: "InventoryTransactions",
                column: "PreviousStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemAttributeDefinitions_ItemTypeId_Code",
                table: "ItemAttributeDefinitions",
                columns: new[] { "ItemTypeId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemAttributeOptions_ItemAttributeDefinitionId_Value",
                table: "ItemAttributeOptions",
                columns: new[] { "ItemAttributeDefinitionId", "Value" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemAttributeValues_CatalogItemId",
                table: "ItemAttributeValues",
                column: "CatalogItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemAttributeValues_InventoryItemId",
                table: "ItemAttributeValues",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemAttributeValues_ItemAttributeDefinitionId_CatalogItemId",
                table: "ItemAttributeValues",
                columns: new[] { "ItemAttributeDefinitionId", "CatalogItemId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemAttributeValues_ItemAttributeDefinitionId_InventoryItemId",
                table: "ItemAttributeValues",
                columns: new[] { "ItemAttributeDefinitionId", "InventoryItemId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemConditions_Code",
                table: "ItemConditions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemTypes_Code",
                table: "ItemTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Languages_Code",
                table: "Languages",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoanRenewals_LoanId_RenewalNo",
                table: "LoanRenewals",
                columns: new[] { "LoanId", "RenewalNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Loans_InventoryItemId_ReturnedDate",
                table: "Loans",
                columns: new[] { "InventoryItemId", "ReturnedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Loans_LoanStatusId",
                table: "Loans",
                column: "LoanStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Loans_MemberId_ReturnedDate",
                table: "Loans",
                columns: new[] { "MemberId", "ReturnedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_LoanStatuses_Code",
                table: "LoanStatuses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_Email",
                table: "Members",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_MemberNo",
                table: "Members",
                column: "MemberNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_MembershipTypeId",
                table: "Members",
                column: "MembershipTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MembershipTypes_BorrowingPolicyId",
                table: "MembershipTypes",
                column: "BorrowingPolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_ChargeId",
                table: "Payments",
                column: "ChargeId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CatalogItemId_QueueNumber",
                table: "Reservations",
                columns: new[] { "CatalogItemId", "QueueNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_MemberId",
                table: "Reservations",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_ReservationStatusId",
                table: "Reservations",
                column: "ReservationStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservationStatuses_Code",
                table: "ReservationStatuses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShelfLocations_LibraryBranchId",
                table: "ShelfLocations",
                column: "LibraryBranchId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryTransactions");

            migrationBuilder.DropTable(
                name: "ItemAttributeOptions");

            migrationBuilder.DropTable(
                name: "ItemAttributeValues");

            migrationBuilder.DropTable(
                name: "LoanRenewals");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "ItemAttributeDefinitions");

            migrationBuilder.DropTable(
                name: "Loans");

            migrationBuilder.DropTable(
                name: "Charges");

            migrationBuilder.DropTable(
                name: "ReservationStatuses");

            migrationBuilder.DropTable(
                name: "InventoryItems");

            migrationBuilder.DropTable(
                name: "LoanStatuses");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "CatalogItems");

            migrationBuilder.DropTable(
                name: "InventoryStatuses");

            migrationBuilder.DropTable(
                name: "ItemConditions");

            migrationBuilder.DropTable(
                name: "ShelfLocations");

            migrationBuilder.DropTable(
                name: "MembershipTypes");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "ItemTypes");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.DropTable(
                name: "Publishers");

            migrationBuilder.DropTable(
                name: "LibraryBranches");

            migrationBuilder.DropTable(
                name: "BorrowingPolicies");
        }
    }
}
