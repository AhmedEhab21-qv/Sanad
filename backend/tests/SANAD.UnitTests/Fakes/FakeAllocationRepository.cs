using SANAD.Application.Features.Allocations;
using SANAD.Domain.Entities;
using SANAD.Domain.Enums;

namespace SANAD.UnitTests.Fakes;

internal sealed class FakeAllocationRepository : IAllocationRepository
{
    public List<UnallocatedDonation> Donations { get; } = [];

    public List<OpenNeed> Needs { get; } = [];

    public List<DonationAllocation> Allocations { get; } = [];

    public List<LedgerEntry> Ledger { get; } = [];

    public Task<IReadOnlyList<UnallocatedDonation>> GetUnallocatedDonationsAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<UnallocatedDonation>>(Donations.Where(item => item.Remaining > 0).ToList());

    public Task<IReadOnlyList<OpenNeed>> GetOpenNeedsAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<OpenNeed>>(Needs.Where(item => item.Remaining > 0).ToList());

    public Task<IReadOnlyList<DonationAllocation>> GetAsync(
        Guid? caseId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IEnumerable<DonationAllocation> query = Allocations;
        if (caseId.HasValue)
        {
            query = query.Where(item => item.CaseId == caseId.Value);
        }

        return Task.FromResult<IReadOnlyList<DonationAllocation>>(
            query.Skip((page - 1) * pageSize).Take(pageSize).ToList());
    }

    public Task<IReadOnlyList<DonationAllocation>> ApplyAsync(
        IReadOnlyList<PlannedAllocation> plan,
        DateTime now,
        CancellationToken cancellationToken = default)
    {
        var created = new List<DonationAllocation>();

        foreach (var item in plan)
        {
            var allocation = new DonationAllocation
            {
                Id = Guid.NewGuid(),
                DonationId = item.DonationId,
                CaseId = item.CaseId,
                NeedId = item.NeedId,
                Amount = item.Amount,
                AllocatedAt = now
            };

            Allocations.Add(allocation);
            created.Add(allocation);
            Ledger.Add(LedgerEntry.Create(LedgerEntryType.Allocation, item.Amount, null, allocation.Id, null, now));

            var donationIndex = Donations.FindIndex(donation => donation.DonationId == item.DonationId);
            Donations[donationIndex] = Donations[donationIndex] with { Remaining = Donations[donationIndex].Remaining - item.Amount };

            var needIndex = Needs.FindIndex(need => need.NeedId == item.NeedId);
            Needs[needIndex] = Needs[needIndex] with { Remaining = Needs[needIndex].Remaining - item.Amount };
        }

        return Task.FromResult<IReadOnlyList<DonationAllocation>>(created);
    }

    public Task<T> InSerializableTransactionAsync<T>(Func<Task<T>> work, CancellationToken cancellationToken = default) =>
        work();
}
