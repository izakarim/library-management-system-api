# Library Management System REST API

A .NET 10 assessment project demonstrating a generic library catalog and circulation API. The design supports books, media, equipment, and future item types without adding a table for each type.

## Architecture

```text
LibraryManagement.Api
        |
        v
LibraryManagement.Application
        |
        v
LibraryManagement.Domain
        ^
        |
LibraryManagement.Infrastructure
```

- **Domain** contains the 24 entities, enums, business exceptions, and behavior such as `Loan.Renew`, `Loan.Return`, `Charge.Pay`, and inventory state changes.
- **Application** contains DTOs, validators, repository contracts, use-case services, and async LINQ queries.
- **Infrastructure** contains MySQL EF Core persistence, entity configurations, repositories, transactions, and seed data.
- **API** contains thin controllers, Swagger configuration, request validation, and global RFC 7807 error handling.

The API uses `Charge` as the persistent financial model. An overdue fine is a charge with `ChargeType.OverdueFine`; `/api/fines` is a convenient API façade. Payments remain reusable for future damage, lost-item, or membership charges.

## Data model

```mermaid
erDiagram
    ItemType ||--o{ CatalogItem : classifies
    ItemType ||--o{ ItemAttributeDefinition : defines
    Category ||--o{ CatalogItem : groups
    Publisher ||--o{ CatalogItem : publishes
    Language ||--o{ CatalogItem : describes
    CatalogItem ||--o{ InventoryItem : has
    CatalogItem ||--o{ Reservation : reserved_as
    LibraryBranch ||--o{ ShelfLocation : contains
    LibraryBranch ||--o{ InventoryItem : owns
    ShelfLocation ||--o{ InventoryItem : stores
    InventoryStatus ||--o{ InventoryItem : status
    ItemCondition ||--o{ InventoryItem : condition
    MembershipType ||--o{ Member : classifies
    BorrowingPolicy ||--o{ MembershipType : governs
    Member ||--o{ Loan : borrows
    InventoryItem ||--o{ Loan : loaned_as
    Loan ||--o{ LoanRenewal : renewed
    Member ||--o{ Reservation : places
    Member ||--o{ Charge : owes
    Charge ||--o{ Payment : receives
    ItemAttributeDefinition ||--o{ ItemAttributeOption : offers
    ItemAttributeDefinition ||--o{ ItemAttributeValue : values
    CatalogItem ||--o{ ItemAttributeValue : catalog_values
    InventoryItem ||--o{ ItemAttributeValue : inventory_values
    InventoryItem ||--o{ InventoryTransaction : audited_by
```

`ItemAttributeValue` has a database check constraint requiring exactly one owner: either `CatalogItemId` or `InventoryItemId`. Attribute definitions specify the owner level and the value type.

## Main business rules

- Only active, unexpired members can borrow or reserve.
- A borrowing policy controls loan limit, duration, renewals, reservation expiry, grace period, and fine calculation.
- Only active, loanable, non-reference catalog items with `AVAILABLE` inventory can be borrowed.
- Borrow and return are atomic database transactions. Inventory concurrency tokens prevent two requests from borrowing the same copy.
- Renewal is rejected for overdue loans, exhausted renewal limits, disabled policies, or another member’s active reservation.
- Late returns create one capped `OVERDUE_FINE` charge. Each started overdue day after the grace period counts as one day.
- A damaged return records both `RETURN` and `DAMAGED` audit events. A lost outcome records `LOST`.
- Fine payments may be partial but cannot exceed the outstanding balance.
- DELETE endpoints soft-deactivate records so historical loans and audit records remain intact.
- Dynamic values must match the definition’s item type, owner level, declared data type, required state, and dropdown options.

## Endpoints

