using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SANAD.Application.Common;
using SANAD.Application.Features.ScoringRules;
using SANAD.Domain.Constants;

namespace SANAD.API.Controllers;

/// <summary>
/// Scoring rule sets. Only SuperAdmin manages them (approved scoring decision 13).
/// </summary>
[ApiController]
[Route("api/scoring/rule-sets")]
[Authorize(Roles = AppRoles.SuperAdmin)]
public sealed class ScoringRuleSetsController(IScoringRuleSetService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ScoringRuleSetDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateScoringRuleSetRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(ApiResponse<ScoringRuleSetDto>.Fail("Token has no user identifier."));
        }

        var created = await service.CreateAsync(request, userId, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<ScoringRuleSetDto>.Ok(created));
    }

    [HttpGet("active")]
    [ProducesResponseType(typeof(ApiResponse<ScoringRuleSetDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetActiveAsync(CancellationToken cancellationToken)
    {
        var active = await service.GetActiveAsync(cancellationToken);
        if (active is null)
        {
            return NotFound(ApiResponse<ScoringRuleSetDto>.Fail("No active scoring rule set."));
        }

        return Ok(ApiResponse<ScoringRuleSetDto>.Ok(active));
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ScoringRuleSetDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListAsync(CancellationToken cancellationToken)
    {
        var all = await service.ListAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ScoringRuleSetDto>>.Ok(all));
    }

    private string? GetUserId() =>
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value
        ?? User.FindFirst("sub")?.Value
        ?? User.FindFirst("nameid")?.Value;
}