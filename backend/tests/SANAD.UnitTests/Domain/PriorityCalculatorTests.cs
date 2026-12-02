using SANAD.Domain.Scoring;
using Xunit;

namespace SANAD.UnitTests.Domain;

public sealed class PriorityCalculatorTests
{
    private const decimal Lambda = 0.30m;
    private const int MaxDays = 60;

    [Theory]
    [InlineData(0, 1.00)]
    [InlineData(30, 1.15)]
    [InlineData(60, 1.30)]
    [InlineData(90, 1.30)]
    public void WaitFactor_FollowsDocumentedExamples(int waitDays, double expected)
    {
        var factor = PriorityCalculator.CalculateWaitFactor(waitDays, Lambda, MaxDays);

        Assert.Equal((decimal)expected, factor);
    }

    [Theory]
    [InlineData(30, 69)]
    [InlineData(60, 78)]
    public void PriorityScore_ForBaseScore60_FollowsDocumentedExamples(int waitDays, double expected)
    {
        var factor = PriorityCalculator.CalculateWaitFactor(waitDays, Lambda, MaxDays);

        var score = PriorityCalculator.CalculatePriorityScore(60m, factor);

        Assert.Equal((decimal)expected, score);
    }

    [Fact]
    public void PriorityScore_IsCappedAt100()
    {
        var score = PriorityCalculator.CalculatePriorityScore(90m, 1.30m);

        Assert.Equal(100m, score);
    }

    [Fact]
    public void WaitFactor_RejectsNegativeDays()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => PriorityCalculator.CalculateWaitFactor(-1, Lambda, MaxDays));
    }

    [Fact]
    public void WaitFactor_RejectsZeroMaxDays()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => PriorityCalculator.CalculateWaitFactor(10, Lambda, 0));
    }
}