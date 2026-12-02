namespace SANAD.Domain.Entities;

/// <summary>
/// A versioned set of scoring rules: the four weights, the poverty threshold,
/// and the waiting-time settings. Only one rule set is active at a time.
/// Old versions are deactivated, never deleted.
/// </summary>
public sealed class ScoringRuleSet
{
    public Guid Id { get; set; }
    public int Version { get; set; }

    public decimal WeightFinancial { get; set; }
    public decimal WeightSocial { get; set; }
    public decimal WeightHealth { get; set; }
    public decimal WeightEducation { get; set; }

    public decimal PovertyThreshold { get; set; }
    public decimal WaitLambda { get; set; }
    public int WaitMaxDays { get; set; }

    public string PointTablesJson { get; set; } = "{}";

    public bool IsActive { get; set; }
    public string CreatedById { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Each weight must be between 0 and 1, and the four weights must sum to exactly 1.00.
    /// </summary>
    public bool HasValidWeights()
    {
        var weights = new[] { WeightFinancial, WeightSocial, WeightHealth, WeightEducation };
        return weights.All(w => w >= 0m && w <= 1m) && weights.Sum() == 1.00m;
    }
}