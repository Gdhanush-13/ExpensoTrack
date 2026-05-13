using System.ComponentModel.DataAnnotations;
using ExpensoTrack.Domain.Enums;

namespace ExpensoTrack.Domain.Entities;

public class Expense
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public int CategoryId { get; set; }
    public ExpenseCategory Category { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public ExpenseStatus Status { get; set; } = ExpenseStatus.Pending;

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ApprovedAt { get; set; }

    [MaxLength(500)]
    public string? ReceiptUrl { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    public ICollection<ApprovalWorkflow> ApprovalWorkflows { get; set; } = new List<ApprovalWorkflow>();
}
