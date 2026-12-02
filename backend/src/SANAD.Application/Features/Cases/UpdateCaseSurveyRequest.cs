using System.ComponentModel.DataAnnotations;

namespace SANAD.Application.Features.Cases;

public sealed class UpdateCaseSurveyRequest
{
    [Required]
    public required CaseSurveyRequest Survey { get; init; }
}
