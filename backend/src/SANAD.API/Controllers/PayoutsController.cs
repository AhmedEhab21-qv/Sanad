using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SANAD.Application.Common;
using SANAD.Application.Features.Payouts;
using SANAD.Domain.Constants;

namespace SANAD.API.Controllers;

/// <summary>
/// Payout workflow: Manager authorizes, Payout Auditor reviews, Treasurer executes.
/// Responses carry only the anonymous Case ID, never family identity.
/// Endpoint paths are proposed and pending approval.
/// </summary>
[ApiController]
[Route("api/payouts")]
public sealed class PayoutsController(IPayoutService payoutService) : ControllerBase
{
    private const string PayoutRoles = $"{AppRoles.Manager},{AppRoles.PayoutAuditor},{AppRoles.Treasurer}";

    [HttpPost]
    [Authorize(Roles = AppRoles.Manager)]
    [ProducesResponseType(typeof(ApiResponse<PayoutDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<PayoutDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreatePayoutRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null)
        {
            return Unauthorized(ApiResponse<PayoutDto>.Fail("Token has no valid user identifier."));
        }

        var result = await payoutService.CreateAsync(userId, request, cancellationToken);
        return result.Succeeded
            ? Created($"/api/payouts/{result.Data!.Id}", result)
            : PayoutResult(result);
    }

    [HttpGet]
    [Authorize(Roles = PayoutRoles)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<PayoutDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAsync(
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await payoutService.GetAsync(status, page, pageSize, cancellationToken);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = PayoutRoles)]
    [ProducesResponseType(typeof(ApiResponse<PayoutDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PayoutDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        return PayoutResult(await payoutService.GetByIdAsync(id, cancellationToken));
    }

    [HttpPost("{id:guid}/authorize")]
    [Authorize(Roles = AppRoles.Manager)]
    public Task<IActionResult> AuthorizeAsync(
        [FromRoute] Guid id,
        [FromBody] AuthorizePayoutRequest? request,
        CancellationToken cancellationToken) =>
        ActAsync(userId => payoutService.AuthorizeAsync(id, userId, request ?? new AuthorizePayoutRequest(), cancellationToken));

    [HttpPost("{id:guid}/audit/approve")]
    [Authorize(Roles = AppRoles.PayoutAuditor)]
    public Task<IActionResult> ApproveAuditAsync(
        [FromRoute] Guid id,
        [FromBody] PayoutDecisionRequest? request,
        CancellationToken cancellationToken) =>
        ActAsync(userId => payoutService.ApproveAuditAsync(id, userId, request ?? new PayoutDecisionRequest(), cancellationToken));

    [HttpPost("{id:guid}/audit/return")]
    [Authorize(Roles = AppRoles.PayoutAuditor)]
    public Task<IActionResult> ReturnAuditAsync(
        [FromRoute] Guid id,
        [FromBody] PayoutDecisionRequest? request,
        CancellationToken cancellationToken) =>
        ActAsync(userId => payoutService.ReturnAuditAsync(id, userId, request ?? new PayoutDecisionRequest(), cancellationToken));

    [HttpPost("{id:guid}/execute")]
    [Authorize(Roles = AppRoles.Treasurer)]
    public Task<IActionResult> ExecuteAsync(
        [FromRoute] Guid id,
        [FromBody] ExecutePayoutRequest request,
        CancellationToken cancellationToken) =>
        ActAsync(userId => payoutService.ExecuteAsync(id, userId, request, cancellationToken));

    [HttpPost("{id:guid}/fail")]
    [Authorize(Roles = AppRoles.Treasurer)]
    public Task<IActionResult> MarkFailedAsync([FromRoute] Guid id, CancellationToken cancellationToken) =>
        ActAsync(userId => payoutService.MarkFailedAsync(id, userId, cancellationToken));

    [HttpPost("{id:guid}/retry")]
    [Authorize(Roles = AppRoles.Treasurer)]
    public Task<IActionResult> RetryAsync([FromRoute] Guid id, CancellationToken cancellationToken) =>
        ActAsync(userId => payoutService.RetryAsync(id, userId, cancellationToken));

    private async Task<IActionResult> ActAsync(Func<string, Task<ApiResponse<PayoutDto>>> action)
    {
        var userId = GetUserId();
        if (userId is null)
        {
            return Unauthorized(ApiResponse<PayoutDto>.Fail("Token has no valid user identifier."));
        }

        return PayoutResult(await action(userId));
    }

    private IActionResult PayoutResult(ApiResponse<PayoutDto> result)
    {
        if (result.Succeeded)
        {
            return Ok(result);
        }

        return result.Message?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true
            ? NotFound(result)
            : BadRequest(result);
    }

    private string? GetUserId()
    {
        var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                 ?? User.FindFirst("sub")?.Value
                 ?? User.FindFirst("nameid")?.Value;
        return string.IsNullOrWhiteSpace(id) ? null : id;
    }
}
