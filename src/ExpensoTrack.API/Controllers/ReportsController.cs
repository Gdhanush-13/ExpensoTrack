using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ExpensoTrack.Application.Queries;

namespace ExpensoTrack.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Manager")]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReportsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("expense-summary")]
    public async Task<IActionResult> GetExpenseSummary([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        => Ok(await _mediator.Send(new GetDepartmentSummaryQuery(startDate, endDate)));

    [HttpGet("monthly")]
    public async Task<IActionResult> GetMonthlyReport([FromQuery] int? year)
        => Ok(await _mediator.Send(new GetMonthlyTrendsQuery(year ?? DateTime.UtcNow.Year)));

    [HttpGet("top-spenders")]
    public async Task<IActionResult> GetTopSpenders([FromQuery] int count = 10, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        => Ok(await _mediator.Send(new GetTopSpendersQuery(count, startDate, endDate)));
}
