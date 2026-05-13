using System.ComponentModel.DataAnnotations;
using ExpensoTrack.Domain.Enums;

namespace ExpensoTrack.Domain.Entities;

public class ApprovalWorkflow
{
    [Key]
    public int Id { get; set; }

    public int ExpenseId { get; set; }
    public Expense Expense { get; set; } = null!;

    public int ApproverId { get; set; }
    public User Approver { get; set; } = null!;

    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;

    [MaxLength(500)]
    public string? Comments { get; set; }

    public DateTime? ActionedAt { get; set; }
}