| Area | Method and route |
|---|---|
| Item types | `GET /api/item-types` |
| | `GET /api/item-types/{id}` |
| | `POST /api/item-types` |
| | `PUT /api/item-types/{id}` |
| | `DELETE /api/item-types/{id}` |
| Catalog | `GET /api/catalog-items` |
| | `GET /api/catalog-items/{id}` |
| | `POST /api/catalog-items` |
| | `PUT /api/catalog-items/{id}` |
| | `DELETE /api/catalog-items/{id}` |
| | `POST /api/catalog-items/{id}/attributes` |
| Inventory | `GET /api/inventory-items` |
| | `GET /api/inventory-items/{id}` |
| | `POST /api/inventory-items` |
| | `PUT /api/inventory-items/{id}` |
| | `PATCH /api/inventory-items/{id}/status` |
| | `GET /api/inventory-items/{id}/transactions` |
| | `POST /api/inventory-items/{id}/attributes` |
| Members | `GET /api/members` |
| | `GET /api/members/{id}` |
| | `POST /api/members` |
| | `PUT /api/members/{id}` |
| | `DELETE /api/members/{id}` |
| Loans | `POST /api/loans/borrow` |
| | `POST /api/loans/return` |
| | `POST /api/loans/{id}/renew` |
| | `GET /api/loans/{id}` |
| | `GET /api/loans/member/{memberId}` |
| | `GET /api/loans/overdue` |
| Reservations | `POST /api/reservations` |
| | `GET /api/reservations/member/{memberId}` |
| | `PATCH /api/reservations/{id}/cancel` |
| Fines | `GET /api/fines/member/{memberId}` |
| | `POST /api/fines/{id}/pay` |
| Attributes | `GET /api/item-attribute-definitions` |
| | `POST /api/item-attribute-definitions` |

List endpoints accept `page` and `pageSize` (default 1 and 20). Catalog supports `search` and `itemTypeId`; inventory supports `search`, `catalogItemId`, and `statusCode`; members support `search` and `status`.

## Swagger documentation

The real `src/LibraryManagement.Api/appsettings.json` is intentionally excluded from Git because it contains local database credentials. After cloning the repository, configure the connection string with .NET User Secrets:

```bash
dotnet restore

dotnet user-secrets set "ConnectionStrings:LibraryDatabase" \
  "server=localhost;port=3306;database=LibraryManagementDb;user=YOUR_USER;password=YOUR_PASSWORD" \
  --project src/LibraryManagement.Api
```

Create the database in MySQL if it does not exist:

```sql
CREATE DATABASE LibraryManagementDb
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;
```

Apply the included Code First migration:

```bash
dotnet tool install --global dotnet-ef

dotnet ef database update \
  --project src/LibraryManagement.Infrastructure \
  --startup-project src/LibraryManagement.Api
```

Launch the API in Development mode:

```bash
ASPNETCORE_ENVIRONMENT=Development \
dotnet run --project src/LibraryManagement.Api \
  --urls http://127.0.0.1:5080
```

Keep that terminal running, then open:

```text
http://127.0.0.1:5080/swagger/index.html
```

The interactive contract documents all 36 operations with:

- endpoint summaries and business-workflow descriptions;
- complete request-body examples with usable seed IDs;
- success response examples and accurate `200`, `201`, or `204` status codes;
- paginated response shapes and query-filter guidance;
- enum values for statuses, transaction types, outcomes, attribute types, and payment methods;
- RFC 7807 examples for validation (`400`), missing resources (`404`), conflicts (`409`), business rules (`422`), and unexpected errors (`500`);
- stable operation IDs suitable for OpenAPI client generation.

The raw document is available at `/swagger/v1/swagger.json`. Swagger examples are illustrative and do not insert records until **Try it out** is executed.

For CI, Docker, or another shell, provide the same secret as an environment variable instead:

```bash
export ConnectionStrings__LibraryDatabase="server=localhost;port=3306;database=LibraryManagementDb;user=YOUR_USER;password=YOUR_PASSWORD"
```

`appsettings.example.json` is included only as a reference template and contains no real credentials.

## Prerequisites and setup

Install:

- .NET 10 SDK
- MySQL 8.0 or later
- Optional: `dotnet-ef` CLI tool

