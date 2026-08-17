using Microsoft.Extensions.Configuration;
using ExpensoTrack.Domain.Interfaces;
using ExpensoTrack.Infrastructure.Data;

namespace ExpensoTrack.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private IExpenseRepository? _expenses;
    private IUserRepository? _users;
    private IApprovalRepository? _approvals;
    private IDashboardRepository? _dashboard;

    public UnitOfWork(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public IExpenseRepository Expenses => _expenses ??= new ExpenseRepository(_context);
    public IUserRepository Users => _users ??= new UserRepository(_context);
    public IApprovalRepository Approvals => _approvals ??= new ApprovalRepository(_context);
    public IDashboardRepository Dashboard => _dashboard ??= new DashboardRepository(_configuration, _context);

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}
