using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SANAD.Application.Common;
using SANAD.Application.Features.Donations;
using SANAD.Domain.Constants;

namespace SANAD.API.Controllers;

[ApiController]
[Route("api/dev/payments")]
public sealed class DevPaymentsController(
    IPaymentSimulationService simulationService,
    IWebHostEnvironment environment) : ControllerBase
{
    [HttpPost("simulate")]
    [Authorize(Roles = AppRoles.Donor)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SimulateAsync([FromBody] SimulatePaymentRequest request, CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? User.FindFirst("sub")?.Value
                     ?? User.FindFirst("nameid")?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(ApiResponse<string>.Fail("Token has no user identifier."));
        }

        var result = await simulationService.SimulateAsync(
            userId,
            request.GatewayRef!,
            request.Succeeded!.Value,
            cancellationToken);

        return result.Succeeded
            ? Ok(ApiResponse<string>.Ok(result.Value.ToString()))
            : NotFound(ApiResponse<string>.Fail(result.Error ?? "Payment not found."));
    }
}
