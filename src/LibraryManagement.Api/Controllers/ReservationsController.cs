using LibraryManagement.Application.Models;
using LibraryManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/reservations")]
public sealed class ReservationsController(IReservationService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ReservationDto>> Create(
        CreateReservationRequest request, CancellationToken ct) =>
        Ok(await service.CreateAsync(request, ct));

    [HttpGet("member/{memberId:guid}")]
    public async Task<ActionResult<IReadOnlyCollection<ReservationDto>>> Member(
        Guid memberId, CancellationToken ct) =>
        Ok(await service.GetMemberAsync(memberId, ct));

    [HttpPatch("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        await service.CancelAsync(id, ct);
        return NoContent();
    }
}
