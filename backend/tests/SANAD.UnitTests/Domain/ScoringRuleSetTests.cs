using SANAD.Domain.Entities;
using Xunit;

namespace SANAD.UnitTests.Domain;

public sealed class ScoringRuleSetTests
{
    private static ScoringRuleSet WithWeights(decimal financial, decimal social, decimal health, decimal education) =>
        new()
        {
            WeightFinancial = financial,
            WeightSocial = social,
            WeightHealth = health,
            WeightEducation = education,
        };

    [Fact]
    public void Weights_FromRequirements_AreValid()
    {
        Assert.True(WithWeights(0.35m, 0.25m, 0.25m, 0.15m).HasValidWeights());
    }

    [Theory]
    [InlineData(0.35, 0.25, 0.25, 0.20)] // sums to 1.05
    [InlineData(0.35, 0.25, 0.25, 0.14)] // sums to 0.99
    [InlineData(0.0, 0.0, 0.0, 0.0)]     // sums to 0
    public void Weights_NotSummingToOne_AreInvalid(double f, double s, double h, double e)
    {
        Assert.False(WithWeights((decimal)f, (decimal)s, (decimal)h, (decimal)e).HasValidWeights());
    }

    [Theory]
    [InlineData(-0.10, 0.60, 0.30, 0.20)] // negative weight, sums to 1.00
    [InlineData(1.50, -0.50, 0.0, 0.0)]   // weight above 1, sums to 1.00
    public void Weights_OutsideZeroToOne_AreInvalid(double f, double s, double h, double e)
    {
        Assert.False(WithWeights((decimal)f, (decimal)s, (decimal)h, (decimal)e).HasValidWeights());
    }

    [Fact]
    public void SingleWeightOfOne_WithOthersZero_IsValid()
    {
        Assert.True(WithWeights(1.0m, 0.0m, 0.0m, 0.0m).HasValidWeights());
    }
}