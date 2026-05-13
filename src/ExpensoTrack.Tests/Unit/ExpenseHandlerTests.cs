using AutoMapper;
using Moq;
using FluentAssertions;
using ExpensoTrack.Application.Commands;
using ExpensoTrack.Application.DTOs;
using ExpensoTrack.Application.Handlers;
using ExpensoTrack.Application.Mappings;
using ExpensoTrack.Application.Queries;
using ExpensoTrack.Domain.Entities;
using ExpensoTrack.Domain.Enums;
using ExpensoTrack.Domain.Interfaces;

namespace ExpensoTrack.Tests.Unit;

public class ExpenseHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly IMapper _mapper;

    public ExpenseHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task GetAllExpenses_ReturnsAllExpenses()
    {
        var expenses = new List<Expense>
        {
            new() { Id = 1, Title = "Test 1", Amount = 100, Status = ExpenseStatus.Pending, Category = new ExpenseCategory { Name = "Travel" }, User = new User { FirstName = "John", LastName = "Doe" } },
            new() { Id = 2, Title = "Test 2", Amount = 200, Status = ExpenseStatus.Approved, Category = new ExpenseCategory { Name = "Office" }, User = new User { FirstName = "Jane", LastName = "Doe" } }
        };
        _unitOfWorkMock.Setup(u => u.Expenses.GetAllAsync()).ReturnsAsync(expenses);

        var handler = new GetAllExpensesHandler(_unitOfWorkMock.Object, _mapper);
        var result = await handler.Handle(new GetAllExpensesQuery(), CancellationToken.None);

        result.Should().HaveCount(2);
        result.First().Title.Should().Be("Test 1");
    }

    [Fact]
    public async Task GetExpenseById_ExistingId_ReturnsExpense()
    {
        var expense = new Expense { Id = 1, Title = "Flight", Amount = 500, Status = ExpenseStatus.Pending, Category = new ExpenseCategory { Name = "Travel" }, User = new User { FirstName = "John", LastName = "Doe" } };
        _unitOfWorkMock.Setup(u => u.Expenses.GetByIdAsync(1)).ReturnsAsync(expense);

        var handler = new GetExpenseByIdHandler(_unitOfWorkMock.Object, _mapper);
        var result = await handler.Handle(new GetExpenseByIdQuery(1), CancellationToken.None);

        result.Should().NotBeNull();
        result!.Title.Should().Be("Flight");
        result.Amount.Should().Be(500);
    }

    [Fact]
    public async Task GetExpenseById_NonExistingId_ReturnsNull()
    {
        _unitOfWorkMock.Setup(u => u.Expenses.GetByIdAsync(999)).ReturnsAsync((Expense?)null);

        var handler = new GetExpenseByIdHandler(_unitOfWorkMock.Object, _mapper);
        var result = await handler.Handle(new GetExpenseByIdQuery(999), CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateExpense_ValidData_ReturnsCreatedExpense()
    {
        var dto = new CreateExpenseDto { Title = "New Expense", Amount = 150, CategoryId = 1, Description = "Test" };
        _unitOfWorkMock.Setup(u => u.Expenses.AddAsync(It.IsAny<Expense>()))
            .ReturnsAsync((Expense e) => { e.Id = 1; e.Category = new ExpenseCategory { Name = "Travel" }; e.User = new User { FirstName = "Test", LastName = "User" }; return e; });

        var handler = new CreateExpenseHandler(_unitOfWorkMock.Object, _mapper);
        var result = await handler.Handle(new CreateExpenseCommand(dto, 1), CancellationToken.None);

        result.Should().NotBeNull();
        result.Title.Should().Be("New Expense");
        result.Amount.Should().Be(150);
    }

    [Fact]
    public async Task DeleteExpense_OwnExpense_ReturnsTrue()
    {
        var expense = new Expense { Id = 1, UserId = 5, Title = "My Expense" };
        _unitOfWorkMock.Setup(u => u.Expenses.GetByIdAsync(1)).ReturnsAsync(expense);
        _unitOfWorkMock.Setup(u => u.Expenses.DeleteAsync(1)).Returns(Task.CompletedTask);

        var handler = new DeleteExpenseHandler(_unitOfWorkMock.Object);
        var result = await handler.Handle(new DeleteExpenseCommand(1, 5), CancellationToken.None);

        result.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteExpense_OtherUserExpense_ThrowsUnauthorized()
    {
        var expense = new Expense { Id = 1, UserId = 5, Title = "Other Expense" };
        _unitOfWorkMock.Setup(u => u.Expenses.GetByIdAsync(1)).ReturnsAsync(expense);

        var handler = new DeleteExpenseHandler(_unitOfWorkMock.Object);
        var act = async () => await handler.Handle(new DeleteExpenseCommand(1, 999), CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task ApproveExpense_CallsRepository()
    {
        _unitOfWorkMock.Setup(u => u.Approvals.ApproveExpenseAsync(1, 2, "Looks good"))
            .Returns(Task.CompletedTask);

        var handler = new ApproveExpenseHandler(_unitOfWorkMock.Object);
        var result = await handler.Handle(new ApproveExpenseCommand(1, 2, "Looks good"), CancellationToken.None);

        result.Should().BeTrue();
        _unitOfWorkMock.Verify(u => u.Approvals.ApproveExpenseAsync(1, 2, "Looks good"), Times.Once);
    }

    [Fact]
    public async Task GetExpensesByUser_ReturnsUserExpenses()
    {
        var expenses = new List<Expense>
        {
            new() { Id = 1, Title = "User Expense", Amount = 300, UserId = 3, Status = ExpenseStatus.Pending, Category = new ExpenseCategory { Name = "Travel" }, User = new User { FirstName = "A", LastName = "B" } }
        };
        _unitOfWorkMock.Setup(u => u.Expenses.GetByUserIdAsync(3)).ReturnsAsync(expenses);

        var handler = new GetExpensesByUserHandler(_unitOfWorkMock.Object, _mapper);
        var result = await handler.Handle(new GetExpensesByUserQuery(3), CancellationToken.None);

        result.Should().HaveCount(1);
    }
}
