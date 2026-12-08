using System.Data;
using Microsoft.EntityFrameworkCore;
using SANAD.Application.Features.Allocations;
using SANAD.Domain.Constants;
using SANAD.Domain.Entities;
using SANAD.Domain.Enums;
using SANAD.Domain.Models;

namespace SANAD.Infrastructure.Persistence.Repositories;

public sealed class AllocationRepository(AppDbContext context) : IAllocationRepository
{
    public async Task<IReadOnlyList<UnallocatedDonation>> GetUnallocatedDonationsAsync(
        CancellationToken cancellationToken = default)
    {
        var donations = await context.Donations
            .AsNoTracking()
            .Where(donation => donation.Status == DonationStatus.Succeeded)
            .Select(donation => new
            {
                donation.Id,
                donation.CategoryId,
                donation.Amount,
                donation.FeeAmount,
                donation.ConfirmedAt,
                donation.CreatedAt
            })
            .ToListAsync(cancellationToken);

        if (donations.Count == 0)
        {
            return [];
        }

        var allocated = await context.DonationAllocations
            .AsNoTracking()
            .GroupBy(allocation => allocation.DonationId)
            .Select(group => new { DonationId = group.Key, Total = group.Sum(allocation => allocation.Amount) })
            .ToDictionaryAsync(item => item.DonationId, item => item.Total, cancellationToken);

        var categories = await context.DonationCategories
            .AsNoTracking()
            .ToDictionaryAsync(category => category.Id, category => category.Name, cancellationToken);

        return donations
            .Select(donation => new UnallocatedDonation(
                donation.Id,
                categories.GetValueOrDefault(donation.CategoryId, DonationCategoryNames.General),
                donation.Amount - donation.FeeAmount - allocated.GetValueOrDefault(donation.Id),
                donation.ConfirmedAt ?? donation.CreatedAt))
            .Where(donation => donation.Remaining > 0)
            .OrderBy(donation => donation.ConfirmedAt)
            .ToList();
    }

    public async Task<IReadOnlyList<OpenNeed>> GetOpenNeedsAsync(CancellationToken cancellationToken = default)
    {
        var needs = await context.Set<SpecificNeed>()
            .AsNoTracking()
            .Where(need => need.Status == NeedStatus.Open && need.EstimatedPrice > need.FundedAmount)
            .Select(need => new
            {
                need.Id,
                need.CaseId,
                need.Category,
                Remaining = need.EstimatedPrice - need.FundedAmount,
                need.PartialAssistanceSuitable,
                need.CreatedAt
            })
            .ToListAsync(cancellationToken);

        // Partial funding is allowed only when the Document Reviewer explicitly recorded it (FR-ALL-8).
        return needs
            .Select(need => new OpenNeed(
                need.Id,
                need.CaseId,
                need.Category,
                need.Remaining,
                need.PartialAssistanceSuitable == true,
                need.CreatedAt))
            .ToList();
    }

    public async Task<IReadOnlyList<DonationAllocation>> GetAsync(
        Guid? caseId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.DonationAllocations.AsNoTracking().AsQueryable();

        if (caseId.HasValue)
        {
            query = query.Where(allocation => allocation.CaseId == caseId.Value);
        }

        return await query
            .OrderByDescending(allocation => allocation.AllocatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DonationAllocation>> ApplyAsync(
        IReadOnlyList<PlannedAllocation> plan,
        DateTime now,
        CancellationToken cancellationToken = default)
    {
        var needIds = plan.Select(item => item.NeedId).Distinct().ToList();
        var needs = await context.Set<SpecificNeed>()
            .Where(need => needIds.Contains(need.Id))
            .ToDictionaryAsync(need => need.Id, cancellationToken);

        var created = new List<DonationAllocation>();

        foreach (var item in plan)
        {
            var need = needs[item.NeedId];

            // Last line of defence for FR-ALL-4: never fund a need beyond its price.
            if (item.Amount > need.EstimatedPrice - need.FundedAmount)
            {
                throw new InvalidOperationException("An allocation would exceed the remaining need amount.");
            }

            need.FundedAmount += item.Amount;
            if (need.FundedAmount >= need.EstimatedPrice)
            {
                need.Status = NeedStatus.Funded;
            }

            var allocation = new DonationAllocation
            {
                Id = Guid.NewGuid(),
                DonationId = item.DonationId,
                CaseId = item.CaseId,
                NeedId = item.NeedId,
                Amount = item.Amount,
                AllocatedAt = now
            };

            context.DonationAllocations.Add(allocation);
            context.LedgerEntries.Add(LedgerEntry.Create(
                LedgerEntryType.Allocation, item.Amount, null, allocation.Id, null, now));
            created.Add(allocation);
        }

        await context.SaveChangesAsync(cancellationToken);
        return created;
    }

    public async Task<T> InSerializableTransactionAsync<T>(
        Func<Task<T>> work,
        CancellationToken cancellationToken = default)
    {
        if (!context.Database.IsRelational())
        {
            return await work();
        }

        await using var transaction = await context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var result = await work();
        await transaction.CommitAsync(cancellationToken);
        return result;
    }
}
