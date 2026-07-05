using LibraryManagement.Application.Models;
using LibraryManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/loans")]
public sealed class LoansController(ILoanService service) : ControllerBase
{
    [HttpPost("borrow")]
    public async Task<ActionResult<LoanDto>> Borrow(BorrowItemRequest request, CancellationToken ct) =>
        Ok(await service.BorrowAsync(request, ct));

    [HttpPost("return")]
    public async Task<ActionResult<LoanDto>> Return(ReturnLoanRequest request, CancellationToken ct) =>
        Ok(await service.ReturnAsync(request, ct));

    [HttpPost("{id:guid}/renew")]
    public async Task<ActionResult<LoanDto>> Renew(
        Guid id, RenewLoanRequest request, CancellationToken ct) =>
        Ok(await service.RenewAsync(id, request, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LoanDto>> Get(Guid id, CancellationToken ct) =>
        Ok(await service.GetAsync(id, ct));

    [HttpGet("member/{memberId:guid}")]
    public async Task<ActionResult<IReadOnlyCollection<LoanDto>>> Member(
        Guid memberId, CancellationToken ct) =>
        Ok(await service.GetMemberLoansAsync(memberId, ct));

    [HttpGet("overdue")]
    public async Task<ActionResult<IReadOnlyCollection<LoanDto>>> Overdue(CancellationToken ct) =>
        Ok(await service.GetOverdueAsync(ct));
}
