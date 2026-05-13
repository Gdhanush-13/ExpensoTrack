using Microsoft.EntityFrameworkCore;
using ExpensoTrack.Domain.Entities;
using ExpensoTrack.Domain.Enums;
using ExpensoTrack.Domain.Interfaces;
using ExpensoTrack.Infrastructure.Data;

namespace ExpensoTrack.Infrastructure.Repositories;

public class ApprovalRepository : IApprovalRepository
{
    private readonly ApplicationDbContext _context;

    public ApprovalRepository(ApplicationDbContext context) => _context = context;

    public async Task<ApprovalWorkflow?> GetByIdAsync(int id) =>
        await _context.ApprovalWorkflows.Include(a => a.Expense).Include(a => a.Approver).FirstOrDefaultAsync(a => a.Id == id);

    public async Task<IEnumerable<ApprovalWorkflow>> GetByExpenseIdAsync(int expenseId) =>
        await _context.ApprovalWorkflows.Include(a => a.Approver).Where(a => a.ExpenseId == expenseId).ToListAsync();

    public async Task<ApprovalWorkflow> AddAsync(ApprovalWorkflow workflow)
    {
        _context.ApprovalWorkflows.Add(workflow);
        await _context.SaveChangesAsync();
        return workflow;
    }

    public async Task UpdateAsync(ApprovalWorkflow workflow)
    {
        _context.ApprovalWorkflows.Update(workflow);
        await _context.SaveChangesAsync();
    }

    public async Task ApproveExpenseAsync(int expenseId, int approverId, string? comments)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var expense = await _context.Expenses.FindAsync(expenseId)
                ?? throw new InvalidOperationException($"Expense {expenseId} not found");

            expense.Status = ExpenseStatus.Approved;
            expense.ApprovedAt = DateTime.UtcNow;

            _context.ApprovalWorkflows.Add(new ApprovalWorkflow
            {
                ExpenseId = expenseId,
                ApproverId = approverId,
                Status = ApprovalStatus.Approved,
                Comments = comments,
                ActionedAt = DateTime.UtcNow
            });

            _context.AuditLogs.Add(new AuditLog
            {
                UserId = approverId,
                Action = "ApproveExpense",
                EntityType = "Expense",
                EntityId = expenseId,
                Timestamp = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task RejectExpenseAsync(int expenseId, int approverId, string? comments)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var expense = await _context.Expenses.FindAsync(expenseId)
                ?? throw new InvalidOperationException($"Expense {expenseId} not found");

            expense.Status = ExpenseStatus.Rejected;

            _context.ApprovalWorkflows.Add(new ApprovalWorkflow
            {
                ExpenseId = expenseId,
                ApproverId = approverId,
                Status = ApprovalStatus.Rejected,
                Comments = comments,
                ActionedAt = DateTime.UtcNow
            });

            _context.AuditLogs.Add(new AuditLog
            {
                UserId = approverId,
                Action = "RejectExpense",
                EntityType = "Expense",
                EntityId = expenseId,
                Timestamp = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
