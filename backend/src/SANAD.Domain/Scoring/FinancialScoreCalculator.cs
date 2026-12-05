using SANAD.Domain.Constants;

namespace SANAD.Domain.Scoring;

/// <summary>
/// Point values for the Financial score (requirements section 5.4, approved scoring decisions 1 and 4).
/// They will later come from the active scoring rule set.
/// </summary>
public sealed record FinancialScoreRules
{
    public IReadOnlyDictionary<string, decimal> HousingPoints { get; init; } =
        new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            [HousingType.Owned] = 0m,
            [HousingType.Rented] = 60m,
            [HousingType.NoStableHousing] = 100m,
        };

    public decimal IncomeWeight { get; init; } = 0.80m;
    public decimal HousingWeight { get; init; } = 0.20m;

    public static FinancialScoreRules Default { get; } = new();
}

/// <summary>
/// F = 0.80 * F_income + 0.20 * F_housing
/// IPC = (MonthlyIncome - MonthlyRent) / FamilySize
/// F_income = 100 * max(0, 1 - IPC / T)
/// </summary>
public static class FinancialScoreCalculator
{
    public static decimal CalculateIncomeScore(
        decimal monthlyIncome,
        decimal monthlyRent,
        int familySize,
        decimal povertyThreshold)
    {
        if (familySize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(familySize), "Family size must be at least 1.");
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(povertyThreshold);

        // Negative income after rent counts as zero income per person.
        var incomePerPerson = Math.Max(0m, (monthlyIncome - monthlyRent) / familySize);

        return 100m * Math.Max(0m, 1m - incomePerPerson / povertyThreshold);
    }

    public static decimal CalculateHousingScore(string? housingType, FinancialScoreRules? rules = null)
    {
        rules ??= FinancialScoreRules.Default;

        if (!rules.HousingPoints.TryGetValue(housingType ?? string.Empty, out var points))
        {
            throw new ArgumentException($"Unknown housing type '{housingType}'.", nameof(housingType));
        }

        return points;
    }

    public static decimal Calculate(
        decimal monthlyIncome,
        decimal monthlyRent,
        int familySize,
        string? housingType,
        decimal povertyThreshold,
        FinancialScoreRules? rules = null)
    {
        rules ??= FinancialScoreRules.Default;

        var incomeScore = CalculateIncomeScore(monthlyIncome, monthlyRent, familySize, povertyThreshold);
        var housingScore = CalculateHousingScore(housingType, rules);

        return rules.IncomeWeight * incomeScore + rules.HousingWeight * housingScore;
    }
}