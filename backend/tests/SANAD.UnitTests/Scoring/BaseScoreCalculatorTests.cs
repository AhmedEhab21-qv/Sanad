using SANAD.Domain.Entities;
using SANAD.Domain.Scoring;
using Xunit;

namespace SANAD.UnitTests.Scoring;

public class BaseScoreCalculatorTests
{
    [Fact]
    public void Calculate_AppliesTheRuleSetWeights()
    {
        var ruleSet = new ScoringRuleSet
        {
            WeightFinancial = 0.35m,
            WeightSocial = 0.25m,
            WeightHealth = 0.25m,
            WeightEducation = 0.15m,
        };

        // 0.35 * 60 + 0.25 * 40 + 0.25 * 45 + 0.15 * 62.5 = 21 + 10 + 11.25 + 9.375
        var score = BaseScoreCalculator.Calculate(60m, 40m, 45m, 62.5m, ruleSet);

        Assert.Equal(51.625m, score);
    }

    [Fact]
    public void Calculate_RejectsRuleSetWithInvalidWeights()
    {
        var ruleSet = new ScoringRuleSet
        {
            WeightFinancial = 0.30m,
            WeightSocial = 0.25m,
            WeightHealth = 0.25m,
            WeightEducation = 0.10m,
        };

        Assert.Throws<InvalidOperationException>(() => BaseScoreCalculator.Calculate(1m, 1m, 1m, 1m, ruleSet));
    }
}