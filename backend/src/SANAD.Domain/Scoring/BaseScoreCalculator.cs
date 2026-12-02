using SANAD.Domain.Entities;

namespace SANAD.Domain.Scoring;

/// <summary>
/// BaseScore = wF * F + wS * S + wH * H + wE * E, using the weights of a valid rule set.
/// </summary>
public static class BaseScoreCalculator
{
    public static decimal Calculate(
        decimal financialScore,
        decimal socialScore,
        decimal healthScore,
        decimal educationScore,
        ScoringRuleSet ruleSet)
    {
        ArgumentNullException.ThrowIfNull(ruleSet);

        if (!ruleSet.HasValidWeights())
        {
            throw new InvalidOperationException("The scoring rule set weights are not valid.");
        }

        return ruleSet.WeightFinancial * financialScore
             + ruleSet.WeightSocial * socialScore
             + ruleSet.WeightHealth * healthScore
             + ruleSet.WeightEducation * educationScore;
    }
}