using System.ComponentModel.DataAnnotations;

namespace SANAD.Application.Features.Cases;

public sealed class CaseDecisionRequest
{
    [MaxLength(1000)]
    public string? Comment { get; init; }
}
