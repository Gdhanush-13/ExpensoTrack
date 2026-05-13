using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ExpensoTrack.Domain.Entities;
using ExpensoTrack.Domain.Enums;
using ExpensoTrack.Infrastructure.Data;
using ExpensoTrack.Infrastructure.Repositories;

namespace ExpensoTrack.Tests.Integration;

public class RepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ExpenseRepository _repo;

    public RepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new ApplicationDbContext(options);
        _repo = new ExpenseRepository(_context);
    }

    [Fact]
    public async Task AddAsync_AddsExpense()
    {
        var category = new ExpenseCategory { Id = 100, Name = "Test Cat", MaxLimit = 1000 };
        var user = new User { Id = 100, Email = "t@t.com", PasswordHash = "h", FirstName = "T", LastName = "U" };
        _context.ExpenseCategories.Add(category);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var expense = new Expense { Title = "Test", Amount = 99, CategoryId = 100, UserId = 100 };
        var result = await _repo.AddAsync(expense);

        result.Id.Should().BeGreaterThan(0);
        (await _context.Expenses.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsExpenseWithIncludes()
    {
        var category = new ExpenseCategory { Id = 101, Name = "Cat", MaxLimit = 500 };
        var user = new User { Id = 101, Email = "x@x.com", PasswordHash = "h", FirstName = "X", LastName = "Y" };
        _context.ExpenseCategories.Add(category);
        _context.Users.Add(user);
        var expense = new Expense { Title = "Find Me", Amount = 200, CategoryId = 101, UserId = 101 };
        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();

        var result = await _repo.GetByIdAsync(expense.Id);

        result.Should().NotBeNull();
        result!.Title.Should().Be("Find Me");
        result.Category.Should().NotBeNull();
        result.User.Should().NotBeNull();
    }

    [Fact]
    public async Task DeleteAsync_RemovesExpense()
    {
        var category = new ExpenseCategory { Id = 102, Name = "C", MaxLimit = 100 };
        var user = new User { Id = 102, Email = "d@d.com", PasswordHash = "h", FirstName = "D", LastName = "E" };
        _context.ExpenseCategories.Add(category);
        _context.Users.Add(user);
        var expense = new Expense { Title = "Delete Me", Amount = 50, CategoryId = 102, UserId = 102 };
        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();

        await _repo.DeleteAsync(expense.Id);

        (await _context.Expenses.FindAsync(expense.Id)).Should().BeNull();
    }

    public void Dispose() => _context.Dispose();
}
