using SANAD.Application.Common;

namespace SANAD.Application.Features.Families;

public interface IFamilyService
{
    Task<ApiResponse<FamilyDto>> GetMyFamilyAsync(string userId, CancellationToken cancellationToken = default);

    Task<ApiResponse<FamilyDto>> GetFamilyByIdAsync(Guid familyId, string userId, bool isStaff, CancellationToken cancellationToken = default);

    Task<ApiResponse<FamilyDto>> RegisterFamilyAsync(string userId, CreateFamilyRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<FamilyMemberDto>> AddMemberAsync(string userId, AddFamilyMemberRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a paged list of active family summaries for Manager / DocumentReviewer use.
    /// No PII is included; callers must use GetFamilyByIdAsync for the full profile.
    /// </summary>
    Task<ApiResponse<IReadOnlyList<FamilySummaryDto>>> GetAllFamiliesAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>
    /// Manager-only: soft-deletes a family profile and records the reason.
    /// </summary>
    Task<ApiResponse<FamilyDto>> DeactivateFamilyAsync(Guid familyId, string managerUserId, DeactivateFamilyRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Manager-only: restores a previously deactivated family profile.
    /// </summary>
    Task<ApiResponse<FamilyDto>> ReactivateFamilyAsync(Guid familyId, string managerUserId, CancellationToken cancellationToken = default);
}
