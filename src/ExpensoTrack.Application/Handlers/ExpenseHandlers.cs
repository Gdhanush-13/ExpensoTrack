using AutoMapper;
using MediatR;
using ExpensoTrack.Application.Commands;
using ExpensoTrack.Application.DTOs;
using ExpensoTrack.Application.Queries;
using ExpensoTrack.Domain.Entities;
using ExpensoTrack.Domain.Interfaces;

namespace ExpensoTrack.Application.Handlers;

public class GetAllExpensesHandler : IRequestHandler<GetAllExpensesQuery, IEnumerable<ExpenseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllExpensesHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ExpenseDto>> Handle(GetAllExpensesQuery request, CancellationToken cancellationToken)
    {
        var expenses = await _unitOfWork.Expenses.GetAllAsync();
        return _mapper.Map<IEnumerable<ExpenseDto>>(expenses);
    }
}

public class GetExpenseByIdHandler : IRequestHandler<GetExpenseByIdQuery, ExpenseDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetExpenseByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ExpenseDto?> Handle(GetExpenseByIdQuery request, CancellationToken cancellationToken)
    {
        var expense = await _unitOfWork.Expenses.GetByIdAsync(request.Id);
        return expense == null ? null : _mapper.Map<ExpenseDto>(expense);
    }
}

public class GetExpensesByUserHandler : IRequestHandler<GetExpensesByUserQuery, IEnumerable<ExpenseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetExpensesByUserHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ExpenseDto>> Handle(GetExpensesByUserQuery request, CancellationToken cancellationToken)
    {
        var expenses = await _unitOfWork.Expenses.GetByUserIdAsync(request.UserId);
        return _mapper.Map<IEnumerable<ExpenseDto>>(expenses);
    }
}

public class CreateExpenseHandler : IRequestHandler<CreateExpenseCommand, ExpenseDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateExpenseHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ExpenseDto> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
    {
        var expense = _mapper.Map<Expense>(request.Expense);
        expense.UserId = request.UserId;
        expense.SubmittedAt = DateTime.UtcNow;
        expense.Status = Domain.Enums.ExpenseStatus.Pending;

        var created = await _unitOfWork.Expenses.AddAsync(expense);
        return _mapper.Map<ExpenseDto>(created);
    }
}

public class UpdateExpenseHandler : IRequestHandler<UpdateExpenseCommand, ExpenseDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateExpenseHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ExpenseDto> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
    {
        var expense = await _unitOfWork.Expenses.GetByIdAsync(request.Id)
            ?? throw new InvalidOperationException("Expense not found");

        if (expense.UserId != request.UserId)
            throw new UnauthorizedAccessException("Cannot update another user's expense");

        _mapper.Map(request.Expense, expense);
        await _unitOfWork.Expenses.UpdateAsync(expense);
        return _mapper.Map<ExpenseDto>(expense);
    }
}

public class DeleteExpenseHandler : IRequestHandler<DeleteExpenseCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteExpenseHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<bool> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
    {
        var expense = await _unitOfWork.Expenses.GetByIdAsync(request.Id);
        if (expense == null) return false;
        if (expense.UserId != request.UserId)
            throw new UnauthorizedAccessException("Cannot delete another user's expense");

        await _unitOfWork.Expenses.DeleteAsync(request.Id);
        return true;
    }
}

public class ApproveExpenseHandler : IRequestHandler<ApproveExpenseCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public ApproveExpenseHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<bool> Handle(ApproveExpenseCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.Approvals.ApproveExpenseAsync(request.ExpenseId, request.ApproverId, request.Comments);
        return true;
    }
}

public class RejectExpenseHandler : IRequestHandler<RejectExpenseCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public RejectExpenseHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<bool> Handle(RejectExpenseCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.Approvals.RejectExpenseAsync(request.ExpenseId, request.ApproverId, request.Comments);
        return true;
    }
}
