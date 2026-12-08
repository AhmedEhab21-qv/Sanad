using SANAD.Application.Common;
using SANAD.Application.Features.Cases;
using SANAD.Application.Features.Scoring;
using SANAD.Domain.Constants;
using SANAD.Domain.Entities;

namespace SANAD.Application.Features.Allocations;

public sealed class AllocationService(
    IAllocationRepository allocations,
    ICaseRepository cases,
    IScoreResultRepository scores,
    TimeProvider timeProvider) : IAllocationService
{
    public Task<ApiResponse<AllocationRunResultDto>> RunAsync(CancellationToken cancellationToken = default) =>
        // Reading donations and needs and saving the result happen in one transaction, so two runs
        // cannot allocate the same money or fund the same need twice.
        allocations.InSerializableTransactionAsync(() => RunCoreAsync(cancellationToken), cancellationToken);

    public async Task<ApiResponse<IReadOnlyList<AllocationDto>>> GetAsync(
        Guid? caseId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var items = await allocations.GetAsync(caseId, page, pageSize, cancellationToken);
        return ApiResponse<IReadOnlyList<AllocationDto>>.Ok(items.Select(ToDto).ToList());
    }

    private async Task<ApiResponse<AllocationRunResultDto>> RunCoreAsync(CancellationToken cancellationToken)
    {
        var donations = await allocations.GetUnallocatedDonationsAsync(cancellationToken);
        if (donations.Count == 0)
        {
            return ApiResponse<AllocationRunResultDto>.Ok(Empty());
        }

        var needs = await allocations.GetOpenNeedsAsync(cancellationToken);
        var prioritized = new List<PrioritizedNeed>();

        foreach (var group in needs.GroupBy(need => need.CaseId))
        {
            var priority = await GetPriorityAsync(group.Key, cancellationToken);
            if (priority is null)
            {
                continue;
            }

            prioritized.AddRange(group.Select(need => new PrioritizedNeed(need, priority.Value)));
        }

        var plan = AllocationPlanner.Plan(donations, prioritized);
        if (plan.Count == 0)
        {
            return ApiResponse<AllocationRunResultDto>.Ok(Empty());
        }

        var created = await allocations.ApplyAsync(plan, timeProvider.GetUtcNow().UtcDateTime, cancellationToken);
        return ApiResponse<AllocationRunResultDto>.Ok(new AllocationRunResultDto(
            created.Count,
            created.Sum(item => item.Amount),
            created.Select(ToDto).ToList()));
    }

    /// <summary>
    /// The case's latest PriorityScore, or null when the case cannot receive allocations: it must be
    /// Verified, have an approved eligibility decision and have a score.
    /// </summary>
    private async Task<decimal?> GetPriorityAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var caseEntity = await cases.GetByIdAsync(caseId, true, cancellationToken);
        if (caseEntity is null || caseEntity.IsDeleted || caseEntity.Status != CaseStatus.Verified)
        {
            return null;
        }

        var eligibility = caseEntity.Approvals
            .Where(approval => approval.Step == CaseApprovalStep.Eligibility)
            .OrderByDescending(approval => approval.DecidedAt)
            .FirstOrDefault();

        if (eligibility?.Decision != CaseApprovalDecision.Approved)
        {
            return null;
        }

        var score = await scores.GetLatestByCaseAsync(caseId, cancellationToken);
        return score?.PriorityScore;
    }

    private static AllocationRunResultDto Empty() => new(0, 0m, []);

    private static AllocationDto ToDto(DonationAllocation allocation) => new(
        allocation.Id,
        allocation.DonationId,
        allocation.CaseId,
        allocation.NeedId,
        allocation.Amount,
        allocation.AllocatedAt);
}
