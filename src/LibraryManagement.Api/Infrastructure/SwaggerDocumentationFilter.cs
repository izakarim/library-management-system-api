using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace LibraryManagement.Api.Infrastructure;

public sealed class SwaggerDocumentationFilter : IOperationFilter
{
    private sealed record OperationDoc(
        string Summary,
        string Description,
        string? RequestExample = null,
        string? ResponseExample = null,
        string SuccessCode = "200",
        string SuccessDescription = "Request completed successfully.");

    private static readonly IReadOnlyDictionary<string, OperationDoc> Documentation =
        new Dictionary<string, OperationDoc>(StringComparer.OrdinalIgnoreCase)
        {
            ["GET api/item-types"] = new(
                "List item types",
                "Returns all generic item classifications, such as Book, DVD, and Equipment.",
                ResponseExample: Examples.ItemTypes),
            ["GET api/item-types/{id}"] = new(
                "Get an item type",
                "Returns one item type by GUID.",
                ResponseExample: Examples.ItemType),
            ["POST api/item-types"] = new(
                "Create an item type",
                "Creates a reusable item classification. `code` must be unique.",
                Examples.CreateItemType, Examples.ItemType, "201", "Item type created."),
            ["PUT api/item-types/{id}"] = new(
                "Update an item type",
                "Replaces the editable code, name, and description.",
                Examples.CreateItemType, SuccessCode: "204", SuccessDescription: "Item type updated."),
            ["DELETE api/item-types/{id}"] = new(
                "Deactivate an item type",
                "Soft-deactivates the item type; historical data is preserved.",
                SuccessCode: "204", SuccessDescription: "Item type deactivated."),

            ["GET api/catalog-items"] = new(
                "Search catalog items",
                "Returns a paginated catalog. `search` matches title or subtitle; `itemTypeId` filters by classification. `pageSize` is limited to 100.",
                ResponseExample: Examples.CatalogPage),
            ["GET api/catalog-items/{id}"] = new(
                "Get a catalog item",
                "Returns catalog metadata and all catalog-level dynamic attributes.",
                ResponseExample: Examples.CatalogItem),
            ["POST api/catalog-items"] = new(
                "Create a catalog item",
                "Creates descriptive catalog metadata. A catalog item is a title/model, not a physical copy.",
                Examples.CreateCatalogItem, Examples.CatalogItem, "201", "Catalog item created."),
            ["PUT api/catalog-items/{id}"] = new(
                "Update a catalog item",
                "Replaces editable catalog metadata while retaining inventory, loans, and attributes.",
                Examples.CreateCatalogItem, SuccessCode: "204", SuccessDescription: "Catalog item updated."),
            ["DELETE api/catalog-items/{id}"] = new(
                "Deactivate a catalog item",
                "Soft-deactivates a catalog item. Existing inventory and history remain available.",
                SuccessCode: "204", SuccessDescription: "Catalog item deactivated."),
            ["POST api/catalog-items/{id}/attributes"] = new(
                "Set catalog-level attributes",
                "Replaces the complete catalog-level attribute set. Values must match the definition data type and include every required definition.",
                Examples.CatalogAttributes, SuccessCode: "204", SuccessDescription: "Attributes replaced."),

            ["GET api/inventory-items"] = new(
                "Search physical inventory",
                "Returns physical copies/assets. Filter by barcode/title search, catalog item, or inventory status code.",
                ResponseExample: Examples.InventoryPage),
            ["GET api/inventory-items/{id}"] = new(
                "Get an inventory item",
                "Returns one physical copy or asset, including status and inventory-level attributes.",
                ResponseExample: Examples.InventoryItem),
            ["POST api/inventory-items"] = new(
                "Add a physical inventory item",
                "Creates an AVAILABLE physical copy and automatically records a PURCHASE inventory transaction.",
                Examples.CreateInventoryItem, Examples.InventoryItem, "201", "Inventory item created."),
            ["PUT api/inventory-items/{id}"] = new(
                "Update inventory metadata",
                "Updates location, barcode, condition, acquisition, and remarks. Use the status endpoint for lifecycle changes.",
                Examples.UpdateInventoryItem, SuccessCode: "204", SuccessDescription: "Inventory item updated."),
            ["PATCH api/inventory-items/{id}/status"] = new(
                "Change inventory status",
                "Changes lifecycle status and records an audit transaction. Borrow, return, and purchase must use their dedicated workflows.",
                Examples.ChangeInventoryStatus, SuccessCode: "204", SuccessDescription: "Status changed and transaction recorded."),
            ["GET api/inventory-items/{id}/transactions"] = new(
                "Get inventory audit history",
                "Returns newest-first status and movement transactions for a physical item.",
                ResponseExample: Examples.InventoryTransactions),
            ["POST api/inventory-items/{id}/attributes"] = new(
                "Set inventory-level attributes",
                "Replaces the complete physical-item attribute set using definitions whose `appliesTo` is `InventoryItem`.",
                Examples.InventoryAttributes, SuccessCode: "204", SuccessDescription: "Attributes replaced."),

            ["GET api/members"] = new(
                "Search members",
                "Returns paginated members. Search matches member number, name, or email; status accepts Active, Suspended, or Expired.",
                ResponseExample: Examples.MemberPage),
            ["GET api/members/{id}"] = new(
                "Get a member",
                "Returns one member and their membership classification.",
                ResponseExample: Examples.Member),
            ["POST api/members"] = new(
                "Register a member",
                "Creates an active member. Member number and email must be unique.",
                Examples.CreateMember, Examples.Member, "201", "Member registered."),
            ["PUT api/members/{id}"] = new(
                "Update a member",
                "Updates membership type, personal details, contact information, and expiry date.",
                Examples.UpdateMember, SuccessCode: "204", SuccessDescription: "Member updated."),
            ["DELETE api/members/{id}"] = new(
                "Deactivate a member",
                "Soft-deactivates the member by setting status to Expired. Loan and payment history is preserved.",
                SuccessCode: "204", SuccessDescription: "Member deactivated."),

            ["POST api/loans/borrow"] = new(
                "Borrow an inventory item",
                "Atomically validates member eligibility, policy loan limit, catalog loanability, and AVAILABLE inventory; then creates the loan and BORROW transaction.",
                Examples.Borrow, Examples.Loan),
            ["POST api/loans/return"] = new(
                "Return or close a loan",
                "Closes an active loan. Normal returns make inventory AVAILABLE; Damaged and Lost outcomes update status and audit history. Late returns create a capped overdue charge.",
                Examples.Return, Examples.ReturnedLoan),
            ["POST api/loans/{id}/renew"] = new(
                "Renew an active loan",
                "Extends the due date using the borrowing policy. Overdue loans, exhausted renewal limits, disabled renewal, and another member's reservation are rejected.",
                Examples.Renew, Examples.RenewedLoan),
            ["GET api/loans/{id}"] = new(
                "Get a loan",
                "Returns loan, member, inventory, status, dates, and renewal count.",
                ResponseExample: Examples.Loan),
            ["GET api/loans/member/{memberId}"] = new(
                "Get a member's loans",
                "Returns all loans for a member, newest first.",
                ResponseExample: Examples.Loans),
            ["GET api/loans/overdue"] = new(
                "List overdue loans",
                "Returns open loans whose due date is before the current UTC time.",
                ResponseExample: Examples.Loans),

            ["POST api/reservations"] = new(
                "Reserve a catalog item",
                "Creates a catalog-level reservation with the next queue number and policy-derived expiry date.",
                Examples.CreateReservation, Examples.Reservation),
            ["GET api/reservations/member/{memberId}"] = new(
                "Get a member's reservations",
                "Returns all reservations placed by a member, newest first.",
                ResponseExample: Examples.Reservations),
            ["PATCH api/reservations/{id}/cancel"] = new(
                "Cancel a reservation",
                "Cancels a reservation unless it is already cancelled or fulfilled.",
                SuccessCode: "204", SuccessDescription: "Reservation cancelled."),

            ["GET api/fines/member/{memberId}"] = new(
                "Get a member's overdue fines",
                "Returns overdue-fine Charge records, including original, paid, and outstanding amounts.",
                ResponseExample: Examples.Fines),
            ["POST api/fines/{id}/pay"] = new(
                "Pay an overdue fine",
                "Creates a payment against an overdue-fine charge. Partial payment is supported; overpayment is rejected.",
                Examples.PayFine, Examples.Payment),

            ["GET api/item-attribute-definitions"] = new(
                "List dynamic attribute definitions",
                "Returns active typed attribute definitions for all item types.",
                ResponseExample: Examples.AttributeDefinitions),
            ["POST api/item-attribute-definitions"] = new(
                "Create a dynamic attribute definition",
                "Defines a typed catalog- or inventory-level attribute for one item type.",
                Examples.CreateAttributeDefinition, Examples.AttributeDefinition)
        };

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var path = context.ApiDescription.RelativePath?.Split('?')[0] ?? string.Empty;
        var method = context.ApiDescription.HttpMethod ?? string.Empty;
        if (!Documentation.TryGetValue($"{method} {path}", out var doc)) return;

