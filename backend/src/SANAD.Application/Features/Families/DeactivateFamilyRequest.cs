using System.ComponentModel.DataAnnotations;

namespace SANAD.Application.Features.Families;

/// <summary>
/// Request body for the Manager deactivation endpoint.
/// A mandatory Reason field ensures the action is auditable.
/// </summary>
public sealed class DeactivateFamilyRequest
{
    [Required(ErrorMessage = "A deactivation reason is required.")]
    [StringLength(500, ErrorMessage = "Reason must be at most 500 characters.")]
    public required string Reason { get; set; }
}
