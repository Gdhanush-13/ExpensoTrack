CREATE OR ALTER PROCEDURE sp_GetTopSpenders
    @TopCount INT = 5,
    @StartDate DATETIME2 = NULL,
    @EndDate DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@TopCount)
        u.Id AS UserId,
        u.FirstName + ' ' + u.LastName AS FullName,
        u.Email,
        d.Name AS DepartmentName,
        COUNT(e.Id) AS ExpenseCount,
        SUM(e.Amount) AS TotalSpent,
        AVG(e.Amount) AS AverageExpense
    FROM Users u
    INNER JOIN Expenses e ON e.UserId = u.Id
    INNER JOIN Departments d ON u.DepartmentId = d.Id
    WHERE e.Status IN (2, 4) -- Approved or Reimbursed
        AND (@StartDate IS NULL OR e.SubmittedAt >= @StartDate)
        AND (@EndDate IS NULL OR e.SubmittedAt <= @EndDate)
    GROUP BY u.Id, u.FirstName, u.LastName, u.Email, d.Name
    ORDER BY TotalSpent DESC;
END
