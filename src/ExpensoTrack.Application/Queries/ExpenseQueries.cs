using MediatR;
using ExpensoTrack.Application.DTOs;

namespace ExpensoTrack.Application.Queries;

public record GetAllExpensesQuery() : IRequest<IEnumerable<ExpenseDto>>;
public record GetExpenseByIdQuery(int Id) : IRequest<ExpenseDto?>;
public record GetExpensesByUserQuery(int UserId) : IRequest<IEnumerable<ExpenseDto>>;
public record GetAllUsersQuery() : IRequest<IEnumerable<UserDto>>;
public record GetUserByIdQuery(int Id) : IRequest<UserDto?>;
