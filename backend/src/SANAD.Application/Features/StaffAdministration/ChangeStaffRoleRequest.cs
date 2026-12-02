using System.ComponentModel.DataAnnotations;

namespace SANAD.Application.Features.StaffAdministration;

public sealed class ChangeStaffRoleRequest
{
    [Required]
    [MaxLength(32)]
    public string Role { get; init; } = string.Empty;
}
