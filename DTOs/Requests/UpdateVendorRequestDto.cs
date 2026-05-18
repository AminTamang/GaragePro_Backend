using System.ComponentModel.DataAnnotations;

namespace GaragePro.DTOs.Requests;

public class UpdateVendorRequestDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Phone]
    [StringLength(15)]
    public string? Phone { get; set; }

    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }
}
