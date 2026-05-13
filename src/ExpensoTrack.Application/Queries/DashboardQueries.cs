using MediatR;
using ExpensoTrack.Application.DTOs;

namespace ExpensoTrack.Application.Queries;

public record GetDepartmentSummaryQuery(DateTime? StartDate, DateTime? EndDate) : IRequest<IEnumerable<DepartmentSummaryDto>>;
public record GetMonthlyTrendsQuery(int Year) : IRequest<IEnumerable<MonthlyTrendDto>>;
public record GetPendingApprovalsQuery(int ManagerId) : IRequest<IEnumerable<PendingApprovalDto>>;
public record GetTopSpendersQuery(int Count, DateTime? StartDate, DateTime? EndDate) : IRequest<IEnumerable<TopSpenderDto>>;
