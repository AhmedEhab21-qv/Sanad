namespace SANAD.Domain.Scoring;

/// <summary>
/// Rounding rules (approved scoring decision 2): full precision during the calculation,
/// round once at the end. Midpoints round away from zero.
/// </summary>
public static class ScoreRounding
{
    public const int ScoreDecimals = 2;
    public const int WaitFactorDecimals = 4;

    public static decimal RoundScore(decimal value) =>
        Math.Round(value, ScoreDecimals, MidpointRounding.AwayFromZero);

    public static decimal RoundWaitFactor(decimal value) =>
        Math.Round(value, WaitFactorDecimals, MidpointRounding.AwayFromZero);
}