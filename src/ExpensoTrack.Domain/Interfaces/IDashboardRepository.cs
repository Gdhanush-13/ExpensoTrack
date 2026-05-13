using ExpensoTrack.Domain.Entities;

namespace ExpensoTrack.Domain.Interfaces;

public interface IDashboardRepository
{
    Task<IEnumerable<dynamic>> GetExpenseSummaryByDepartmentAsync(DateTime? startDate, DateTime? endDate);
    Task<IEnumerable<dynamic>> GetMonthlyTrendsAsync(int year);
    Task<IEnumerable<dynamic>> GetPendingApprovalsAsync(int managerId);
    Task<IEnumerable<dynamic>> GetTopSpendersAsync(int count, DateTime? startDate, DateTime? endDate);
}
