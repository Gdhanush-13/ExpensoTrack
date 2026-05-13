using AutoMapper;
using ExpensoTrack.Application.DTOs;
using ExpensoTrack.Domain.Entities;

namespace ExpensoTrack.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Expense, ExpenseDto>()
            .ForMember(d => d.CategoryName, opt => opt.MapFrom(s => s.Category != null ? s.Category.Name : ""))
            .ForMember(d => d.UserName, opt => opt.MapFrom(s => s.User != null ? $"{s.User.FirstName} {s.User.LastName}" : ""))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()));

        CreateMap<CreateExpenseDto, Expense>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.User, opt => opt.Ignore())
            .ForMember(d => d.UserId, opt => opt.Ignore())
            .ForMember(d => d.Category, opt => opt.Ignore())
            .ForMember(d => d.Status, opt => opt.Ignore())
            .ForMember(d => d.SubmittedAt, opt => opt.Ignore())
            .ForMember(d => d.ApprovedAt, opt => opt.Ignore())
            .ForMember(d => d.ApprovalWorkflows, opt => opt.Ignore());

        CreateMap<UpdateExpenseDto, Expense>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.User, opt => opt.Ignore())
            .ForMember(d => d.UserId, opt => opt.Ignore())
            .ForMember(d => d.Category, opt => opt.Ignore())
            .ForMember(d => d.Status, opt => opt.Ignore())
            .ForMember(d => d.SubmittedAt, opt => opt.Ignore())
            .ForMember(d => d.ApprovedAt, opt => opt.Ignore())
            .ForMember(d => d.ReceiptUrl, opt => opt.Ignore())
            .ForMember(d => d.ApprovalWorkflows, opt => opt.Ignore());

        CreateMap<User, UserDto>()
            .ForMember(d => d.Role, opt => opt.MapFrom(s => s.Role.ToString()))
            .ForMember(d => d.DepartmentName, opt => opt.MapFrom(s => s.Department != null ? s.Department.Name : null));

        CreateMap<CreateUserDto, User>()
            .ForMember(d => d.PasswordHash, opt => opt.Ignore())
            .ForMember(d => d.Role, opt => opt.MapFrom(s => (Domain.Enums.UserRole)s.RoleId))
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.Department, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.RefreshToken, opt => opt.Ignore())
            .ForMember(d => d.RefreshTokenExpiryTime, opt => opt.Ignore())
            .ForMember(d => d.Expenses, opt => opt.Ignore())
            .ForMember(d => d.Approvals, opt => opt.Ignore());
    }
}
