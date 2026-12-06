using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SANAD.Application.Common;
using SANAD.Application.Features.Allocations;
using SANAD.Domain.Constants;

namespace SANAD.API.Controllers;

/// <summary>
/// Fund allocation. The run allocates confirmed donations to eligible verified cases by priority
/// and never authorizes or executes a payout. The list lets the Manager review the results.
/// Endpoint paths are proposed and pending approval.
/// </summary>
[ApiController]
[Route("api/allocations")]
[Authorize(Roles = AppRoles.Manager)]
public sealed class AllocationsController(IAllocationService allocationService) : ControllerBase
{
    [HttpPost("run")]
    [ProducesResponseType(typeof(ApiResponse<AllocationRunResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> RunAsync(CancellationToken cancellationToken)
    {
        var result = await allocationService.RunAsync(cancellationToken);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<AllocationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAsync(
        [FromQuery] Guid? caseId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await allocationService.GetAsync(caseId, page, pageSize, cancellationToken);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }
}
