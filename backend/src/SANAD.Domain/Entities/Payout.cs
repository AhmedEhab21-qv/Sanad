using SANAD.Domain.Enums;

namespace SANAD.Domain.Entities;

/// <summary>
/// A release of funds for a case. Workflow: Manager authorizes, Payout Auditor reviews,
/// Treasurer executes. Financial record: never physically deleted.
/// </summary>
public class Payout
{
    public Guid Id { get; set; }

    /// <summary>FK to CASE (owned by Module 1).</summary>
    public Guid CaseId { get; set; }

    public decimal Amount { get; set; }

    public PayoutStatus Status { get; set; }

    public PayoutMethod Method { get; set; }

    /// <summary>Transfer reference recorded by the Treasurer on execution.</summary>
    public string? Reference { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ExecutedAt { get; set; }

    public ICollection<PayoutApproval> Approvals { get; set; } = new List<PayoutApproval>();
}
