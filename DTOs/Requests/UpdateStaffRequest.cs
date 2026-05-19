using System.ComponentModel.DataAnnotations;

namespace GaragePro.DTOs.Requests;

public class UpdateStaffRequest
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string StaffRole { get; set; } = "Staff";

    [Phone]
    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    public bool? IsActive { get; set; }
}
