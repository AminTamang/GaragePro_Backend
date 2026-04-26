using Microsoft.AspNetCore.Identity;

namespace GaragePro.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string AppRole { get; set; } = "Customer";
    public int? CustomerId { get; set; }
    public int? StaffId { get; set; }
}
