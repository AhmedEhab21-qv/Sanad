using Microsoft.EntityFrameworkCore;
using SANAD.Application.Features.ScoringRules;
using SANAD.Domain.Entities;

namespace SANAD.Infrastructure.Persistence.Repositories;

public sealed class ScoringRuleSetRepository(AppDbContext context) : IScoringRuleSetRepository
{
    private DbSet<ScoringRuleSet> RuleSets => context.Set<ScoringRuleSet>();

    public async Task<ScoringRuleSet?> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await RuleSets
            .AsNoTracking()
            .FirstOrDefaultAsync(ruleSet => ruleSet.IsActive, cancellationToken);
    }

    public async Task<IReadOnlyList<ScoringRuleSet>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await RuleSets
            .AsNoTracking()
            .OrderByDescending(ruleSet => ruleSet.Version)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetLatestVersionAsync(CancellationToken cancellationToken = default)
    {
        return await RuleSets.MaxAsync(ruleSet => (int?)ruleSet.Version, cancellationToken) ?? 0;
    }

    public async Task AddAndActivateAsync(ScoringRuleSet ruleSet, CancellationToken cancellationToken = default)
    {
        // The in-memory test provider has no transactions; SQL Server does.
        await using var transaction = context.Database.IsRelational()
            ? await context.Database.BeginTransactionAsync(cancellationToken)
            : null;

        // Deactivate the old rule set first, so the "only one active" unique index is never violated.
        var previous = await RuleSets.Where(ruleSet => ruleSet.IsActive).ToListAsync(cancellationToken);
        foreach (var item in previous)
        {
            item.IsActive = false;
        }

        await context.SaveChangesAsync(cancellationToken);

        RuleSets.Add(ruleSet);
        await context.SaveChangesAsync(cancellationToken);

        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
        }
    }
}