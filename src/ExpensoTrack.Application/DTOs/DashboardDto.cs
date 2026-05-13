namespace ExpensoTrack.Application.DTOs;

public class DepartmentSummaryDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public decimal BudgetLimit { get; set; }
    public int TotalExpenses { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AverageAmount { get; set; }
    public decimal PendingAmount { get; set; }
    public decimal ApprovedAmount { get; set; }
}

public class MonthlyTrendDto
{
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public int ExpenseCount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal ApprovedAmount { get; set; }
    public decimal PendingAmount { get; set; }
}

public class TopSpenderDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public int ExpenseCount { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal AverageExpense { get; set; }
}

public class PendingApprovalDto
{
    public int ExpenseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public DateTime SubmittedAt { get; set; }
    public int AgingDays { get; set; }
    public string SubmittedBy { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
}

public class ApproveRejectDto
{
    public string? Comments { get; set; }
}
