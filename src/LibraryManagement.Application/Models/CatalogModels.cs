using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Application.Models;

public sealed record ItemTypeDto(
    Guid Id, string Code, string Name, string? Description, bool IsActive);
public sealed record CreateItemTypeRequest(string Code, string Name, string? Description);
public sealed record UpdateItemTypeRequest(string Code, string Name, string? Description);

public sealed record CatalogItemDto(
    Guid Id, Guid ItemTypeId, string ItemType, Guid CategoryId,
    Guid? PublisherId, Guid LanguageId, string Title, string? Subtitle,
    string? Description, string? ImageUrl, DateOnly? PublishedDate,
    bool IsLoanable, bool IsReferenceOnly, bool IsActive,
    IReadOnlyCollection<AttributeValueDto> Attributes);

public sealed record CreateCatalogItemRequest(
    Guid ItemTypeId, Guid CategoryId, Guid? PublisherId, Guid LanguageId,
    string Title, string? Subtitle, string? Description, string? ImageUrl,
    DateOnly? PublishedDate, bool IsLoanable, bool IsReferenceOnly);

public sealed record UpdateCatalogItemRequest(
    Guid ItemTypeId, Guid CategoryId, Guid? PublisherId, Guid LanguageId,
    string Title, string? Subtitle, string? Description, string? ImageUrl,
    DateOnly? PublishedDate, bool IsLoanable, bool IsReferenceOnly);

public sealed record CatalogQuery(string? Search, Guid? ItemTypeId, int Page = 1, int PageSize = 20);

public sealed record AttributeDefinitionDto(
    Guid Id, Guid ItemTypeId, string Code, string Name, string? Description,
    AttributeDataType DataType, AttributeAppliesTo AppliesTo, bool IsRequired,
    bool IsSearchable, bool IsFilterable, int SortOrder);

public sealed record CreateAttributeDefinitionRequest(
    Guid ItemTypeId, string Code, string Name, string? Description,
    AttributeDataType DataType, AttributeAppliesTo AppliesTo, bool IsRequired,
    bool IsSearchable, bool IsFilterable, int SortOrder);
