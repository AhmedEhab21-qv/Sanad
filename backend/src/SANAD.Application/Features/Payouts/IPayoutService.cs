using SANAD.Application.Common;

namespace SANAD.Application.Features.Payouts;

public interface IPayoutService
{
    Task<ApiResponse<PayoutDto>> CreateAsync(string actorId, CreatePayoutRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<IReadOnlyList<PayoutDto>>> GetAsync(string? status, int page, int pageSize, CancellationToken cancellationToken = default);

    Task<ApiResponse<PayoutDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ApiResponse<PayoutDto>> AuthorizeAsync(Guid id, string actorId, AuthorizePayoutRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<PayoutDto>> ApproveAuditAsync(Guid id, string actorId, PayoutDecisionRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<PayoutDto>> ReturnAuditAsync(Guid id, string actorId, PayoutDecisionRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<PayoutDto>> ExecuteAsync(Guid id, string actorId, ExecutePayoutRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<PayoutDto>> MarkFailedAsync(Guid id, string actorId, CancellationToken cancellationToken = default);

    Task<ApiResponse<PayoutDto>> RetryAsync(Guid id, string actorId, CancellationToken cancellationToken = default);
}
