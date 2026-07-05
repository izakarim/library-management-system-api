using LibraryManagement.Application.Models;
using LibraryManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/inventory-items")]
public sealed class InventoryItemsController(
    IInventoryService service, IAttributeService attributes) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<InventoryItemDto>>> GetAll(
        [FromQuery] InventoryQuery query, CancellationToken ct) =>
        Ok(await service.GetAllAsync(query, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<InventoryItemDto>> Get(Guid id, CancellationToken ct) =>
        Ok(await service.GetAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<InventoryItemDto>> Create(
        CreateInventoryItemRequest request, CancellationToken ct)
    {
        var result = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateInventoryItemRequest request, CancellationToken ct)
    {
        await service.UpdateAsync(id, request, ct);
        return NoContent();
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(
        Guid id, ChangeInventoryStatusRequest request, CancellationToken ct)
    {
        await service.ChangeStatusAsync(id, request, ct);
        return NoContent();
    }

    [HttpGet("{id:guid}/transactions")]
    public async Task<ActionResult<IReadOnlyCollection<InventoryTransactionDto>>> Transactions(
        Guid id, CancellationToken ct) => Ok(await service.GetTransactionsAsync(id, ct));

    [HttpPost("{id:guid}/attributes")]
    public async Task<IActionResult> SetAttributes(
        Guid id, IReadOnlyCollection<AttributeValueRequest> request, CancellationToken ct)
    {
        await attributes.SetInventoryValuesAsync(id, request, ct);
        return NoContent();
    }
}
