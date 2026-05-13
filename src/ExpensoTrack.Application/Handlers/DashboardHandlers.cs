using MediatR;
using ExpensoTrack.Application.DTOs;
using ExpensoTrack.Application.Queries;
using ExpensoTrack.Domain.Interfaces;

namespace ExpensoTrack.Application.Handlers;

public class GetDepartmentSummaryHandler : IRequestHandler<GetDepartmentSummaryQuery, IEnumerable<DepartmentSummaryDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetDepartmentSummaryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IEnumerable<DepartmentSummaryDto>> Handle(GetDepartmentSummaryQuery request, CancellationToken ct)
    {
        var results = await _unitOfWork.Dashboard.GetExpenseSummaryByDepartmentAsync(request.StartDate, request.EndDate);
        return results.Select(r => new DepartmentSummaryDto
        {
            DepartmentId = (int)r.DepartmentId,
            DepartmentName = (string)r.DepartmentName,
            BudgetLimit = (decimal)r.BudgetLimit,
            TotalExpenses = (int)r.TotalExpenses,
            TotalAmount = (decimal)r.TotalAmount,
            AverageAmount = (decimal)r.AverageAmount,
            PendingAmount = (decimal)r.PendingAmount,
            ApprovedAmount = (decimal)r.ApprovedAmount
        });
    }
}

public class GetMonthlyTrendsHandler : IRequestHandler<GetMonthlyTrendsQuery, IEnumerable<MonthlyTrendDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetMonthlyTrendsHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IEnumerable<MonthlyTrendDto>> Handle(GetMonthlyTrendsQuery request, CancellationToken ct)
    {
        var results = await _unitOfWork.Dashboard.GetMonthlyTrendsAsync(request.Year);
        return results.Select(r => new MonthlyTrendDto
        {
            Month = (int)r.Month,
            MonthName = (string)r.MonthName,
            ExpenseCount = (int)r.ExpenseCount,
            TotalAmount = (decimal)r.TotalAmount,
            ApprovedAmount = (decimal)r.ApprovedAmount,
            PendingAmount = (decimal)r.PendingAmount
        });
    }
}

public class GetPendingApprovalsHandler : IRequestHandler<GetPendingApprovalsQuery, IEnumerable<PendingApprovalDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetPendingApprovalsHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IEnumerable<PendingApprovalDto>> Handle(GetPendingApprovalsQuery request, CancellationToken ct)
    {
        var results = await _unitOfWork.Dashboard.GetPendingApprovalsAsync(request.ManagerId);
        return results.Select(r => new PendingApprovalDto
        {
            ExpenseId = (int)r.ExpenseId,
            Title = (string)r.Title,
            Amount = (decimal)r.Amount,
            Description = r.Description as string,
            SubmittedAt = (DateTime)r.SubmittedAt,
            AgingDays = (int)r.AgingDays,
            SubmittedBy = (string)r.SubmittedBy,
            CategoryName = (string)r.CategoryName,
            DepartmentName = (string)r.DepartmentName
        });
    }
}

public class GetTopSpendersHandler : IRequestHandler<GetTopSpendersQuery, IEnumerable<TopSpenderDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetTopSpendersHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IEnumerable<TopSpenderDto>> Handle(GetTopSpendersQuery request, CancellationToken ct)
    {
        var results = await _unitOfWork.Dashboard.GetTopSpendersAsync(request.Count, request.StartDate, request.EndDate);
        return results.Select(r => new TopSpenderDto
        {
            UserId = (int)r.UserId,
            FullName = (string)r.FullName,
            Email = (string)r.Email,
            DepartmentName = (string)r.DepartmentName,
            ExpenseCount = (int)r.ExpenseCount,
            TotalSpent = (decimal)r.TotalSpent,
            AverageExpense = (decimal)r.AverageExpense
        });
    }
}
