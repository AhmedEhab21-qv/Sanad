using SANAD.Domain.Constants;

namespace SANAD.Domain.Scoring;

/// <summary>
/// Point values for the Health score (requirements section 5.4, approved scoring decisions 1 and 4).
/// They will later come from the active scoring rule set.
/// </summary>
public sealed record HealthScoreRules
{
    public decimal ChronicIllnessPointsPerCase { get; init; } = 25m;
    public decimal ChronicIllnessMaxPoints { get; init; } = 40m;

    public IReadOnlyDictionary<string, decimal> DisabilityPoints { get; init; } =
        new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            [DisabilitySeverity.None] = 0m,
            [DisabilitySeverity.Mild] = 15m,
            [DisabilitySeverity.Moderate] = 25m,
            [DisabilitySeverity.Severe] = 35m,
        };

    public decimal MedicalBurdenMaxPoints { get; init; } = 25m;

    public static HealthScoreRules Default { get; } = new();
}

/// <summary>
/// H = min(100, I + D + M)
/// I = chronic illness points, D = disability points,
/// M = MedicalBurdenMaxPoints * min(1, MonthlyMedicalSpend / MonthlyIncome).
/// Zero income: M is the maximum when there is medical spend, otherwise 0.
/// </summary>
public static class HealthScoreCalculator
{
    public static decimal Calculate(
        int chronicIllnessCount,
        string? disabilitySeverity,
        decimal monthlyMedicalSpend,
        decimal monthlyIncome,
        HealthScoreRules? rules = null)
    {
        rules ??= HealthScoreRules.Default;

        ArgumentOutOfRangeException.ThrowIfNegative(chronicIllnessCount);
        ArgumentOutOfRangeException.ThrowIfNegative(monthlyMedicalSpend);
        ArgumentOutOfRangeException.ThrowIfNegative(monthlyIncome);

        var chronicPoints = Math.Min(
            rules.ChronicIllnessMaxPoints,
            chronicIllnessCount * rules.ChronicIllnessPointsPerCase);

        if (!rules.DisabilityPoints.TryGetValue(disabilitySeverity ?? string.Empty, out var disabilityPoints))
        {
            throw new ArgumentException(
                $"Unknown disability severity '{disabilitySeverity}'.",
                nameof(disabilitySeverity));
        }

        decimal medicalPoints;
        if (monthlyIncome == 0m)
        {
            medicalPoints = monthlyMedicalSpend > 0m ? rules.MedicalBurdenMaxPoints : 0m;
        }
        else
        {
            medicalPoints = rules.MedicalBurdenMaxPoints * Math.Min(1m, monthlyMedicalSpend / monthlyIncome);
        }

        return Math.Min(100m, chronicPoints + disabilityPoints + medicalPoints);
    }
}