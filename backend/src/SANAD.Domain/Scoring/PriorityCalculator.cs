namespace SANAD.Domain.Scoring;

/// <summary>
/// Waiting-time factor and priority score (requirements section 5.4).
/// Pure functions: no database, no clock, no dependencies, so they are easy to test.
/// </summary>
public static class PriorityCalculator
{
    /// <summary>
    /// W = 1 + lambda * (min(D, Dmax) / Dmax)
    /// D = waiting days, lambda = maximum boost, Dmax = days after which the boost stops growing.
    /// </summary>
    public static decimal CalculateWaitFactor(int waitDays, decimal lambda, int maxDays)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(waitDays);
        ArgumentOutOfRangeException.ThrowIfNegative(lambda);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDays);

        var cappedDays = Math.Min(waitDays, maxDays);
        return 1m + lambda * (cappedDays / (decimal)maxDays);
    }

    /// <summary>
    /// PriorityScore = min(100, BaseScore * W)
    /// </summary>
    public static decimal CalculatePriorityScore(decimal baseScore, decimal waitFactor)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(baseScore);

        return Math.Min(100m, baseScore * waitFactor);
    }
}