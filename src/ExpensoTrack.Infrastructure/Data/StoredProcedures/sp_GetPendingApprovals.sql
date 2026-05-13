CREATE OR ALTER PROCEDURE sp_GetPendingApprovals
    @ManagerId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        e.Id AS ExpenseId,
        e.Title,
        e.Amount,
        e.Description,
        e.SubmittedAt,
        DATEDIFF(DAY, e.SubmittedAt, GETUTCDATE()) AS AgingDays,
        u.FirstName + ' ' + u.LastName AS SubmittedBy,
        u.Email AS SubmitterEmail,
        ec.Name AS CategoryName,
        d.Name AS DepartmentName
    FROM Expenses e
    INNER JOIN Users u ON e.UserId = u.Id
    INNER JOIN ExpenseCategories ec ON e.CategoryId = ec.Id
    INNER JOIN Departments d ON u.DepartmentId = d.Id
    WHERE e.Status = 1 -- Pending
        AND d.ManagerId = @ManagerId
    ORDER BY e.SubmittedAt ASC;
END
