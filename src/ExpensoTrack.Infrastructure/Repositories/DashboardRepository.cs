using System.Globalization;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ExpensoTrack.Domain.Enums;
using ExpensoTrack.Domain.Interfaces;
using ExpensoTrack.Infrastructure.Data;

namespace ExpensoTrack.Infrastructure.Repositories;

public sealed class DepartmentSummaryRow
{
    public int DepartmentId { get; init; }
    public string DepartmentName { get; init; } = string.Empty;
    public decimal BudgetLimit { get; init; }
    public int TotalExpenses { get; init; }
    public decimal TotalAmount { get; init; }
    public decimal AverageAmount { get; init; }
    public decimal PendingAmount { get; init; }
    public decimal ApprovedAmount { get; init; }
}

public sealed class MonthlyTrendRow
{
    public int Month { get; init; }
    public string MonthName { get; init; } = string.Empty;
    public int ExpenseCount { get; init; }
    public decimal TotalAmount { get; init; }
    public decimal ApprovedAmount { get; init; }
    public decimal PendingAmount { get; init; }
}

public sealed class PendingApprovalRow
{
    public int ExpenseId { get; init; }
    public string Title { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string? Description { get; init; }
    public DateTime SubmittedAt { get; init; }
    public int AgingDays { get; init; }
    public string SubmittedBy { get; init; } = string.Empty;
    public string CategoryName { get; init; } = string.Empty;
    public string DepartmentName { get; init; } = string.Empty;
}

public sealed class TopSpenderRow
{
    public int UserId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string DepartmentName { get; init; } = string.Empty;
    public int ExpenseCount { get; init; }
    public decimal TotalSpent { get; init; }
    public decimal AverageExpense { get; init; }
}

public class DashboardRepository : IDashboardRepository
{
    private readonly string _connectionString;
    private readonly ApplicationDbContext _db;

    public DashboardRepository(IConfiguration configuration, ApplicationDbContext db)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string not configured");
        _db = db;
    }

    public async Task<IEnumerable<dynamic>> GetExpenseSummaryByDepartmentAsync(DateTime? startDate, DateTime? endDate)
    {
        if (!_db.Database.IsSqlite())
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync("sp_GetExpenseSummaryByDepartment", new { StartDate = startDate, EndDate = endDate }, commandType: System.Data.CommandType.StoredProcedure);
        }

        var departments = await _db.Departments.AsNoTracking().ToListAsync();
        var expenses = await _db.Expenses.AsNoTracking().Include(e => e.User).ToListAsync();
        return departments.Select(department =>
        {
            var departmentExpenses = expenses.Where(e => e.User.DepartmentId == department.Id && IsInRange(e.SubmittedAt, startDate, endDate)).ToList();
            return new DepartmentSummaryRow
            {
                DepartmentId = department.Id,
                DepartmentName = department.Name,
                BudgetLimit = department.BudgetLimit,
                TotalExpenses = departmentExpenses.Count,
                TotalAmount = departmentExpenses.Sum(e => e.Amount),
                AverageAmount = departmentExpenses.Count == 0 ? 0m : departmentExpenses.Average(e => e.Amount),
                PendingAmount = departmentExpenses.Where(e => e.Status == ExpenseStatus.Pending).Sum(e => e.Amount),
                ApprovedAmount = departmentExpenses.Where(e => e.Status == ExpenseStatus.Approved).Sum(e => e.Amount)
            };
        }).ToList();
    }

    public async Task<IEnumerable<dynamic>> GetMonthlyTrendsAsync(int year)
    {
        if (!_db.Database.IsSqlite())
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync("sp_GetMonthlyTrends", new { Year = year }, commandType: System.Data.CommandType.StoredProcedure);
        }

        var expenses = await _db.Expenses.AsNoTracking().Where(e => e.SubmittedAt.Year == year).ToListAsync();
        return Enumerable.Range(1, 12).Select(month =>
        {
            var monthExpenses = expenses.Where(e => e.SubmittedAt.Month == month).ToList();
            return new MonthlyTrendRow
            {
                Month = month,
                MonthName = CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedMonthName(month),
                ExpenseCount = monthExpenses.Count,
                TotalAmount = monthExpenses.Sum(e => e.Amount),
                ApprovedAmount = monthExpenses.Where(e => e.Status == ExpenseStatus.Approved).Sum(e => e.Amount),
                PendingAmount = monthExpenses.Where(e => e.Status == ExpenseStatus.Pending).Sum(e => e.Amount)
            };
        }).ToList();
    }

    public async Task<IEnumerable<dynamic>> GetPendingApprovalsAsync(int managerId)
    {
        if (!_db.Database.IsSqlite())
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync("sp_GetPendingApprovals", new { ManagerId = managerId }, commandType: System.Data.CommandType.StoredProcedure);
        }

        var manager = await _db.Users.AsNoTracking().Include(u => u.Department).FirstOrDefaultAsync(u => u.Id == managerId);
        if (manager?.DepartmentId is null) return Array.Empty<dynamic>();
        var expenses = await _db.Expenses.AsNoTracking().Include(e => e.User).Include(e => e.Category).Where(e => e.Status == ExpenseStatus.Pending && e.User.DepartmentId == manager.DepartmentId).ToListAsync();
        return expenses.Select(e => new PendingApprovalRow
        {
            ExpenseId = e.Id,
            Title = e.Title,
            Amount = e.Amount,
            Description = e.Description,
            SubmittedAt = e.SubmittedAt,
            AgingDays = Math.Max(0, (DateTime.UtcNow - e.SubmittedAt).Days),
            SubmittedBy = $"{e.User.FirstName} {e.User.LastName}",
            CategoryName = e.Category.Name,
            DepartmentName = manager.Department?.Name ?? "Unassigned"
        }).ToList();
    }

    public async Task<IEnumerable<dynamic>> GetTopSpendersAsync(int count, DateTime? startDate, DateTime? endDate)
    {
        if (!_db.Database.IsSqlite())
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync("sp_GetTopSpenders", new { TopCount = count, StartDate = startDate, EndDate = endDate }, commandType: System.Data.CommandType.StoredProcedure);
        }

        var expenses = await _db.Expenses.AsNoTracking().Include(e => e.User).ThenInclude(u => u.Department).ToListAsync();
        expenses = expenses.Where(e => (e.Status == ExpenseStatus.Approved || e.Status == ExpenseStatus.Reimbursed) && IsInRange(e.SubmittedAt, startDate, endDate)).ToList();
        return expenses.GroupBy(e => e.User).OrderByDescending(group => group.Sum(e => e.Amount)).Take(Math.Max(1, count)).Select(group => new TopSpenderRow
        {
            UserId = group.Key.Id,
            FullName = $"{group.Key.FirstName} {group.Key.LastName}",
            Email = group.Key.Email,
            DepartmentName = group.Key.Department?.Name ?? "Unassigned",
            ExpenseCount = group.Count(),
            TotalSpent = group.Sum(e => e.Amount),
            AverageExpense = group.Average(e => e.Amount)
        }).ToList();
    }

    private static bool IsInRange(DateTime value, DateTime? startDate, DateTime? endDate) =>
        (!startDate.HasValue || value >= startDate.Value) && (!endDate.HasValue || value <= endDate.Value);
}
