using SANAD.Domain.Scoring;
using Xunit;

namespace SANAD.UnitTests.Scoring;

public class FinancialScoreCalculatorTests
{
    [Fact]
    public void IncomeScore_UsesIncomePerPersonAfterRent()
    {
        // (4000 - 800) / 4 = 800 per person; 100 * (1 - 800 / 2000) = 60
        var score = FinancialScoreCalculator.CalculateIncomeScore(4000m, 800m, 4, 2000m);

        Assert.Equal(60m, score);
    }

    [Fact]
    public void IncomeScore_IsZeroWhenIncomePerPersonReachesThreshold()
    {
        var score = FinancialScoreCalculator.CalculateIncomeScore(10000m, 0m, 2, 2000m);

        Assert.Equal(0m, score);
    }

    [Fact]
    public void IncomeScore_IsMaximumWhenIncomeAfterRentIsNegative()
    {
        var score = FinancialScoreCalculator.CalculateIncomeScore(500m, 800m, 2, 2000m);

        Assert.Equal(100m, score);
    }

    [Fact]
    public void IncomeScore_RejectsFamilySizeBelowOne()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => FinancialScoreCalculator.CalculateIncomeScore(1000m, 0m, 0, 2000m));
    }

    [Fact]
    public void HousingScore_FollowsApprovedPointsAndIgnoresCase()
    {
        Assert.Equal(0m, FinancialScoreCalculator.CalculateHousingScore("Owned"));
        Assert.Equal(60m, FinancialScoreCalculator.CalculateHousingScore("rented"));
        Assert.Equal(100m, FinancialScoreCalculator.CalculateHousingScore("NoStableHousing"));
    }

    [Fact]
    public void HousingScore_RejectsUnknownType()
    {
        Assert.Throws<ArgumentException>(() => FinancialScoreCalculator.CalculateHousingScore("Palace"));
    }

    [Fact]
    public void Calculate_CombinesIncomeAndHousingWithEightyTwentyWeights()
    {
        // Rented: 0.80 * 60 + 0.20 * 60 = 60. Owned: 0.80 * 60 + 0.20 * 0 = 48.
        Assert.Equal(60m, FinancialScoreCalculator.Calculate(4000m, 800m, 4, "Rented", 2000m));
        Assert.Equal(48m, FinancialScoreCalculator.Calculate(4000m, 800m, 4, "Owned", 2000m));
    }
}