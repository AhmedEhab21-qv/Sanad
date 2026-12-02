using SANAD.Domain.Entities;

namespace SANAD.Application.Features.Scoring;

public interface IScoreResultRepository
{
    /// <summary>The most recent result of a case, or null when it was never scored.</summary>
    Task<ScoreResult?> GetLatestByCaseAsync(Guid caseId, CancellationToken cancellationToken = default);

    /// <summary>Appends a result. Results are never updated or deleted (approved scoring decision 9).</summary>
    Task AddAsync(ScoreResult result, CancellationToken cancellationToken = default);
}