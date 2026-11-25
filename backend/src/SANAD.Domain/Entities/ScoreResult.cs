namespace SANAD.Domain.Entities;

/// <summary>
/// The result of scoring one case with one version of the scoring rules.
/// Keeps the full breakdown so the score can be audited later.
/// </summary>
public sealed class ScoreResult
{
    public Guid Id { get; set; }

    public Guid CaseId { get; set; }
    public Guid RuleSetId { get; set; }

    public decimal FinancialScore { get; set; }
    public decimal SocialScore { get; set; }
    public decimal HealthScore { get; set; }
    public decimal EducationScore { get; set; }

    public decimal BaseScore { get; set; }
    public int WaitDays { get; set; }
    public decimal WaitFactor { get; set; }
    public decimal PriorityScore { get; set; }
    public string PriorityBand { get; set; } = string.Empty;

    public DateTime CalculatedAt { get; set; }
}