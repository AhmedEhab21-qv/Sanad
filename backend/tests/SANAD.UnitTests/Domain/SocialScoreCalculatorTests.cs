using SANAD.Domain.Scoring;
using Xunit;

namespace SANAD.UnitTests.Domain;

public sealed class SocialScoreCalculatorTests
{
    // Provider status points (P). Family size 2 and no children, so Z = 0 and C = 0.
    [Theory]
    [InlineData("Widow", 50)]
    [InlineData("OrphanHousehold", 50)]
    [InlineData("DisabledProvider", 45)]
    [InlineData("Unemployed", 40)]
    [InlineData("DailyWorker", 35)]
    [InlineData("SomethingElse", 0)]
    [InlineData(null, 0)]
    public void ProviderStatus_GivesTheDocumentedPoints(string? providerStatus, double expected)
    {
        var score = SocialScoreCalculator.Calculate(providerStatus, familySize: 2, childrenUnderSix: 0);

        Assert.Equal((decimal)expected, score);
    }

    // Family size points (Z): 5 points per member above 2, capped at 25.
    [Theory]
    [InlineData(2, 0)]
    [InlineData(3, 5)]
    [InlineData(4, 10)]
    [InlineData(7, 25)]
    [InlineData(10, 25)]
    public void FamilySize_GivesFivePointsPerMemberAboveTwo_CappedAt25(int familySize, double expected)
    {
        var score = SocialScoreCalculator.Calculate("Other", familySize, childrenUnderSix: 0);

        Assert.Equal((decimal)expected, score);
    }

    // Children under six points (C): 8 points per child, capped at 25.
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 8)]
    [InlineData(3, 24)]
    [InlineData(4, 25)]
    public void ChildrenUnderSix_GiveEightPointsEach_CappedAt25(int children, double expected)
    {
        var score = SocialScoreCalculator.Calculate("Other", familySize: 2, childrenUnderSix: children);

        Assert.Equal((decimal)expected, score);
    }

    [Fact]
    public void Score_IsTheSumOfProviderFamilySizeAndChildrenPoints()
    {
        // Unemployed 40 + (5 members: 3 extra * 5 = 15) + (2 children * 8 = 16) = 71
        var score = SocialScoreCalculator.Calculate("Unemployed", familySize: 5, childrenUnderSix: 2);

        Assert.Equal(71m, score);
    }

    [Fact]
    public void MaximumScore_IsOneHundred()
    {
        // Widow 50 + family size 25 + children 25 = 100
        var score = SocialScoreCalculator.Calculate("Widow", familySize: 10, childrenUnderSix: 4);

        Assert.Equal(100m, score);
    }

    [Fact]
    public void Score_IsCappedAtOneHundred_WhenRulesGiveMorePoints()
    {
        var rules = new SocialScoreRules
        {
            ProviderStatusPoints = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                ["Widow"] = 60m,
            },
        };

        // 60 + 25 + 25 = 110, capped at 100
        var score = SocialScoreCalculator.Calculate("Widow", familySize: 10, childrenUnderSix: 4, rules);

        Assert.Equal(100m, score);
    }

    [Fact]
    public void ProviderStatus_IsNotCaseSensitive()
    {
        var score = SocialScoreCalculator.Calculate("widow", familySize: 2, childrenUnderSix: 0);

        Assert.Equal(50m, score);
    }

    [Fact]
    public void NegativeFamilySize_IsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => SocialScoreCalculator.Calculate("Widow", familySize: -1, childrenUnderSix: 0));
    }

    [Fact]
    public void NegativeChildrenCount_IsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => SocialScoreCalculator.Calculate("Widow", familySize: 2, childrenUnderSix: -1));
    }
}