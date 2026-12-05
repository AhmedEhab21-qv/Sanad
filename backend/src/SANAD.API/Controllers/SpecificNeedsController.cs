using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SANAD.Application.Common;
using SANAD.Application.Features.SpecificNeeds;
using SANAD.Domain.Constants;

namespace SANAD.API.Controllers;

/// <summary>
/// Specific needs. Field Officer creates and prices; Document Reviewer records partial assistance.
/// Case access is enforced by Module 1 through ICaseService.
/// </summary>
[ApiController]
[Route("api/needs")]
[Authorize(Roles = $"{AppRoles.FieldOfficer},{AppRoles.DocumentReviewer}")]
public sealed class SpecificNeedsController(ISpecificNeedService service) : ControllerBase
{
    [HttpPost("cases/{caseId:guid}")]
    [Authorize(Roles = AppRoles.FieldOfficer)]
    [ProducesResponseType(typeof(ApiResponse<SpecificNeedDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateAsync(
        Guid caseId,
        [FromBody] CreateSpecificNeedRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var result = await service.CreateAsync(caseId, userId, GetRoles(), request, cancellationToken);
        return result.Succeeded ? StatusCode(StatusCodes.Status201Created, result) : ToError(result);
    }

    [HttpGet("cases/{caseId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<SpecificNeedDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var result = await service.ListAsync(caseId, userId, GetRoles(), cancellationToken);
        return result.Succeeded ? Ok(result) : ToError(result);
    }

    [HttpPut("{id:guid}/partial-assistance")]
    [Authorize(Roles = AppRoles.DocumentReviewer)]
    [ProducesResponseType(typeof(ApiResponse<SpecificNeedDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> RecordPartialAssistanceAsync(
        Guid id,
        [FromBody] PartialAssistanceRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var result = await service.RecordPartialAssistanceAsync(id, userId, GetRoles(), request, cancellationToken);
        return result.Succeeded ? Ok(result) : ToError(result);
    }

    private IActionResult ToError<T>(ApiResponse<T> result)
    {
        var message = result.Message ?? string.Empty;
        if (message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            return NotFound(result);
        if (message.Contains("not authorized", StringComparison.OrdinalIgnoreCase)
            || message.StartsWith("Only the", StringComparison.OrdinalIgnoreCase)
            || message.StartsWith("Only ", StringComparison.OrdinalIgnoreCase))
            return StatusCode(StatusCodes.Status403Forbidden, result);
        return BadRequest(result);
    }

    private string? GetUserId() =>
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value
        ?? User.FindFirst("sub")?.Value
        ?? User.FindFirst("nameid")?.Value;

    private IReadOnlyCollection<string> GetRoles() =>
        User.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToList();
}