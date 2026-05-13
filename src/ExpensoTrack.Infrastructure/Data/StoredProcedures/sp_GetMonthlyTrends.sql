CREATE OR ALTER PROCEDURE sp_GetMonthlyTrends
    @Year INT
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH Months AS (
        SELECT 1 AS MonthNum
        UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4
        UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7
        UNION ALL SELECT 8 UNION ALL SELECT 9 UNION ALL SELECT 10
        UNION ALL SELECT 11 UNION ALL SELECT 12
    )
    SELECT 
        m.MonthNum AS Month,
        DATENAME(MONTH, DATEFROMPARTS(@Year, m.MonthNum, 1)) AS MonthName,
        ISNULL(COUNT(e.Id), 0) AS ExpenseCount,
        ISNULL(SUM(e.Amount), 0) AS TotalAmount,
        ISNULL(SUM(CASE WHEN e.Status = 2 THEN e.Amount ELSE 0 END), 0) AS ApprovedAmount,
        ISNULL(SUM(CASE WHEN e.Status = 1 THEN e.Amount ELSE 0 END), 0) AS PendingAmount
    FROM Months m
    LEFT JOIN Expenses e ON MONTH(e.SubmittedAt) = m.MonthNum 
        AND YEAR(e.SubmittedAt) = @Year
    GROUP BY m.MonthNum
    ORDER BY m.MonthNum;
END
