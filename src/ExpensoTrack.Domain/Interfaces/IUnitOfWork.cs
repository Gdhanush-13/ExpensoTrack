namespace ExpensoTrack.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IExpenseRepository Expenses { get; }
    IUserRepository Users { get; }
    IApprovalRepository Approvals { get; }
    IDashboardRepository Dashboard { get; }
    Task<int> SaveChangesAsync();
}
