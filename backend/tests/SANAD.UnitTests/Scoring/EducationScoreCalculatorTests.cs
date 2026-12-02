using SANAD.Domain.Scoring;
using Xunit;

namespace SANAD.UnitTests.Scoring;

public class EducationScoreCalculatorTests
{
    [Fact]
    public void EducationScore_IsShareOfSchoolAgeChildrenOutOfSchool()
    {
        Assert.Equal(25m, EducationScoreCalculator.CalculateEducationScore(4, 3));
        Assert.Equal(0m, EducationScoreCalculator.CalculateEducationScore(4, 4));
        Assert.Equal(100m, EducationScoreCalculator.CalculateEducationScore(4, 0));
    }

    [Fact]
    public void EducationScore_IsZeroWhenNoSchoolAgeChildren()
    {
        Assert.Equal(0m, EducationScoreCalculator.CalculateEducationScore(0, 0));
    }

    [Fact]
    public void EducationScore_RejectsMoreChildrenInSchoolThanSchoolAge()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EducationScoreCalculator.CalculateEducationScore(2, 3));
    }

    [Fact]
    public void Calculate_CombinesEducationAndHomeConditionEquallyWeighted()
    {
        // 0.50 * 25 + 0.50 * 100
        var score = EducationScoreCalculator.Calculate(4, 3, "Poor");

        Assert.Equal(62.5m, score);
    }

    [Fact]
    public void Calculate_UsesOnlyHomeConditionWhenNoSchoolAgeChildren()
    {
        var score = EducationScoreCalculator.Calculate(0, 0, "Fair");

        Assert.Equal(25m, score);
    }

    [Fact]
    public void Calculate_RejectsUnknownHomeCondition()
    {
        Assert.Throws<ArgumentException>(() => EducationScoreCalculator.Calculate(0, 0, "Castle"));
    }
}