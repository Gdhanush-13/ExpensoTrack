using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ExpensoTrack.Application.Commands;
using ExpensoTrack.Application.DTOs;
using ExpensoTrack.Application.Queries;

namespace ExpensoTrack.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExpensesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ExpensesController(IMediator mediator) => _mediator = mediator;

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<IEnumerable<ExpenseDto>>> GetAll()
        => Ok(await _mediator.Send(new GetAllExpensesQuery()));

    [HttpGet("{id}")]
    public async Task<ActionResult<ExpenseDto>> GetById(int id)
    {
        var expense = await _mediator.Send(new GetExpenseByIdQuery(id));
        return expense == null ? NotFound() : Ok(expense);
    }

    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<ExpenseDto>>> GetMyExpenses()
        => Ok(await _mediator.Send(new GetExpensesByUserQuery(GetUserId())));

    [HttpPost]
    public async Task<ActionResult<ExpenseDto>> Create([FromBody] CreateExpenseDto dto)
    {
        var result = await _mediator.Send(new CreateExpenseCommand(dto, GetUserId()));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ExpenseDto>> Update(int id, [FromBody] UpdateExpenseDto dto)
        => Ok(await _mediator.Send(new UpdateExpenseCommand(id, dto, GetUserId())));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteExpenseCommand(id, GetUserId()));
        return result ? NoContent() : NotFound();
    }

    [HttpPost("{id}/approve")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Approve(int id, [FromBody] ApproveRejectDto dto)
    {
        await _mediator.Send(new ApproveExpenseCommand(id, GetUserId(), dto.Comments));
        return Ok(new { message = "Expense approved" });
    }

    [HttpPost("{id}/reject")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Reject(int id, [FromBody] ApproveRejectDto dto)
    {
        await _mediator.Send(new RejectExpenseCommand(id, GetUserId(), dto.Comments));
        return Ok(new { message = "Expense rejected" });
    }
}
