using Microsoft.EntityFrameworkCore;
using ExpensoTrack.Domain.Entities;

namespace ExpensoTrack.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();
    public DbSet<ApprovalWorkflow> ApprovalWorkflows => Set<ApprovalWorkflow>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Role).HasConversion<int>();
            entity.HasOne(e => e.Department)
                  .WithMany(d => d.Users)
                  .HasForeignKey(e => e.DepartmentId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.Property(e => e.BudgetLimit).HasColumnType("decimal(18,2)");
            entity.HasOne(e => e.Manager)
                  .WithMany()
                  .HasForeignKey(e => e.ManagerId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Expense>(entity =>
        {
            entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Status).HasConversion<int>();
            entity.HasOne(e => e.User)
                  .WithMany(u => u.Expenses)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Expenses)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExpenseCategory>(entity =>
        {
            entity.Property(e => e.MaxLimit).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<ApprovalWorkflow>(entity =>
        {
            entity.Property(e => e.Status).HasConversion<int>();
            entity.HasOne(e => e.Expense)
                  .WithMany(ex => ex.ApprovalWorkflows)
                  .HasForeignKey(e => e.ExpenseId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Approver)
                  .WithMany(u => u.Approvals)
                  .HasForeignKey(e => e.ApproverId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "Engineering", BudgetLimit = 50000m, ManagerId = 2 },
            new Department { Id = 2, Name = "Marketing", BudgetLimit = 30000m, ManagerId = 5 },
            new Department { Id = 3, Name = "Finance", BudgetLimit = 25000m, ManagerId = 8 }
        );

        modelBuilder.Entity<ExpenseCategory>().HasData(
            new ExpenseCategory { Id = 1, Name = "Travel", MaxLimit = 5000m },
            new ExpenseCategory { Id = 2, Name = "Office Supplies", MaxLimit = 1000m },
            new ExpenseCategory { Id = 3, Name = "Software Licenses", MaxLimit = 3000m },
            new ExpenseCategory { Id = 4, Name = "Training", MaxLimit = 4000m },
            new ExpenseCategory { Id = 5, Name = "Meals & Entertainment", MaxLimit = 2000m }
        );

        // Password: "Password123!" hashed with BCrypt placeholder (use proper hashing in production)
        var passwordHash = "AQAAAAIAAYagAAAAEH0vMAbl9YxvMnSCq5G0p4xJnlPWDE5YVqOF5iv0/LzaKHRNYIe2TP7lGnS/Vnx8Xw==";

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Email = "admin@expensotrack.com", PasswordHash = passwordHash, FirstName = "System", LastName = "Admin", Role = Domain.Enums.UserRole.Admin, DepartmentId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 2, Email = "john.manager@expensotrack.com", PasswordHash = passwordHash, FirstName = "John", LastName = "Smith", Role = Domain.Enums.UserRole.Manager, DepartmentId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 3, Email = "alice@expensotrack.com", PasswordHash = passwordHash, FirstName = "Alice", LastName = "Johnson", Role = Domain.Enums.UserRole.Employee, DepartmentId = 1, CreatedAt = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 4, Email = "bob@expensotrack.com", PasswordHash = passwordHash, FirstName = "Bob", LastName = "Williams", Role = Domain.Enums.UserRole.Employee, DepartmentId = 1, CreatedAt = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 5, Email = "sarah.manager@expensotrack.com", PasswordHash = passwordHash, FirstName = "Sarah", LastName = "Davis", Role = Domain.Enums.UserRole.Manager, DepartmentId = 2, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 6, Email = "mike@expensotrack.com", PasswordHash = passwordHash, FirstName = "Mike", LastName = "Brown", Role = Domain.Enums.UserRole.Employee, DepartmentId = 2, CreatedAt = new DateTime(2024, 2, 15, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 7, Email = "emma@expensotrack.com", PasswordHash = passwordHash, FirstName = "Emma", LastName = "Wilson", Role = Domain.Enums.UserRole.Employee, DepartmentId = 2, CreatedAt = new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 8, Email = "david.manager@expensotrack.com", PasswordHash = passwordHash, FirstName = "David", LastName = "Taylor", Role = Domain.Enums.UserRole.Manager, DepartmentId = 3, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 9, Email = "lisa@expensotrack.com", PasswordHash = passwordHash, FirstName = "Lisa", LastName = "Anderson", Role = Domain.Enums.UserRole.Employee, DepartmentId = 3, CreatedAt = new DateTime(2024, 3, 15, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 10, Email = "chris@expensotrack.com", PasswordHash = passwordHash, FirstName = "Chris", LastName = "Thomas", Role = Domain.Enums.UserRole.Employee, DepartmentId = 3, CreatedAt = new DateTime(2024, 4, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        var expenses = new List<Expense>();
        var random = new Random(42);
        string[] titles = { "Flight to NYC", "Hotel Stay", "Client Dinner", "Office Chairs", "AWS Credits", "Conference Pass", "Uber Rides", "Team Lunch", "Laptop Stand", "Marketing Ads", "Domain Renewal", "Printer Paper", "Training Course", "Parking Fee", "Cab to Airport" };
        var statuses = new[] { Domain.Enums.ExpenseStatus.Pending, Domain.Enums.ExpenseStatus.Approved, Domain.Enums.ExpenseStatus.Rejected, Domain.Enums.ExpenseStatus.Reimbursed };

        for (int i = 1; i <= 55; i++)
        {
            expenses.Add(new Expense
            {
                Id = i,
                Title = titles[random.Next(titles.Length)] + $" #{i}",
                Amount = Math.Round((decimal)(random.NextDouble() * 4500 + 50), 2),
                CategoryId = random.Next(1, 6),
                UserId = random.Next(3, 11),
                Status = statuses[random.Next(statuses.Length)],
                SubmittedAt = new DateTime(2024, random.Next(1, 13), random.Next(1, 28), 0, 0, 0, DateTimeKind.Utc),
                Description = $"Expense item {i} for business purposes"
            });
        }
        modelBuilder.Entity<Expense>().HasData(expenses);
    }
}
