using SANAD.Domain.Constants;

namespace SANAD.Domain.Scoring;

/// <summary>
/// Point values for the Education and living score (requirements section 5.4,
/// approved scoring decisions 1 and 4). They will later come from the active scoring rule set.
/// </summary>
public sealed record EducationScoreRules
{
    public decimal EducationWeight { get; init; } = 0.50m;
    public decimal HomeWeight { get; init; } = 0.50m;

    public IReadOnlyDictionary<string, decimal> HomePoints { get; init; } =
        new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            [HomeCondition.Poor] = 100m,
            [HomeCondition.Fair] = 50m,
            [HomeCondition.Good] = 0m,
        };

    public static EducationScoreRules Default { get; } = new();
}

/// <summary>
/// E = 0.50 * Edu + 0.50 * Home
/// Edu = 100 * (1 - ChildrenInSchool / SchoolAgeChildren), and 0 when there are no school-age children.
/// More children in school than school-age children is invalid data and is rejected.
/// </summary>
public static class EducationScoreCalculator
{
    public static decimal CalculateEducationScore(int schoolAgeChildren, int childrenInSchool)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(schoolAgeChildren);
        ArgumentOutOfRangeException.ThrowIfNegative(childrenInSchool);

        if (childrenInSchool > schoolAgeChildren)
        {
            throw new ArgumentOutOfRangeException(
                nameof(childrenInSchool),
                "Children in school cannot exceed school-age children.");
        }

        if (schoolAgeChildren == 0)
        {
            return 0m;
        }

        return 100m * (1m - childrenInSchool / (decimal)schoolAgeChildren);
    }

    public static decimal Calculate(
        int schoolAgeChildren,
        int childrenInSchool,
        string? homeCondition,
        EducationScoreRules? rules = null)
    {
        rules ??= EducationScoreRules.Default;

        var educationScore = CalculateEducationScore(schoolAgeChildren, childrenInSchool);

        if (!rules.HomePoints.TryGetValue(homeCondition ?? string.Empty, out var homeScore))
        {
            throw new ArgumentException($"Unknown home condition '{homeCondition}'.", nameof(homeCondition));
        }

        return rules.EducationWeight * educationScore + rules.HomeWeight * homeScore;
    }
}