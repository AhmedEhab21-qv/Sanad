namespace SANAD.Domain.Constants;

/// <summary>
/// The approved CASE.Status values from the ERD. Do not add values without approval.
/// </summary>
public static class CaseStatus
{
    public const string Draft = "Draft";
    public const string PendingReview = "PendingReview";
    public const string Verified = "Verified";
    public const string Rejected = "Rejected";
    public const string Paused = "Paused";
    public const string Withdrawn = "Withdrawn";
    public const string Closed = "Closed";

    public static readonly string[] All =
    [
        Draft,
        PendingReview,
        Verified,
        Rejected,
        Paused,
        Withdrawn,
        Closed
    ];

    /// <summary>
    /// Statuses that still represent an open case for the one-active-case rule.
    /// </summary>
    public static readonly string[] Active =
    [
        Draft,
        PendingReview,
        Verified,
        Rejected,
        Paused
    ];

    public static readonly string[] Withdrawable =
    [
        PendingReview,
        Verified,
        Rejected,
        Paused
    ];
}
