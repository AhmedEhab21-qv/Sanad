using System.Security.Cryptography;
using SANAD.Application.Common;
using SANAD.Application.Features.Cases;
using SANAD.Domain.Constants;
using SANAD.Domain.Entities;

namespace SANAD.Application.Features.Documents;

public interface IDocumentService
{
    Task<ApiResponse<DocumentDto>> UploadAsync(Guid caseId, string userId, IReadOnlyCollection<string> roles,
        string type, string fileName, Stream content, CancellationToken cancellationToken = default);

    Task<ApiResponse<IReadOnlyList<DocumentDto>>> ListAsync(Guid caseId, string userId, IReadOnlyCollection<string> roles,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<DocumentDto>> VerifyAsync(Guid documentId, string reviewerId, IReadOnlyCollection<string> roles,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<DocumentDto>> RejectAsync(Guid documentId, string reviewerId, IReadOnlyCollection<string> roles,
        string reason, CancellationToken cancellationToken = default);

    Task<ApiResponse<DocumentFileResult>> OpenAsync(Guid documentId, string userId, IReadOnlyCollection<string> roles,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Document upload, review and download (requirements FR-DOC-1..9, approved decisions 15 and 17).
/// Case access always goes through Module 1's ICaseService; Module 2 never re-implements it.
/// </summary>
public sealed class DocumentService(
    ICaseService cases,
    IDocumentRepository documents,
    IFileStorage storage,
    TimeProvider timeProvider) : IDocumentService
{
    private const int MaxBytes = 5 * 1024 * 1024;
    private const int MaxActiveDocuments = 10;

    private static readonly HashSet<string> AllowedExtensions = [".pdf", ".jpg", ".jpeg", ".png"];

    public async Task<ApiResponse<DocumentDto>> UploadAsync(
        Guid caseId, string userId, IReadOnlyCollection<string> roles,
        string type, string fileName, Stream content, CancellationToken cancellationToken = default)
    {
        if (!roles.Contains(AppRoles.Beneficiary))
        {
            return ApiResponse<DocumentDto>.Fail("Only the beneficiary can upload documents.");
        }

        if (!DocumentType.All.Contains(type))
        {
            return ApiResponse<DocumentDto>.Fail("Invalid document type.");
        }

        var extension = Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            return ApiResponse<DocumentDto>.Fail("Only PDF, JPG or PNG files are allowed.");
        }

        // Beneficiary access = own family's case only (enforced by Module 1).
        var caseResult = await cases.GetCaseByIdAsync(caseId, userId, roles, cancellationToken);
        if (!caseResult.Succeeded || caseResult.Data is null)
        {
            return ApiResponse<DocumentDto>.Fail(caseResult.Message ?? "Case not found.");
        }

        // Approved decision: uploads only while the case is Draft.
        if (caseResult.Data.Status != CaseStatus.Draft)
        {
            return ApiResponse<DocumentDto>.Fail("Documents can be uploaded only while the case is in Draft.");
        }

        if (await documents.CountActiveByCaseAsync(caseId, cancellationToken) >= MaxActiveDocuments)
        {
            return ApiResponse<DocumentDto>.Fail($"A case cannot have more than {MaxActiveDocuments} documents.");
        }

        // Read at most MaxBytes + 1 so oversized files are rejected without loading them fully.
        var buffer = new MemoryStream();
        var chunk = new byte[81920];
        int read;
        while ((read = await content.ReadAsync(chunk, cancellationToken)) > 0)
        {
            buffer.Write(chunk, 0, read);
            if (buffer.Length > MaxBytes)
            {
                return ApiResponse<DocumentDto>.Fail("The file is larger than 5 MB.");
            }
        }

        if (buffer.Length == 0)
        {
            return ApiResponse<DocumentDto>.Fail("The file is empty.");
        }

        var bytes = buffer.ToArray();
        if (!MatchesSignature(bytes, extension))
        {
            return ApiResponse<DocumentDto>.Fail("The file content does not match its type.");
        }

        var hash = Convert.ToHexString(SHA256.HashData(bytes));

        string path;
        using (var toSave = new MemoryStream(bytes))
        {
            path = await storage.SaveAsync(toSave, extension, cancellationToken);
        }

        var document = new Document
        {
            Id = Guid.NewGuid(),
            CaseId = caseId,
            Type = type,
            FilePath = path,
            FileHash = hash,
            UploadedById = userId,
            UploadedAt = timeProvider.GetUtcNow().UtcDateTime,
            Status = DocumentStatus.Draft
        };

        await documents.AddAsync(document, cancellationToken);
        return ApiResponse<DocumentDto>.Ok(ToDto(document));
    }

    public async Task<ApiResponse<IReadOnlyList<DocumentDto>>> ListAsync(
        Guid caseId, string userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default)
    {
        var access = await cases.GetCaseByIdAsync(caseId, userId, roles, cancellationToken);
        if (!access.Succeeded)
        {
            return ApiResponse<IReadOnlyList<DocumentDto>>.Fail(access.Message ?? "Not authorized.");
        }

        var list = await documents.ListByCaseAsync(caseId, cancellationToken);
        return ApiResponse<IReadOnlyList<DocumentDto>>.Ok(list.Select(ToDto).ToList());
    }

    public Task<ApiResponse<DocumentDto>> VerifyAsync(
        Guid documentId, string reviewerId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default) =>
        ReviewAsync(documentId, reviewerId, roles, DocumentStatus.Verified, null, cancellationToken);

    public async Task<ApiResponse<DocumentDto>> RejectAsync(
        Guid documentId, string reviewerId, IReadOnlyCollection<string> roles, string reason,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            return ApiResponse<DocumentDto>.Fail("A rejection reason is required.");
        }

        return await ReviewAsync(documentId, reviewerId, roles, DocumentStatus.Rejected, reason.Trim(), cancellationToken);
    }

    public async Task<ApiResponse<DocumentFileResult>> OpenAsync(
        Guid documentId, string userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default)
    {
        var document = await documents.GetByIdAsync(documentId, cancellationToken);
        if (document is null)
        {
            return ApiResponse<DocumentFileResult>.Fail("Document not found.");
        }

        var access = await cases.GetCaseByIdAsync(document.CaseId, userId, roles, cancellationToken);
        if (!access.Succeeded)
        {
            return ApiResponse<DocumentFileResult>.Fail(access.Message ?? "Not authorized.");
        }

        var extension = Path.GetExtension(document.FilePath).ToLowerInvariant();
        var contentType = extension switch
        {
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            _ => "image/jpeg"
        };

        var stream = storage.Open(document.FilePath);
        return ApiResponse<DocumentFileResult>.Ok(
            new DocumentFileResult(stream, contentType, $"{document.Type}-{document.Id}{extension}"));
    }

    private async Task<ApiResponse<DocumentDto>> ReviewAsync(
        Guid documentId, string reviewerId, IReadOnlyCollection<string> roles,
        string newStatus, string? reason, CancellationToken cancellationToken)
    {
        if (!roles.Contains(AppRoles.DocumentReviewer))
        {
            return ApiResponse<DocumentDto>.Fail("Only the document reviewer can review documents.");
        }

        var document = await documents.GetByIdAsync(documentId, cancellationToken);
        if (document is null)
        {
            return ApiResponse<DocumentDto>.Fail("Document not found.");
        }

        // Module 1 decides whether this reviewer may see the case (PendingReview or Verified only).
        var access = await cases.GetCaseByIdAsync(document.CaseId, reviewerId, roles, cancellationToken);
        if (!access.Succeeded || access.Data is null)
        {
            return ApiResponse<DocumentDto>.Fail(access.Message ?? "Not authorized.");
        }

        if (access.Data.Status != CaseStatus.PendingReview)
        {
            return ApiResponse<DocumentDto>.Fail("Documents can be reviewed only while the case is PendingReview.");
        }

        if (document.Status is not (DocumentStatus.Draft or DocumentStatus.PendingReview))
        {
            return ApiResponse<DocumentDto>.Fail("This document was already reviewed.");
        }

        document.Status = newStatus;
        document.ReviewedById = reviewerId;
        document.ReviewedAt = timeProvider.GetUtcNow().UtcDateTime;
        document.RejectionReason = reason;

        await documents.UpdateAsync(document, cancellationToken);
        return ApiResponse<DocumentDto>.Ok(ToDto(document));
    }

    private static bool MatchesSignature(byte[] b, string extension) => extension switch
    {
        ".pdf" => b.Length >= 4 && b[0] == 0x25 && b[1] == 0x50 && b[2] == 0x44 && b[3] == 0x46,
        ".png" => b.Length >= 4 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47,
        _ => b.Length >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF
    };

    private static DocumentDto ToDto(Document d) =>
        new(d.Id, d.CaseId, d.Type, d.Status, d.FileHash, d.UploadedById, d.UploadedAt,
            d.ReviewedById, d.ReviewedAt, d.RejectionReason);
}