using System.ComponentModel.DataAnnotations;

namespace SANAD.Application.Features.Cases;

public sealed class CaseApprovalRequest
{
    [Required]
    [MaxLength(50)]
    public required string Step { get; init; }

    [Required]
    [MaxLength(50)]
    public required string Decision { get; init; }

    [MaxLength(1000)]
    public string? Comment { get; init; }
}
