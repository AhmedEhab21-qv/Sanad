using System.ComponentModel.DataAnnotations;

namespace SANAD.Application.Features.StaffAdministration;

public sealed class SetStaffAccountActiveRequest
{
    [Required]
    public bool? IsActive { get; init; }
}
