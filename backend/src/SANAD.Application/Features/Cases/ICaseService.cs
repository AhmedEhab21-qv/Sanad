using SANAD.Application.Common;

namespace SANAD.Application.Features.Cases;

public interface ICaseService
{
    Task<ApiResponse<CaseDto>> CreateCaseAsync(string userId, CreateCaseRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<CaseDto>> GetCaseByIdAsync(Guid caseId, string userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default);

    Task<ApiResponse<IReadOnlyList<CaseDto>>> GetMyCasesAsync(string userId, CancellationToken cancellationToken = default);

    Task<ApiResponse<IReadOnlyList<CaseDto>>> GetAllCasesAsync(string userId, IReadOnlyCollection<string> roles, int page, int pageSize, CancellationToken cancellationToken = default);

    Task<ApiResponse<CaseDto>> SubmitCaseAsync(Guid caseId, string userId, CancellationToken cancellationToken = default);

    Task<ApiResponse<CaseDto>> UpdateSurveyAsync(Guid caseId, string userId, IReadOnlyCollection<string> roles, UpdateCaseSurveyRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<CaseDto>> RecordApprovalAsync(Guid caseId, string actorId, IReadOnlyCollection<string> roles, string step, string decision, CaseDecisionRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<CaseDto>> ReturnToDraftAsync(Guid caseId, string userId, CancellationToken cancellationToken = default);

    Task<ApiResponse<CaseDto>> WithdrawCaseAsync(Guid caseId, string userId, CaseDecisionRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Application contract for Module 4: called automatically after the final payout is executed.
    /// No HTTP endpoint is exposed because allocation and payout are not implemented in Module 1.
    /// </summary>
    Task<ApiResponse<CaseDto>> CloseAfterFinalPayoutAsync(Guid caseId, string actorId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Pauses the family's open case when the Manager deactivates the family.
    /// Mutates tracked entities; caller saves changes atomically with the family update.
    /// </summary>
    Task PauseActiveCaseForFamilyAsync(Guid familyId, string actorId, string reason, CancellationToken cancellationToken = default);

    /// <summary>
    /// Resumes the family's paused case from the status stored in CASESTATUSHISTORY.
    /// Mutates tracked entities; caller saves changes atomically with the family update.
    /// </summary>
    Task ResumePausedCaseForFamilyAsync(Guid familyId, string actorId, CancellationToken cancellationToken = default);
}
