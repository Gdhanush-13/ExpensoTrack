using Microsoft.EntityFrameworkCore;
using ExpensoTrack.Domain.Entities;
using ExpensoTrack.Domain.Interfaces;
using ExpensoTrack.Infrastructure.Data;

namespace ExpensoTrack.Infrastructure.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly ApplicationDbContext _context;

    public ExpenseRepository(ApplicationDbContext context) => _context = context;

    public async Task<Expense?> GetByIdAsync(int id) =>
        await _context.Expenses.Include(e => e.Category).Include(e => e.User).FirstOrDefaultAsync(e => e.Id == id);

    public async Task<IEnumerable<Expense>> GetAllAsync() =>
        await _context.Expenses.Include(e => e.Category).Include(e => e.User).OrderByDescending(e => e.SubmittedAt).ToListAsync();

    public async Task<IEnumerable<Expense>> GetByUserIdAsync(int userId) =>
        await _context.Expenses.Include(e => e.Category).Where(e => e.UserId == userId).OrderByDescending(e => e.SubmittedAt).ToListAsync();

    public async Task<IEnumerable<Expense>> GetPendingByDepartmentAsync(int departmentId) =>
        await _context.Expenses.Include(e => e.User).Include(e => e.Category)
            .Where(e => e.User.DepartmentId == departmentId && e.Status == Domain.Enums.ExpenseStatus.Pending)
            .OrderBy(e => e.SubmittedAt).ToListAsync();

    public async Task<Expense> AddAsync(Expense expense)
    {
        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();
        return expense;
    }

    public async Task UpdateAsync(Expense expense)
    {
        _context.Expenses.Update(expense);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var expense = await _context.Expenses.FindAsync(id);
        if (expense != null)
        {
            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
        }
    }
}
