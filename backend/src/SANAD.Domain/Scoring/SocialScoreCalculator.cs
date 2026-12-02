namespace SANAD.Domain.Scoring;

/// <summary>
/// Point values for the Social score. These are the source defaults from the
/// requirements (section 5.4). The final values still need approval and will
/// later come from the active scoring rule set, so they are not hard-coded
/// inside the calculator.
/// </summary>
public sealed record SocialScoreRules
{
    public IReadOnlyDictionary<string, decimal> ProviderStatusPoints { get; init; } =
        new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            ["Widow"] = 50m,
            ["OrphanHousehold"] = 50m,
            ["DisabledProvider"] = 45m,
            ["Unemployed"] = 40m,
            ["DailyWorker"] = 35m,
        };

    /// <summary>Points for any provider status not listed above ("other").</summary>
    public decimal OtherProviderPoints { get; init; } = 0m;

    public int FreeFamilyMembers { get; init; } = 2;
    public decimal PointsPerExtraMember { get; init; } = 5m;
    public decimal FamilySizeMaxPoints { get; init; } = 25m;

    public decimal PointsPerChildUnderSix { get; init; } = 8m;
    public decimal ChildrenMaxPoints { get; init; } = 25m;

    public static SocialScoreRules Default { get; } = new();
}

/// <summary>
/// S = min(100, P + Z + C)
/// P = provider status points, Z = family size points, C = children under six points.
/// </summary>
public static class SocialScoreCalculator
{
    public static decimal Calculate(
        string? providerStatus,
        int familySize,
        int childrenUnderSix,
        SocialScoreRules? rules = null)
    {
        rules ??= SocialScoreRules.Default;

        ArgumentOutOfRangeException.ThrowIfNegative(familySize);
        ArgumentOutOfRangeException.ThrowIfNegative(childrenUnderSix);

        var providerPoints = rules.ProviderStatusPoints.TryGetValue(providerStatus ?? string.Empty, out var points)
            ? points
            : rules.OtherProviderPoints;

        var extraMembers = Math.Max(0, familySize - rules.FreeFamilyMembers);
        var familySizePoints = Math.Min(rules.FamilySizeMaxPoints, extraMembers * rules.PointsPerExtraMember);

        var childrenPoints = Math.Min(rules.ChildrenMaxPoints, childrenUnderSix * rules.PointsPerChildUnderSix);

        return Math.Min(100m, providerPoints + familySizePoints + childrenPoints);
    }
}