using SANAD.Domain.Constants;

namespace SANAD.Domain.Scoring;

/// <summary>
/// Priority band from the PriorityScore (approved scoring decision 2).
/// The score is rounded first, so the band always matches the number people see.
/// </summary>
public static class PriorityBandCalculator
{
    public static string FromScore(decimal priorityScore)
    {
        var rounded = ScoreRounding.RoundScore(priorityScore);

        if (rounded >= 80m) return PriorityBand.Critical;
        if (rounded >= 60m) return PriorityBand.High;
        if (rounded >= 40m) return PriorityBand.Medium;
        return PriorityBand.Low;
    }
}