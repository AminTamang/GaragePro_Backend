using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class Admin
{
    public int AdminId { get; set; }

    [Required]
    [StringLength(100)]
    public string AdminName { get; set; } = string.Empty;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
