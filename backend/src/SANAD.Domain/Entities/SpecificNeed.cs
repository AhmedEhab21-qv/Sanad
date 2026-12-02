using SANAD.Domain.Constants;

namespace SANAD.Domain.Entities;

/// <summary>
/// A specific item requested for a case (not only money). The field officer sets
/// the price, and funding is tracked against it. Soft-deleted, never physically deleted.
/// </summary>
public sealed class SpecificNeed
{
    public Guid Id { get; set; }
    public Guid CaseId { get; set; }

    public string ValuedById { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    public decimal EstimatedPrice { get; set; }
    public decimal FundedAmount { get; set; }

    /// <summary>Open, Funded, Purchased, or Closed (values from the approved ERD).</summary>
    public string Status { get; set; } = NeedStatus.Open;

    /// <summary>
    /// Set by the Document Reviewer: is partial assistance suitable for this need?
    /// Null until the reviewer records a decision (requirements FR-DOC-10).
    /// </summary>
    public bool? PartialAssistanceSuitable { get; set; }

    /// <summary>Required whenever PartialAssistanceSuitable has a value.</summary>
    public string? PartialAssistanceReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedById { get; set; }
}