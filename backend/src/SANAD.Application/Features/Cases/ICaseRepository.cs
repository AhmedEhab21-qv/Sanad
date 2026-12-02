using SANAD.Domain.Entities;

namespace SANAD.Application.Features.Cases;

public interface ICaseRepository
{
    Task<Case?> GetByIdAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Case>> GetByFamilyIdAsync(Guid familyId, bool includeDetails = true, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Case>> GetAllAsync(int page, int pageSize, bool includeDetails = true, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Case>> GetByStatusesAsync(IReadOnlyCollection<string> statuses, int page, int pageSize, bool includeDetails = true, CancellationToken cancellationToken = default);

    Task<bool> HasOpenCaseForFamilyAsync(Guid familyId, CancellationToken cancellationToken = default, Guid? excludedCaseId = null);

    Task<Case?> GetOpenCaseForFamilyAsync(Guid familyId, CancellationToken cancellationToken = default);

    Task<Case?> GetPausedCaseForFamilyAsync(Guid familyId, CancellationToken cancellationToken = default);

    Task AddAsync(Case caseEntity, CancellationToken cancellationToken = default);

    Task AddApprovalAsync(CaseApproval approval, CancellationToken cancellationToken = default);

    Task AddStatusHistoryAsync(CaseStatusHistory history, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
