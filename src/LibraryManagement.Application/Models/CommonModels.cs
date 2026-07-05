namespace LibraryManagement.Application.Models;

public sealed record PagedResult<T>(
    IReadOnlyCollection<T> Items, int Page, int PageSize, int TotalCount);

public sealed record AttributeValueRequest(
    Guid DefinitionId,
    string? ValueString,
    long? ValueNumber,
    decimal? ValueDecimal,
    DateOnly? ValueDate,
    bool? ValueBoolean);

public sealed record AttributeValueDto(
    Guid DefinitionId,
    string Code,
    string Name,
    object? Value);
