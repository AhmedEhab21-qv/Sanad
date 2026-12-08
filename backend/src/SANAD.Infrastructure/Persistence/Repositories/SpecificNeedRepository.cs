using Microsoft.EntityFrameworkCore;
using SANAD.Application.Features.SpecificNeeds;
using SANAD.Domain.Entities;

namespace SANAD.Infrastructure.Persistence.Repositories;

public sealed class SpecificNeedRepository(AppDbContext context) : ISpecificNeedRepository
{
    private DbSet<SpecificNeed> Needs => context.Set<SpecificNeed>();

    public async Task<SpecificNeed?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await Needs.FirstOrDefaultAsync(need => need.Id == id, cancellationToken);

    public async Task<IReadOnlyList<SpecificNeed>> ListByCaseAsync(Guid caseId, CancellationToken cancellationToken = default) =>
        await Needs
            .AsNoTracking()
            .Where(need => need.CaseId == caseId)
            .OrderBy(need => need.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(SpecificNeed need, CancellationToken cancellationToken = default)
    {
        Needs.Add(need);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(SpecificNeed need, CancellationToken cancellationToken = default) =>
        await context.SaveChangesAsync(cancellationToken);
}