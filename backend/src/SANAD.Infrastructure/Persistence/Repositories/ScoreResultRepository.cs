using Microsoft.EntityFrameworkCore;
using SANAD.Application.Features.Scoring;
using SANAD.Domain.Entities;

namespace SANAD.Infrastructure.Persistence.Repositories;

public sealed class ScoreResultRepository(AppDbContext context) : IScoreResultRepository
{
    private DbSet<ScoreResult> Results => context.Set<ScoreResult>();

    public async Task<ScoreResult?> GetLatestByCaseAsync(Guid caseId, CancellationToken cancellationToken = default)
    {
        return await Results
            .AsNoTracking()
            .Where(result => result.CaseId == caseId)
            .OrderByDescending(result => result.CalculatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(ScoreResult result, CancellationToken cancellationToken = default)
    {
        Results.Add(result);
        await context.SaveChangesAsync(cancellationToken);
    }
}