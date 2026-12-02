using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SANAD.API.Authorization;
using SANAD.Application.Common;
using SANAD.Application.Features.StaffAdministration;

namespace SANAD.API.Controllers;

[ApiController]
[Route("api/admin/staff")]
[Authorize(Policy = AuthorizationPolicies.StaffAdministration)]
public sealed class StaffAdministrationController(
    IStaffAdministrationService staffAdministration,
    IHostEnvironment environment) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<StaffAccountDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
    {
        var accounts = await staffAdministration.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<StaffAccountDto>>.Ok(accounts));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateStaffAccountRequest request,
        CancellationToken cancellationToken)
    {
        var unavailable = EnsureAuditIntegration();
        if (unavailable is not null)
        {
            return unavailable;
        }

        var result = await staffAdministration.CreateAsync(request, cancellationToken);
        return result.Succeeded
            ? StatusCode(
                StatusCodes.Status201Created,
                ApiResponse<StaffAccountDto>.Ok(result.Data!))
            : Failure(result);
    }

    [HttpPut("{userId}/role")]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ChangeRoleAsync(
        string userId,
        [FromBody] ChangeStaffRoleRequest request,
        CancellationToken cancellationToken)
    {
        var unavailable = EnsureAuditIntegration();
        if (unavailable is not null)
        {
            return unavailable;
        }

        var result = await staffAdministration.ChangeRoleAsync(userId, request, cancellationToken);
        return result.Succeeded ? Ok(ApiResponse<StaffAccountDto>.Ok(result.Data!)) : Failure(result);
    }

    [HttpPut("{userId}/activation")]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<StaffAccountDto>), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> SetActiveAsync(
        string userId,
        [FromBody] SetStaffAccountActiveRequest request,
        CancellationToken cancellationToken)
    {
        var unavailable = EnsureAuditIntegration();
        if (unavailable is not null)
        {
            return unavailable;
        }

        var result = await staffAdministration.SetActiveAsync(userId, request.IsActive, cancellationToken);
        return result.Succeeded ? Ok(ApiResponse<StaffAccountDto>.Ok(result.Data!)) : Failure(result);
    }

    private IActionResult? EnsureAuditIntegration() =>
        environment.IsDevelopment()
            ? null
            : StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                ApiResponse<StaffAccountDto>.Fail(
                    "Staff administration mutations are unavailable until audit logging is integrated."));

    private IActionResult Failure(StaffAdministrationResult<StaffAccountDto> result)
    {
        var response = ApiResponse<StaffAccountDto>.Fail(result.Error ?? "Staff administration request failed.");
        return result.Failure switch
        {
            StaffAdministrationFailure.InvalidRequest => BadRequest(response),
            StaffAdministrationFailure.NotFound => NotFound(response),
            StaffAdministrationFailure.Conflict => Conflict(response),
            _ => StatusCode(StatusCodes.Status500InternalServerError, response)
        };
    }
}
