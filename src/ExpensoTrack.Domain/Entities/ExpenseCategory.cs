using System.ComponentModel.DataAnnotations;

namespace ExpensoTrack.Domain.Entities;

public class ExpenseCategory
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public decimal MaxLimit { get; set; }

    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
