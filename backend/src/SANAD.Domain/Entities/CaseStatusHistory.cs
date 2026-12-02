namespace SANAD.Domain.Entities;

/// <summary>
/// Immutable audit trail of case status transitions.
/// </summary>
public sealed class CaseStatusHistory
{
    public Guid Id { get; set; }

    public Guid CaseId { get; set; }

    public Case? Case { get; set; }

    public required string FromStatus { get; set; }

    public required string ToStatus { get; set; }

    public required string ReviewerId { get; set; }

    public string? Reason { get; set; }

    public DateTime ChangedAt { get; set; }
}
