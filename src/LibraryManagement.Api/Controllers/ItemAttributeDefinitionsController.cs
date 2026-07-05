using LibraryManagement.Application.Models;
using LibraryManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/item-attribute-definitions")]
public sealed class ItemAttributeDefinitionsController(IAttributeService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<AttributeDefinitionDto>>> Get(
        CancellationToken ct) => Ok(await service.GetDefinitionsAsync(ct));

    [HttpPost]
    public async Task<ActionResult<AttributeDefinitionDto>> Create(
        CreateAttributeDefinitionRequest request, CancellationToken ct) =>
        Ok(await service.CreateDefinitionAsync(request, ct));
}
