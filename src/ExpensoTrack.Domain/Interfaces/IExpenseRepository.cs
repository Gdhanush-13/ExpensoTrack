using ExpensoTrack.Domain.Entities;

namespace ExpensoTrack.Domain.Interfaces;

public interface IExpenseRepository
{
    Task<Expense?> GetByIdAsync(int id);
    Task<IEnumerable<Expense>> GetAllAsync();
    Task<IEnumerable<Expense>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Expense>> GetPendingByDepartmentAsync(int departmentId);
    Task<Expense> AddAsync(Expense expense);
    Task UpdateAsync(Expense expense);
    Task DeleteAsync(int id);
}
