using SANAD.Domain.Entities;

namespace SANAD.Application.Features.Allocations;

public interface IAllocationRepository
{
    /// <summary>Succeeded donations that still have money to allocate, net of fees.</summary>
    Task<IReadOnlyList<UnallocatedDonation>> GetUnallocatedDonationsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OpenNeed>> GetOpenNeedsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DonationAllocation>> GetAsync(
        Guid? caseId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the planned allocations, the matching Allocation ledger entries and the funding of each
    /// need in one save. A need that becomes fully funded is marked Funded.
    /// </summary>
    Task<IReadOnlyList<DonationAllocation>> ApplyAsync(
        IReadOnlyList<PlannedAllocation> plan,
        DateTime now,
        CancellationToken cancellationToken = default);

    /// <summary>Runs the work in one serializable transaction, or just runs it where there are none.</summary>
    Task<T> InSerializableTransactionAsync<T>(Func<Task<T>> work, CancellationToken cancellationToken = default);
}
