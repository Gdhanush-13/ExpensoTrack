using System.ComponentModel.DataAnnotations;

namespace ExpensoTrack.Domain.Entities;

public class Department
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public decimal BudgetLimit { get; set; }

    public int? ManagerId { get; set; }
    public User? Manager { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
}
