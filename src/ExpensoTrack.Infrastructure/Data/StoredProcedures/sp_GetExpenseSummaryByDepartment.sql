CREATE OR ALTER PROCEDURE sp_GetExpenseSummaryByDepartment
    @StartDate DATETIME2 = NULL,
    @EndDate DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        d.Id AS DepartmentId,
        d.Name AS DepartmentName,
        d.BudgetLimit,
        COUNT(e.Id) AS TotalExpenses,
        ISNULL(SUM(e.Amount), 0) AS TotalAmount,
        ISNULL(AVG(e.Amount), 0) AS AverageAmount,
        SUM(CASE WHEN e.Status = 1 THEN e.Amount ELSE 0 END) AS PendingAmount,
        SUM(CASE WHEN e.Status = 2 THEN e.Amount ELSE 0 END) AS ApprovedAmount,
        SUM(CASE WHEN e.Status = 3 THEN e.Amount ELSE 0 END) AS RejectedAmount
    FROM Departments d
    LEFT JOIN Users u ON u.DepartmentId = d.Id
    LEFT JOIN Expenses e ON e.UserId = u.Id
        AND (@StartDate IS NULL OR e.SubmittedAt >= @StartDate)
        AND (@EndDate IS NULL OR e.SubmittedAt <= @EndDate)
    GROUP BY d.Id, d.Name, d.BudgetLimit
    ORDER BY TotalAmount DESC;
END