        operation.Summary = doc.Summary;
        operation.Description = doc.Description;
        operation.OperationId = $"{context.MethodInfo.DeclaringType?.Name.Replace("Controller", string.Empty)}_{context.MethodInfo.Name}";

        if (doc.RequestExample is not null && operation.RequestBody?.Content is not null)
        {
            foreach (var mediaType in operation.RequestBody.Content.Values)
                mediaType.Example = JsonNode.Parse(doc.RequestExample);
        }

        EnsureSuccessResponse(operation, doc);
        AddErrorResponse(operation, context, "400", "Validation failed", Examples.ValidationProblem);
        AddErrorResponse(operation, context, "404", "Resource not found", Examples.NotFoundProblem);
        AddErrorResponse(operation, context, "409", "Duplicate or concurrency conflict", Examples.ConflictProblem);
        AddErrorResponse(operation, context, "422", "Business rule violation", Examples.BusinessProblem);
        AddErrorResponse(operation, context, "500", "Unexpected server error", Examples.ServerProblem);
    }

    private static void EnsureSuccessResponse(
        OpenApiOperation operation, OperationDoc doc)
    {
        var responses = operation.Responses ??= new OpenApiResponses();
        if (!responses.TryGetValue(doc.SuccessCode, out var response) ||
            response is not OpenApiResponse concreteResponse)
        {
            if (doc.SuccessCode != "204" &&
                responses.TryGetValue("200", out var generatedResponse) &&
                generatedResponse is OpenApiResponse generatedConcrete)
            {
                concreteResponse = generatedConcrete;
            }
            else
            {
                concreteResponse = new OpenApiResponse();
            }
            responses[doc.SuccessCode] = concreteResponse;
        }
        if (doc.SuccessCode != "200") responses.Remove("200");
        concreteResponse.Description = doc.SuccessDescription;
        if (doc.ResponseExample is null || doc.SuccessCode == "204") return;

        var content = concreteResponse.Content;
        if (content is null)
        {
            concreteResponse = new OpenApiResponse
            {
                Description = doc.SuccessDescription,
                Content = new Dictionary<string, OpenApiMediaType>()
            };
            responses[doc.SuccessCode] = concreteResponse;
            content = concreteResponse.Content;
        }
        if (!content.TryGetValue("application/json", out var mediaType))
        {
            mediaType = new OpenApiMediaType();
            content["application/json"] = mediaType;
        }
        mediaType.Example = JsonNode.Parse(doc.ResponseExample);
    }

    private static void AddErrorResponse(
        OpenApiOperation operation,
        OperationFilterContext context,
        string statusCode,
        string description,
        string example)
    {
        var schema = context.SchemaGenerator.GenerateSchema(typeof(ProblemDetails), context.SchemaRepository);
        var responses = operation.Responses ??= new OpenApiResponses();
        responses[statusCode] = new OpenApiResponse
        {
            Description = description,
            Content = new Dictionary<string, OpenApiMediaType>
            {
                ["application/problem+json"] = new()
                {
                    Schema = schema,
                    Example = JsonNode.Parse(example)
                }
            }
        };
    }

    private static class Examples
    {
        public const string CreateItemType = """{"code":"BOARD_GAME","name":"Board Game","description":"Loanable tabletop games"}""";
        public const string ItemType = """{"id":"10000000-0000-0000-0000-000000000001","code":"BOOK","name":"Book","description":"Printed or electronic book","isActive":true}""";
        public const string ItemTypes = """[{"id":"10000000-0000-0000-0000-000000000001","code":"BOOK","name":"Book","description":"Printed or electronic book","isActive":true},{"id":"10000000-0000-0000-0000-000000000002","code":"DVD","name":"DVD","description":"DVD media","isActive":true}]""";

        public const string CreateCatalogItem = """{"itemTypeId":"10000000-0000-0000-0000-000000000001","categoryId":"20000000-0000-0000-0000-000000000001","publisherId":null,"languageId":"30000000-0000-0000-0000-000000000001","title":"Clean Architecture","subtitle":"A Craftsman's Guide to Software Structure and Design","description":"Software architecture reference","imageUrl":"https://example.com/clean-architecture.jpg","publishedDate":"2017-09-20","isLoanable":true,"isReferenceOnly":false}""";
        public const string CatalogItem = """{"id":"b1000000-0000-0000-0000-000000000001","itemTypeId":"10000000-0000-0000-0000-000000000001","itemType":"Book","categoryId":"20000000-0000-0000-0000-000000000001","publisherId":null,"languageId":"30000000-0000-0000-0000-000000000001","title":"Clean Architecture","subtitle":"A Craftsman's Guide to Software Structure and Design","description":"Software architecture reference","imageUrl":"https://example.com/clean-architecture.jpg","publishedDate":"2017-09-20","isLoanable":true,"isReferenceOnly":false,"isActive":true,"attributes":[{"definitionId":"a0000000-0000-0000-0000-000000000001","code":"ISBN","name":"ISBN","value":"9780134494166"}]}""";
        public const string CatalogPage = """{"items":[{"id":"b1000000-0000-0000-0000-000000000001","itemTypeId":"10000000-0000-0000-0000-000000000001","itemType":"Book","categoryId":"20000000-0000-0000-0000-000000000001","publisherId":null,"languageId":"30000000-0000-0000-0000-000000000001","title":"Clean Architecture","subtitle":"A Craftsman's Guide to Software Structure and Design","description":"Software architecture reference","imageUrl":null,"publishedDate":"2017-09-20","isLoanable":true,"isReferenceOnly":false,"isActive":true,"attributes":[]}],"page":1,"pageSize":20,"totalCount":1}""";
        public const string CatalogAttributes = """[{"definitionId":"a0000000-0000-0000-0000-000000000001","valueString":"9780134494166","valueNumber":null,"valueDecimal":null,"valueDate":null,"valueBoolean":null},{"definitionId":"a0000000-0000-0000-0000-000000000002","valueString":"Robert C. Martin","valueNumber":null,"valueDecimal":null,"valueDate":null,"valueBoolean":null}]""";

        public const string CreateInventoryItem = """{"catalogItemId":"b1000000-0000-0000-0000-000000000001","libraryBranchId":"60000000-0000-0000-0000-000000000001","shelfLocationId":"61000000-0000-0000-0000-000000000001","barcode":"LIB-BOOK-0001","serialNumber":null,"itemConditionId":"50000000-0000-0000-0000-000000000001","purchaseDate":"2026-01-15","purchasePrice":59.90,"remarks":"Donated copy"}""";
        public const string UpdateInventoryItem = """{"libraryBranchId":"60000000-0000-0000-0000-000000000001","shelfLocationId":"61000000-0000-0000-0000-000000000001","barcode":"LIB-BOOK-0001","serialNumber":null,"itemConditionId":"50000000-0000-0000-0000-000000000001","purchaseDate":"2026-01-15","purchasePrice":59.90,"remarks":"Moved to general shelf"}""";
        public const string ChangeInventoryStatus = """{"statusCode":"DAMAGED","transactionType":"Damaged","remarks":"Cover torn during inspection","changedBy":"librarian@example.com"}""";
        public const string InventoryItem = """{"id":"c1000000-0000-0000-0000-000000000001","catalogItemId":"b1000000-0000-0000-0000-000000000001","catalogTitle":"Clean Architecture","libraryBranchId":"60000000-0000-0000-0000-000000000001","shelfLocationId":"61000000-0000-0000-0000-000000000001","barcode":"LIB-BOOK-0001","serialNumber":null,"status":"AVAILABLE","itemConditionId":"50000000-0000-0000-0000-000000000001","purchaseDate":"2026-01-15","purchasePrice":59.90,"remarks":"Donated copy","isActive":true,"attributes":[]}""";
        public const string InventoryPage = """{"items":[{"id":"c1000000-0000-0000-0000-000000000001","catalogItemId":"b1000000-0000-0000-0000-000000000001","catalogTitle":"Clean Architecture","libraryBranchId":"60000000-0000-0000-0000-000000000001","shelfLocationId":"61000000-0000-0000-0000-000000000001","barcode":"LIB-BOOK-0001","serialNumber":null,"status":"AVAILABLE","itemConditionId":"50000000-0000-0000-0000-000000000001","purchaseDate":"2026-01-15","purchasePrice":59.90,"remarks":null,"isActive":true,"attributes":[]}],"page":1,"pageSize":20,"totalCount":1}""";
        public const string InventoryTransactions = """[{"id":"d1000000-0000-0000-0000-000000000001","transactionType":"Purchase","previousStatus":"AVAILABLE","currentStatus":"AVAILABLE","referenceId":null,"referenceType":null,"remarks":"Inventory item acquired","createdBy":"system","createdAt":"2026-01-15T08:00:00Z"}]""";
        public const string InventoryAttributes = """[{"definitionId":"a1000000-0000-0000-0000-000000000001","valueString":"SN-LAPTOP-001","valueNumber":null,"valueDecimal":null,"valueDate":null,"valueBoolean":null}]""";

        public const string CreateMember = """{"membershipTypeId":"71000000-0000-0000-0000-000000000001","memberNo":"M-2026-0001","firstName":"Aisha","lastName":"Rahman","email":"aisha@example.com","phone":"+60123456789","address":"Kuala Lumpur","joinedDate":"2026-01-01","expiredDate":"2027-01-01"}""";
        public const string UpdateMember = """{"membershipTypeId":"71000000-0000-0000-0000-000000000001","firstName":"Aisha","lastName":"Rahman","email":"aisha@example.com","phone":"+60123456789","address":"Selangor","expiredDate":"2027-01-01"}""";
        public const string Member = """{"id":"e1000000-0000-0000-0000-000000000001","membershipTypeId":"71000000-0000-0000-0000-000000000001","membershipType":"Student","memberNo":"M-2026-0001","firstName":"Aisha","lastName":"Rahman","email":"aisha@example.com","phone":"+60123456789","address":"Kuala Lumpur","joinedDate":"2026-01-01","expiredDate":"2027-01-01","status":"Active"}""";
        public const string MemberPage = """{"items":[{"id":"e1000000-0000-0000-0000-000000000001","membershipTypeId":"71000000-0000-0000-0000-000000000001","membershipType":"Student","memberNo":"M-2026-0001","firstName":"Aisha","lastName":"Rahman","email":"aisha@example.com","phone":"+60123456789","address":"Kuala Lumpur","joinedDate":"2026-01-01","expiredDate":"2027-01-01","status":"Active"}],"page":1,"pageSize":20,"totalCount":1}""";

        public const string Borrow = """{"memberId":"e1000000-0000-0000-0000-000000000001","inventoryItemId":"c1000000-0000-0000-0000-000000000001","remarks":"Issued at main counter","performedBy":"librarian@example.com"}""";
        public const string Return = """{"loanId":"f1000000-0000-0000-0000-000000000001","outcome":"Normal","remarks":"Returned in good condition","performedBy":"librarian@example.com"}""";
        public const string Renew = """{"renewedBy":"librarian@example.com"}""";
        public const string Loan = """{"id":"f1000000-0000-0000-0000-000000000001","inventoryItemId":"c1000000-0000-0000-0000-000000000001","barcode":"LIB-BOOK-0001","memberId":"e1000000-0000-0000-0000-000000000001","memberNo":"M-2026-0001","borrowedDate":"2026-07-06T08:00:00Z","dueDate":"2026-07-20T08:00:00Z","returnedDate":null,"status":"ACTIVE","renewalCount":0,"remarks":"Issued at main counter"}""";
        public const string ReturnedLoan = """{"id":"f1000000-0000-0000-0000-000000000001","inventoryItemId":"c1000000-0000-0000-0000-000000000001","barcode":"LIB-BOOK-0001","memberId":"e1000000-0000-0000-0000-000000000001","memberNo":"M-2026-0001","borrowedDate":"2026-07-06T08:00:00Z","dueDate":"2026-07-20T08:00:00Z","returnedDate":"2026-07-18T09:30:00Z","status":"RETURNED","renewalCount":0,"remarks":"Returned in good condition"}""";
        public const string RenewedLoan = """{"id":"f1000000-0000-0000-0000-000000000001","inventoryItemId":"c1000000-0000-0000-0000-000000000001","barcode":"LIB-BOOK-0001","memberId":"e1000000-0000-0000-0000-000000000001","memberNo":"M-2026-0001","borrowedDate":"2026-07-06T08:00:00Z","dueDate":"2026-08-03T08:00:00Z","returnedDate":null,"status":"ACTIVE","renewalCount":1,"remarks":null}""";
        public const string Loans = "[" + Loan + "]";

        public const string CreateReservation = """{"catalogItemId":"b1000000-0000-0000-0000-000000000001","memberId":"e1000000-0000-0000-0000-000000000001","remarks":"Notify by email"}""";
        public const string Reservation = """{"id":"11000000-0000-0000-0000-000000000001","catalogItemId":"b1000000-0000-0000-0000-000000000001","catalogTitle":"Clean Architecture","memberId":"e1000000-0000-0000-0000-000000000001","queueNumber":1,"reservedDate":"2026-07-06T08:00:00Z","expiryDate":"2026-07-09T08:00:00Z","status":"WAITING","remarks":"Notify by email"}""";
        public const string Reservations = "[" + Reservation + "]";

        public const string PayFine = """{"amount":5.00,"paymentMethod":"Cash","referenceNo":"RCPT-1001","paidBy":"cashier@example.com"}""";
        public const string Payment = """{"id":"12000000-0000-0000-0000-000000000001","chargeId":"13000000-0000-0000-0000-000000000001","amount":5.00,"paymentMethod":"Cash","referenceNo":"RCPT-1001","paidAt":"2026-07-06T08:30:00Z","paidBy":"cashier@example.com"}""";
        public const string Fines = """[{"id":"13000000-0000-0000-0000-000000000001","memberId":"e1000000-0000-0000-0000-000000000001","loanId":"f1000000-0000-0000-0000-000000000001","amount":8.00,"paidAmount":5.00,"outstandingAmount":3.00,"status":"PartiallyPaid","createdAt":"2026-07-06T08:00:00Z"}]""";

        public const string CreateAttributeDefinition = """{"itemTypeId":"10000000-0000-0000-0000-000000000003","code":"SERIAL_NUMBER","name":"Serial Number","description":"Manufacturer serial number","dataType":"String","appliesTo":"InventoryItem","isRequired":true,"isSearchable":true,"isFilterable":false,"sortOrder":1}""";
        public const string AttributeDefinition = """{"id":"a1000000-0000-0000-0000-000000000001","itemTypeId":"10000000-0000-0000-0000-000000000003","code":"SERIAL_NUMBER","name":"Serial Number","description":"Manufacturer serial number","dataType":"String","appliesTo":"InventoryItem","isRequired":true,"isSearchable":true,"isFilterable":false,"sortOrder":1}""";
        public const string AttributeDefinitions = "[" + AttributeDefinition + "]";

        public const string ValidationProblem = """{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"Validation failed","status":400,"detail":"One or more validation errors occurred.","instance":"/api/members","traceId":"00-example-trace-id","errors":{"Email":["'Email' is not a valid email address."]}}""";
        public const string NotFoundProblem = """{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Resource not found","status":404,"detail":"CatalogItem 'b1000000-0000-0000-0000-000000000099' was not found.","traceId":"00-example-trace-id"}""";
        public const string ConflictProblem = """{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.10","title":"Conflict","status":409,"detail":"Barcode 'LIB-BOOK-0001' already exists.","traceId":"00-example-trace-id"}""";
        public const string BusinessProblem = """{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.21","title":"Business rule violation","status":422,"detail":"Member has reached the maximum loan limit.","traceId":"00-example-trace-id"}""";
        public const string ServerProblem = """{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"Unexpected error","status":500,"detail":"An unexpected error occurred.","traceId":"00-example-trace-id"}""";
    }
}
