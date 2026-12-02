namespace SANAD.Application.Features.ScoringRules;

public interface IScoringRuleSetService
{
    Task<ScoringRuleSetDto> CreateAsync(
        CreateScoringRuleSetRequest request,
        string actorUserId,
        CancellationToken cancellationToken = default);

    Task<ScoringRuleSetDto?> GetActiveAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ScoringRuleSetDto>> ListAsync(CancellationToken cancellationToken = default);
}