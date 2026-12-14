using LibraryHub.Api.Dtos;
using LibraryHub.Api.Models;
using LibraryHub.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.Api.Controllers;

[ApiController]
[Route("api/loans")]
public class LoansController(LoanService loans) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Loan>> Issue(IssueLoanRequest request, CancellationToken ct)
    {
        var loan = await loans.IssueAsync(request.BookId, request.ReaderId, ct);
        return Created($"/api/loans/{loan.Id}", loan);
    }

    [HttpPost("{id:int}/return")]
    public async Task<ActionResult<Loan>> Return(int id, CancellationToken ct) =>
        await loans.ReturnAsync(id, ct);

    [HttpGet("overdue")]
    public async Task<IEnumerable<Loan>> Overdue(CancellationToken ct) =>
        await loans.GetOverdueAsync(ct);
}
