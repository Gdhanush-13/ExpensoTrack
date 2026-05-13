using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using ExpensoTrack.Domain.Interfaces;

namespace ExpensoTrack.Infrastructure.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly string _connectionString;

    public DashboardRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string not configured");
    }

    public async Task<IEnumerable<dynamic>> GetExpenseSummaryByDepartmentAsync(DateTime? startDate, DateTime? endDate)
    {
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync("sp_GetExpenseSummaryByDepartment",
            new { StartDate = startDate, EndDate = endDate },
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<dynamic>> GetMonthlyTrendsAsync(int year)
    {
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync("sp_GetMonthlyTrends",
            new { Year = year },
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<dynamic>> GetPendingApprovalsAsync(int managerId)
    {
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync("sp_GetPendingApprovals",
            new { ManagerId = managerId },
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<dynamic>> GetTopSpendersAsync(int count, DateTime? startDate, DateTime? endDate)
    {
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync("sp_GetTopSpenders",
            new { TopCount = count, StartDate = startDate, EndDate = endDate },
            commandType: System.Data.CommandType.StoredProcedure);
    }
}
