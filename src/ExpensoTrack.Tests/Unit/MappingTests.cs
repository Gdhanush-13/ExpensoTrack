using AutoMapper;
using FluentAssertions;
using ExpensoTrack.Application.DTOs;
using ExpensoTrack.Application.Mappings;
using ExpensoTrack.Domain.Entities;
using ExpensoTrack.Domain.Enums;

namespace ExpensoTrack.Tests.Unit;

public class MappingTests
{
    private readonly IMapper _mapper;

    public MappingTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public void MappingProfile_IsValid()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        config.AssertConfigurationIsValid();
    }

    [Fact]
    public void Expense_To_ExpenseDto_Maps()
    {
        var expense = new Expense
        {
            Id = 1, Title = "Test", Amount = 100, Status = ExpenseStatus.Approved,
            Category = new ExpenseCategory { Name = "Travel" },
            User = new User { FirstName = "John", LastName = "Doe" }
        };

        var dto = _mapper.Map<ExpenseDto>(expense);

        dto.Title.Should().Be("Test");
        dto.Amount.Should().Be(100);
        dto.Status.Should().Be("Approved");
        dto.CategoryName.Should().Be("Travel");
        dto.UserName.Should().Be("John Doe");
    }

    [Fact]
    public void CreateExpenseDto_To_Expense_Maps()
    {
        var dto = new CreateExpenseDto { Title = "New", Amount = 50, CategoryId = 2, Description = "Desc" };
        var expense = _mapper.Map<Expense>(dto);

        expense.Title.Should().Be("New");
        expense.Amount.Should().Be(50);
        expense.CategoryId.Should().Be(2);
    }

    [Fact]
    public void User_To_UserDto_Maps()
    {
        var user = new User
        {
            Id = 1, Email = "a@b.com", FirstName = "A", LastName = "B",
            Role = UserRole.Manager, Department = new Department { Name = "Engineering" }
        };

        var dto = _mapper.Map<UserDto>(user);

        dto.Email.Should().Be("a@b.com");
        dto.Role.Should().Be("Manager");
        dto.DepartmentName.Should().Be("Engineering");
    }
}
