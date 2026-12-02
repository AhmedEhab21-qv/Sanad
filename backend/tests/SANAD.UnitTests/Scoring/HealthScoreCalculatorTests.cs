using SANAD.Domain.Scoring;
using Xunit;

namespace SANAD.UnitTests.Scoring;

public class HealthScoreCalculatorTests
{
    [Fact]
    public void Calculate_AddsChronicDisabilityAndMedicalBurden()
    {
        // I = 25, D = 15 (Mild), M = 25 * (600 / 3000) = 5
        var score = HealthScoreCalculator.Calculate(1, "Mild", 600m, 3000m);

        Assert.Equal(45m, score);
    }

    [Fact]
    public void Calculate_CapsChronicIllnessAtForty()
    {
        var score = HealthScoreCalculator.Calculate(2, "None", 0m, 3000m);

        Assert.Equal(40m, score);
    }

    [Fact]
    public void Calculate_MaximumIsOneHundred()
    {
        // 40 + 35 + 25
        var score = HealthScoreCalculator.Calculate(2, "Severe", 3000m, 3000m);

        Assert.Equal(100m, score);
    }

    [Fact]
    public void Calculate_ZeroIncomeGivesMaximumBurdenOnlyWhenThereIsMedicalSpend()
    {
        Assert.Equal(25m, HealthScoreCalculator.Calculate(0, "None", 100m, 0m));
        Assert.Equal(0m, HealthScoreCalculator.Calculate(0, "None", 0m, 0m));
    }

    [Fact]
    public void Calculate_IgnoresCaseOfDisabilitySeverity()
    {
        var score = HealthScoreCalculator.Calculate(0, "severe", 0m, 1000m);

        Assert.Equal(35m, score);
    }

    [Fact]
    public void Calculate_RejectsUnknownDisabilitySeverity()
    {
        Assert.Throws<ArgumentException>(() => HealthScoreCalculator.Calculate(0, "Unknown", 0m, 1000m));
    }

    [Fact]
    public void Calculate_RejectsNegativeChronicIllnessCount()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => HealthScoreCalculator.Calculate(-1, "None", 0m, 1000m));
    }
}