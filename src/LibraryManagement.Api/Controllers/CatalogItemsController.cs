using LibraryManagement.Application.Models;
using LibraryManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/catalog-items")]
public sealed class CatalogItemsController(
    ICatalogService service, IAttributeService attributes) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<CatalogItemDto>>> GetAll(
        [FromQuery] CatalogQuery query, CancellationToken ct) =>
        Ok(await service.GetAllAsync(query, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CatalogItemDto>> Get(Guid id, CancellationToken ct) =>
        Ok(await service.GetAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<CatalogItemDto>> Create(CreateCatalogItemRequest request, CancellationToken ct)
    {
        var result = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateCatalogItemRequest request, CancellationToken ct)
    {
        await service.UpdateAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/attributes")]
    public async Task<IActionResult> SetAttributes(
        Guid id, IReadOnlyCollection<AttributeValueRequest> request, CancellationToken ct)
    {
        await attributes.SetCatalogValuesAsync(id, request, ct);
        return NoContent();
    }
}
