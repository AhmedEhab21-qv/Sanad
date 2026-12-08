using SANAD.Domain.Entities;

namespace SANAD.Application.Features.SpecificNeeds;

public interface ISpecificNeedRepository
{
    Task<SpecificNeed?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SpecificNeed>> ListByCaseAsync(Guid caseId, CancellationToken cancellationToken = default);

    Task AddAsync(SpecificNeed need, CancellationToken cancellationToken = default);

    /// <summary>The entity from GetByIdAsync is tracked, so this just saves the changes.</summary>
    Task UpdateAsync(SpecificNeed need, CancellationToken cancellationToken = default);
}