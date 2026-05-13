using ExpensoTrack.Domain.Entities;

namespace ExpensoTrack.Domain.Interfaces;

public interface IApprovalRepository
{
    Task<ApprovalWorkflow?> GetByIdAsync(int id);
    Task<IEnumerable<ApprovalWorkflow>> GetByExpenseIdAsync(int expenseId);
    Task<ApprovalWorkflow> AddAsync(ApprovalWorkflow workflow);
    Task UpdateAsync(ApprovalWorkflow workflow);
    Task ApproveExpenseAsync(int expenseId, int approverId, string? comments);
    Task RejectExpenseAsync(int expenseId, int approverId, string? comments);
}
