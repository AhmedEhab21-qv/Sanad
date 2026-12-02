using SANAD.Domain.Entities;

namespace SANAD.Application.Features.Families;

/// <summary>
/// Persistence contract for family and family-member operations.
/// Follows Clean Architecture by keeping abstractions in Application while implementation resides in Infrastructure.
/// </summary>
public interface IFamilyRepository
{
    Task<Family?> GetByIdAsync(Guid id, bool includeMembers = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// Like GetByIdAsync but bypasses the global soft-delete filter.
    /// Required to load deactivated families (e.g. for reactivation).
    /// </summary>
    Task<Family?> GetByIdIncludingDeletedAsync(Guid id, bool includeMembers = true, CancellationToken cancellationToken = default);

    Task<Family?> GetByBeneficiaryUserIdAsync(string beneficiaryUserId, bool includeMembers = true, CancellationToken cancellationToken = default);

    Task<bool> ExistsByBeneficiaryUserIdAsync(string beneficiaryUserId, CancellationToken cancellationToken = default);

    Task<bool> IsNationalIdHashUniqueAsync(string nationalIdHash, Guid? excludeMemberId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a paged list of active (non-deleted) families.
    /// Members are NOT included to keep the query lightweight; use GetByIdAsync for details.
    /// </summary>
    Task<IReadOnlyList<Family>> GetAllActiveAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    Task AddAsync(Family family, CancellationToken cancellationToken = default);

    void Update(Family family);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
