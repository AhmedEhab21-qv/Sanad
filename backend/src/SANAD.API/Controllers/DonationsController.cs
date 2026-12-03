using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SANAD.Application.Common;
using SANAD.Application.Features.Donations;
using SANAD.Domain.Constants;

namespace SANAD.API.Controllers;

[ApiController]
[Route("api/donations")]
public sealed class DonationsController(IDonationService donationService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = AppRoles.Donor)]
    [ProducesResponseType(typeof(ApiResponse<CreateDonationResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> CreateAsync([FromBody] CreateDonationRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null)
        {
            return Unauthorized(ApiResponse<CreateDonationResponse>.Fail("Token has no user identifier."));
        }

        var result = await donationService.CreateAsync(userId, request, cancellationToken);
        return ToActionResult(result, StatusCodes.Status201Created);
    }

    [HttpGet("mine")]
    [Authorize(Roles = AppRoles.Donor)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<DonationDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ListMineAsync(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null)
        {
            return Unauthorized(ApiResponse<IReadOnlyList<DonationDto>>.Fail("Token has no user identifier."));
        }

        var donations = await donationService.ListMineAsync(userId, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<DonationDto>>.Ok(donations));
    }

    [HttpGet]
    [Authorize(Roles = AppRoles.Manager + "," + AppRoles.Treasurer)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<DonationDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ListAllAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var donations = await donationService.ListAllAsync(page, pageSize, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<DonationDto>>.Ok(donations));
    }

    [HttpPost("{id:guid}/refund")]
    [Authorize(Roles = AppRoles.Manager)]
    [ProducesResponseType(typeof(ApiResponse<DonationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> RefundAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await donationService.RefundAsync(id, cancellationToken);
        return ToActionResult(result, StatusCodes.Status200OK);
    }

    private string? GetUserId()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? User.FindFirst("sub")?.Value
                     ?? User.FindFirst("nameid")?.Value;

        return string.IsNullOrWhiteSpace(userId) ? null : userId;
    }

    private IActionResult ToActionResult<T>(ServiceResult<T> result, int successStatusCode)
    {
        if (result.Succeeded)
        {
            return StatusCode(successStatusCode, ApiResponse<T>.Ok(result.Value!));
        }

        var body = ApiResponse<T>.Fail(result.Error ?? "The request could not be completed.");
        return result.Status switch
        {
            ServiceStatus.Invalid => BadRequest(body),
            ServiceStatus.NotFound => NotFound(body),
            ServiceStatus.Conflict => Conflict(body),
            ServiceStatus.Forbidden => StatusCode(StatusCodes.Status403Forbidden, body),
            ServiceStatus.Unavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, body),
            _ => StatusCode(StatusCodes.Status500InternalServerError, body)
        };
    }
}
