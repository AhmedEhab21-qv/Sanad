using System.ComponentModel.DataAnnotations;

namespace SANAD.Application.Features.StaffAdministration;

public sealed class CreateStaffAccountRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required]
    [StringLength(128, MinimumLength = 8)]
    public string Password { get; init; } = string.Empty;

    [Required]
    [MaxLength(32)]
    public string Role { get; init; } = string.Empty;
}
