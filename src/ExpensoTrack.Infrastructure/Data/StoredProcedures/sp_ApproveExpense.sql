CREATE OR ALTER PROCEDURE sp_ApproveExpense
    @ExpenseId INT,
    @ApproverId INT,
    @Comments NVARCHAR(500) = NULL,
    @Approve BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @NewStatus INT = CASE WHEN @Approve = 1 THEN 2 ELSE 3 END;
        DECLARE @ActionName NVARCHAR(100) = CASE WHEN @Approve = 1 THEN 'ApproveExpense' ELSE 'RejectExpense' END;

        UPDATE Expenses 
        SET Status = @NewStatus,
            ApprovedAt = CASE WHEN @Approve = 1 THEN GETUTCDATE() ELSE NULL END
        WHERE Id = @ExpenseId AND Status = 1;

        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('Expense not found or not in pending status', 16, 1);
            RETURN;
        END

        INSERT INTO ApprovalWorkflows (ExpenseId, ApproverId, Status, Comments, ActionedAt)
        VALUES (@ExpenseId, @ApproverId, @NewStatus - 1, @Comments, GETUTCDATE());

        INSERT INTO AuditLogs (UserId, Action, EntityType, EntityId, Timestamp)
        VALUES (@ApproverId, @ActionName, 'Expense', @ExpenseId, GETUTCDATE());

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
