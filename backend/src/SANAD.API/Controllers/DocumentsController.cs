using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SANAD.Application.Common;
using SANAD.Application.Features.Documents;
using SANAD.Domain.Constants;

namespace SANAD.API.Controllers;

/// <summary>
/// Case documents. Case access is enforced by Module 1 through ICaseService;
/// upload is Beneficiary-only and review is DocumentReviewer-only.
/// </summary>
[ApiController]
[Route("api/documents")]
[Authorize(Roles = $"{AppRoles.Beneficiary},{AppRoles.Manager},{AppRoles.DocumentReviewer}")]
public sealed class DocumentsController(IDocumentService service, ILogger<DocumentsController> logger) : ControllerBase
{
    [HttpPost("cases/{caseId:guid}")]
    [Authorize(Roles = AppRoles.Beneficiary)]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [ProducesResponseType(typeof(ApiResponse<DocumentDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> UploadAsync(
        Guid caseId,
        [FromForm] string type,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        if (file is null || file.Length == 0)
        {
            return BadRequest(ApiResponse<DocumentDto>.Fail("A file is required."));
        }

        await using var stream = file.OpenReadStream();
        var result = await service.UploadAsync(caseId, userId, GetRoles(), type, file.FileName, stream, cancellationToken);

        return result.Succeeded
            ? StatusCode(StatusCodes.Status201Created, result)
            : ToError(result);
    }

    [HttpGet("cases/{caseId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<DocumentDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var result = await service.ListAsync(caseId, userId, GetRoles(), cancellationToken);
        return result.Succeeded ? Ok(result) : ToError(result);
    }

    [HttpPost("{id:guid}/verify")]
    [Authorize(Roles = AppRoles.DocumentReviewer)]
    public async Task<IActionResult> VerifyAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var result = await service.VerifyAsync(id, userId, GetRoles(), cancellationToken);
        return result.Succeeded ? Ok(result) : ToError(result);
    }

    [HttpPost("{id:guid}/reject")]
    [Authorize(Roles = AppRoles.DocumentReviewer)]
    public async Task<IActionResult> RejectAsync(
        Guid id,
        [FromBody] RejectDocumentRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var result = await service.RejectAsync(id, userId, GetRoles(), request.Reason, cancellationToken);
        return result.Succeeded ? Ok(result) : ToError(result);
    }

    [HttpGet("{id:guid}/file")]
    public async Task<IActionResult> DownloadAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var result = await service.OpenAsync(id, userId, GetRoles(), cancellationToken);
        if (!result.Succeeded || result.Data is null) return ToError(result);

        // TODO(Module 5): write an AUDITLOG record for every document view (FR-DOC-9).
        // Until then only ids are logged, never names or file contents.
        logger.LogInformation("Document {DocumentId} viewed by user {UserId}", id, userId);

        return File(result.Data.Content, result.Data.ContentType, result.Data.FileName);
    }

    private IActionResult ToError<T>(ApiResponse<T> result)
    {
        var message = result.Message ?? string.Empty;
        if (message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            return NotFound(result);
        if (message.Contains("not authorized", StringComparison.OrdinalIgnoreCase)
            || message.StartsWith("Only the", StringComparison.OrdinalIgnoreCase))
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