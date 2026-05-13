using FluentAssertions;
using ExpensoTrack.Application.DTOs;
using ExpensoTrack.Application.Validators;

namespace ExpensoTrack.Tests.Unit;

public class ValidatorTests
{
    [Fact]
    public void CreateExpenseValidator_ValidData_NoErrors()
    {
        var validator = new CreateExpenseValidator();
        var dto = new CreateExpenseDto { Title = "Test Expense", Amount = 100, CategoryId = 1 };
        var result = validator.Validate(dto);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void CreateExpenseValidator_EmptyTitle_HasError()
    {
        var validator = new CreateExpenseValidator();
        var dto = new CreateExpenseDto { Title = "", Amount = 100, CategoryId = 1 };
        var result = validator.Validate(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Title");
    }

    [Fact]
    public void CreateExpenseValidator_NegativeAmount_HasError()
    {
        var validator = new CreateExpenseValidator();
        var dto = new CreateExpenseDto { Title = "Test", Amount = -5, CategoryId = 1 };
        var result = validator.Validate(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Amount");
    }

    [Fact]
    public void CreateExpenseValidator_AmountExceedsLimit_HasError()
    {
        var validator = new CreateExpenseValidator();
        var dto = new CreateExpenseDto { Title = "Test", Amount = 200000, CategoryId = 1 };
        var result = validator.Validate(dto);
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void LoginValidator_ValidData_NoErrors()
    {
        var validator = new LoginValidator();
        var dto = new LoginDto { Email = "test@test.com", Password = "password" };
        var result = validator.Validate(dto);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void LoginValidator_InvalidEmail_HasError()
    {
        var validator = new LoginValidator();
        var dto = new LoginDto { Email = "not-an-email", Password = "password" };
        var result = validator.Validate(dto);
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateUserValidator_WeakPassword_HasError()
    {
        var validator = new CreateUserValidator();
        var dto = new CreateUserDto { Email = "a@b.com", Password = "weak", FirstName = "A", LastName = "B", RoleId = 0 };
        var result = validator.Validate(dto);
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateUserValidator_StrongPassword_NoErrors()
    {
        var validator = new CreateUserValidator();
        var dto = new CreateUserDto { Email = "a@b.com", Password = "Str0ng!Pass", FirstName = "A", LastName = "B", RoleId = 0 };
        var result = validator.Validate(dto);
        result.IsValid.Should().BeTrue();
    }
}
