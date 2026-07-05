using LibraryManagement.Application.Models;
using LibraryManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/fines")]
public sealed class FinesController(IFineService service) : ControllerBase
{
    [HttpGet("member/{memberId:guid}")]
    public async Task<ActionResult<IReadOnlyCollection<FineDto>>> Member(
        Guid memberId, CancellationToken ct) =>
        Ok(await service.GetMemberAsync(memberId, ct));

    [HttpPost("{id:guid}/pay")]
    public async Task<ActionResult<PaymentDto>> Pay(
        Guid id, PayFineRequest request, CancellationToken ct) =>
        Ok(await service.PayAsync(id, request, ct));
}
