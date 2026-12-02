using SANAD.Application.Features.ScoringRules;
using SANAD.UnitTests.Fakes;

namespace SANAD.UnitTests.Features.ScoringRules;

public class ScoringRuleSetServiceTests
{
    private const string Actor = "user-1";

    private readonly FakeScoringRuleSetRepository _repository = new();
    private readonly ScoringRuleSetService _service;

    public ScoringRuleSetServiceTests()
    {
        _service = new ScoringRuleSetService(_repository);
    }

    private static CreateScoringRuleSetRequest Request(
        decimal financial = 0.35m,
        decimal social = 0.25m,
        decimal health = 0.25m,
        decimal education = 0.15m,
        decimal threshold = 2000m,
        string pointTables = "{}") =>
        new()
        {
            WeightFinancial = financial,
            WeightSocial = social,
            WeightHealth = health,
            WeightEducation = education,
            PovertyThreshold = threshold,
            WaitLambda = 0.30m,
            WaitMaxDays = 60,
            PointTablesJson = pointTables
        };

    [Fact]
    public async Task Create_FirstRuleSet_IsVersionOneAndActive()
    {
        var dto = await _service.CreateAsync(Request(), Actor);

        Assert.Equal(1, dto.Version);
        Assert.True(dto.IsActive);
        Assert.Equal(Actor, dto.CreatedById);
        Assert.Equal(0.35m, dto.WeightFinancial);
        Assert.Equal(2000m, dto.PovertyThreshold);
    }

    [Fact]
    public async Task Create_SecondRuleSet_GetsNextVersionAndBecomesTheOnlyActiveOne()
    {
        await _service.CreateAsync(Request(), Actor);
        var second = await _service.CreateAsync(Request(financial: 0.40m, social: 0.20m), Actor);

        var active = await _service.GetActiveAsync();

        Assert.Equal(2, second.Version);
        Assert.Equal(2, _repository.Items.Count);
        Assert.Single(_repository.Items, item => item.IsActive);
        Assert.NotNull(active);
        Assert.Equal(2, active.Version);
    }

    [Fact]
    public async Task Create_RejectsWeightsThatDoNotSumToOne()
    {
        await Assert.ThrowsAnyAsync<ArgumentException>(
            () => _service.CreateAsync(Request(financial: 0.30m), Actor));

        Assert.Empty(_repository.Items);
    }

    [Fact]
    public async Task Create_RejectsWeightOutsideZeroToOneEvenWhenTheSumIsOne()
    {
        await Assert.ThrowsAnyAsync<ArgumentException>(
            () => _service.CreateAsync(Request(financial: 1.2m, social: -0.2m, health: 0m, education: 0m), Actor));

        Assert.Empty(_repository.Items);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("[]")]
    public async Task Create_RejectsPointTablesThatAreNotAJsonObject(string pointTables)
    {
        await Assert.ThrowsAnyAsync<ArgumentException>(
            () => _service.CreateAsync(Request(pointTables: pointTables), Actor));
    }

    [Fact]
    public async Task Create_RejectsMissingActor()
    {
        await Assert.ThrowsAnyAsync<ArgumentException>(() => _service.CreateAsync(Request(), " "));
    }

    [Fact]
    public async Task Create_RejectsNonPositivePovertyThreshold()
    {
        await Assert.ThrowsAnyAsync<ArgumentException>(
            () => _service.CreateAsync(Request(threshold: 0m), Actor));
    }

    [Fact]
    public async Task GetActive_ReturnsNullWhenNoRuleSetExists()
    {
        var active = await _service.GetActiveAsync();

        Assert.Null(active);
    }
}