using MediatR;
using ExpensoTrack.Application.DTOs;

namespace ExpensoTrack.Application.Commands;

public record CreateExpenseCommand(CreateExpenseDto Expense, int UserId) : IRequest<ExpenseDto>;
public record UpdateExpenseCommand(int Id, UpdateExpenseDto Expense, int UserId) : IRequest<ExpenseDto>;
public record DeleteExpenseCommand(int Id, int UserId) : IRequest<bool>;
public record ApproveExpenseCommand(int ExpenseId, int ApproverId, string? Comments) : IRequest<bool>;
public record RejectExpenseCommand(int ExpenseId, int ApproverId, string? Comments) : IRequest<bool>;
