using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ExpensoTrack.Application.Queries;

namespace ExpensoTrack.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IMediator _mediator;

    public DashboardController(IMediator mediator) => _mediator = mediator;

    [HttpGet("department-summary")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetDepartmentSummary([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        => Ok(await _mediator.Send(new GetDepartmentSummaryQuery(startDate, endDate)));

    [HttpGet("monthly-trends")]
    public async Task<IActionResult> GetMonthlyTrends([FromQuery] int? year)
        => Ok(await _mediator.Send(new GetMonthlyTrendsQuery(year ?? DateTime.UtcNow.Year)));

    [HttpGet("pending-approvals/{managerId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetPendingApprovals(int managerId)
        => Ok(await _mediator.Send(new GetPendingApprovalsQuery(managerId)));

    [HttpGet("top-spenders")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetTopSpenders([FromQuery] int count = 5, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        => Ok(await _mediator.Send(new GetTopSpendersQuery(count, startDate, endDate)));
}
