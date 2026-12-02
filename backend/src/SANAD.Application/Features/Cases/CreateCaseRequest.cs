using System.ComponentModel.DataAnnotations;

namespace SANAD.Application.Features.Cases;

public sealed class CreateCaseRequest
{
    [Required]
    public required CaseSurveyRequest Survey { get; init; }
}