Follow the commands in [Swagger documentation](#swagger-documentation) to configure the connection securely, migrate the database, and launch the API. A real connection string is not required in any committed file.

The initial MySQL migration is already included. Use `dotnet ef migrations add <Name>` only for later model changes.

Seed data includes Book, DVD, and Equipment item types; inventory, loan, and reservation statuses; item conditions; EN/MS languages; a branch and shelf; a standard borrowing policy; Student/Public memberships; and Book ISBN/Author attributes. IDs are deterministic and can be obtained from the relevant GET endpoints.

## End-to-end smoke test

With MySQL and the API running on port 5080, run:

```bash
DOTNET=dotnet ruby scripts/api-smoke-test.rb
```

The runner creates uniquely named test records and performs 60 HTTP/assertion checks across all 36 operations. It covers CRUD, search/pagination, dynamic attributes, inventory transitions and audit history, validation errors, reservations, borrowing conflicts, renewal, overdue detection, return-generated fines, and partial/full payment.

The overdue scenario uses `scripts/BackdateLoan.cs` to move only the generated smoke-test loan into the past. Never run the smoke test against a production database.

## Sample requests

Create a catalog item using IDs returned or documented by seed data:

```json
{
  "itemTypeId": "10000000-0000-0000-0000-000000000001",
  "categoryId": "20000000-0000-0000-0000-000000000001",
  "publisherId": null,
  "languageId": "30000000-0000-0000-0000-000000000001",
  "title": "Clean Architecture",
  "subtitle": null,
  "description": "Architecture reference",
  "imageUrl": null,
  "publishedDate": "2017-09-20",
  "isLoanable": true,
  "isReferenceOnly": false
}
```

Borrow:

```json
{
  "memberId": "MEMBER_GUID",
  "inventoryItemId": "INVENTORY_GUID",
  "remarks": "Issued at main counter",
  "performedBy": "librarian"
}
```

Return damaged:

```json
{
  "loanId": "LOAN_GUID",
  "outcome": "Damaged",
  "remarks": "Cover damaged during loan",
  "performedBy": "librarian"
}
```

Pay part of an overdue fine:

```json
{
  "amount": 5.00,
  "paymentMethod": "Cash",
  "referenceNo": "RCPT-1001",
  "paidBy": "member-or-cashier"
}
```

Set catalog attributes:

```json
[
  {
    "definitionId": "a0000000-0000-0000-0000-000000000001",
    "valueString": "9780134494166"
  },
  {
    "definitionId": "a0000000-0000-0000-0000-000000000002",
    "valueString": "Robert C. Martin"
  }
]
```

Unspecified typed value fields are optional and may be omitted. Exactly one value field must be supplied per attribute.

## Error format

Failures use `application/problem+json` and meaningful HTTP status codes:

- `400` validation failure
- `404` missing resource
- `409` duplicate/concurrency conflict
- `422` business-rule violation
- `500` unexpected server error

Each response includes a trace ID. Validation responses also include grouped field errors.

## Manual acceptance checklist

1. Create a member, catalog item, and inventory copy; borrow successfully and confirm a `BORROW` transaction.
2. Attempt a second borrow of the same copy and confirm rejection.
3. Use an expired member or exceed the policy loan limit and confirm borrowing is rejected.
4. Return normally and confirm the copy becomes `AVAILABLE`.
5. Return after the due date and confirm a capped overdue fine is created.
6. Pay a fine partially and then fully; confirm outstanding amount and status.
7. Renew up to the policy limit, then confirm the next renewal is rejected.
8. Place and cancel a catalog-level reservation; confirm duplicate active reservations are rejected.
9. Store valid Book attributes and reject an attribute with the wrong owner or data type.
10. Mark inventory damaged, under repair, disposed, or stock-adjusted and inspect the transaction history.

## Verification note

The solution was restored and built with .NET SDK 10.0.301 with zero warnings and errors. The initial migration was applied successfully to MySQL. The end-to-end runner completed 60 HTTP/assertion checks across all 36 API operations.
