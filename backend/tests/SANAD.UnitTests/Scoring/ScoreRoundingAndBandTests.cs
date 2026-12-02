using SANAD.Domain.Scoring;
using Xunit;

namespace SANAD.UnitTests.Scoring;

public class ScoreRoundingAndBandTests
{
    [Fact]
    public void RoundScore_RoundsMidpointsAwayFromZero()
    {
        Assert.Equal(51.63m, ScoreRounding.RoundScore(51.625m));
    }

    [Fact]
    public void RoundScore_KeepsTwoDecimals()
    {
        Assert.Equal(80.00m, ScoreRounding.RoundScore(79.996m));
    }

    [Theory]
    [InlineData(80.0, "Critical")]
    [InlineData(79.996, "Critical")]
    [InlineData(79.994, "High")]
    [InlineData(60.0, "High")]
    [InlineData(59.99, "Medium")]
    [InlineData(40.0, "Medium")]
    [InlineData(39.99, "Low")]
    [InlineData(0.0, "Low")]
    public void FromScore_UsesTheRoundedScore(double score, string expectedBand)
    {
        Assert.Equal(expectedBand, PriorityBandCalculator.FromScore((decimal)score));
    }
}