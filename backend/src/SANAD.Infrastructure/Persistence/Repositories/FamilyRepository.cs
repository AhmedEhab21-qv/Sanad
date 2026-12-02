using Microsoft.EntityFrameworkCore;
using SANAD.Application.Features.Families;
using SANAD.Domain.Entities;

namespace SANAD.Infrastructure.Persistence.Repositories;

public sealed class FamilyRepository(AppDbContext context) : IFamilyRepository
{
    public async Task<Family?> GetByIdAsync(Guid id, bool includeMembers = true, CancellationToken cancellationToken = default)
    {
        IQueryable<Family> query = context.Families;

        if (includeMembers)
        {
            query = query.Include(f => f.Members);
        }

        return await query.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public async Task<Family?> GetByIdIncludingDeletedAsync(Guid id, bool includeMembers = true, CancellationToken cancellationToken = default)
    {
        // IgnoreQueryFilters bypasses the global !IsDeleted filter so we can find soft-deleted rows.
        IQueryable<Family> query = context.Families.IgnoreQueryFilters();

        if (includeMembers)
        {
            query = query.Include(f => f.Members);
        }

        return await query.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public async Task<Family?> GetByBeneficiaryUserIdAsync(string beneficiaryUserId, bool includeMembers = true, CancellationToken cancellationToken = default)
    {
        IQueryable<Family> query = context.Families;

        if (includeMembers)
        {
            query = query.Include(f => f.Members);
        }

        return await query.FirstOrDefaultAsync(f => f.PrimaryBeneficiaryUserId == beneficiaryUserId, cancellationToken);
    }

    public async Task<bool> ExistsByBeneficiaryUserIdAsync(string beneficiaryUserId, CancellationToken cancellationToken = default)
    {
        return await context.Families.AnyAsync(f => f.PrimaryBeneficiaryUserId == beneficiaryUserId, cancellationToken);
    }

    public async Task<bool> IsNationalIdHashUniqueAsync(string nationalIdHash, Guid? excludeMemberId = null, CancellationToken cancellationToken = default)
    {
        var query = context.FamilyMembers.IgnoreQueryFilters();

        if (excludeMemberId.HasValue)
        {
            query = query.Where(m => m.Id != excludeMemberId.Value);
        }

        return !await query.AnyAsync(m => m.NationalIdHash == nationalIdHash, cancellationToken);
    }

    public async Task<IReadOnlyList<Family>> GetAllActiveAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        // Global query filter already restricts to !IsDeleted rows.
        // Members are excluded here; callers use GetByIdAsync for details.
        return await context.Families
            .OrderByDescending(f => f.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Family family, CancellationToken cancellationToken = default)
    {
        await context.Families.AddAsync(family, cancellationToken);
    }

    public void Update(Family family)
    {
        context.Families.Update(family);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await context.SaveChangesAsync(cancellationToken);
    }
}
