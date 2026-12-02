using SANAD.Domain.Entities;

namespace SANAD.Application.Features.ScoringRules;

/// <summary>
/// Persistence abstraction for scoring rule sets, implemented in Infrastructure
/// (same role as ICaseRepository in Module 1).
/// </summary>
public interface IScoringRuleSetRepository
{
    Task<ScoringRuleSet?> GetActiveAsync(CancellationToken cancellationToken = default);

    /// <summary>All rule sets, newest version first.</summary>
    Task<IReadOnlyList<ScoringRuleSet>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>The highest saved version number, or 0 when no rule set exists yet.</summary>
    Task<int> GetLatestVersionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the new rule set as the active one and deactivates the previous active rule set,
    /// as one all-or-nothing operation.
    /// </summary>
    Task AddAndActivateAsync(ScoringRuleSet ruleSet, CancellationToken cancellationToken = default);
}