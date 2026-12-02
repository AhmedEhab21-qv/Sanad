namespace SANAD.Domain.Constants;

/// <summary>
/// Proof-level status of a document (requirements FR-DOC-2). This is separate from CASE.Status.
/// </summary>
public static class DocumentStatus
{
    public const string Draft = "Draft";
    public const string PendingReview = "PendingReview";
    public const string Verified = "Verified";
    public const string Rejected = "Rejected";

    public static readonly string[] All =
    [
        Draft,
        PendingReview,
        Verified,
        Rejected
    ];
}