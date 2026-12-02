using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SANAD.Application.Features.ScoringRules;
using SANAD.Domain.Constants;

namespace SANAD.IntegrationTests;

public sealed class ScoringRuleSetsEndpointTests(SanadWebApplicationFactory factory)
    : IntegrationTestBase(factory)
{
    private const string Url = "/api/scoring/rule-sets";

    private static object ValidBody(decimal financial = 0.35m, decimal social = 0.25m) => new
    {
        weightFinancial = financial,
        weightSocial = social,
        weightHealth = 0.25m,
        weightEducation = 0.15m,
        povertyThreshold = 2000m,
        waitLambda = 0.30m,
        waitMaxDays = 60,
        pointTablesJson = "{}"
    };

    private static HttpRequestMessage PostWithToken(string url, string token, object body)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(body)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }

    private async Task<string> SuperAdminTokenAsync()
    {
        var (email, password) = await CreateUserAsync(AppRoles.SuperAdmin);
        return await LoginAsync(email, password);
    }

    [Fact]
    public async Task Create_AsSuperAdmin_ReturnsCreatedAndActiveRuleSet()
    {
        var token = await SuperAdminTokenAsync();

        var response = await Client.SendAsync(PostWithToken(Url, token, ValidBody()));
        var body = await ReadApiAsync<ScoringRuleSetDto>(response);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.True(body.Succeeded);
        Assert.NotNull(body.Data);
        Assert.True(body.Data.IsActive);
        Assert.True(body.Data.Version >= 1);

        var activeResponse = await Client.SendAsync(GetWithToken($"{Url}/active", token));
        var active = await ReadApiAsync<ScoringRuleSetDto>(activeResponse);

        Assert.Equal(HttpStatusCode.OK, activeResponse.StatusCode);
        Assert.NotNull(active.Data);
        Assert.Equal(body.Data.Id, active.Data.Id);
    }

    [Fact]
    public async Task Create_WithWeightsNotSummingToOne_ReturnsBadRequest()
    {
        var token = await SuperAdminTokenAsync();

        var response = await Client.SendAsync(PostWithToken(Url, token, ValidBody(financial: 0.30m)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_AsManager_ReturnsForbidden()
    {
        var (email, password) = await CreateUserAsync(AppRoles.Manager);
        var token = await LoginAsync(email, password);

        var response = await Client.SendAsync(PostWithToken(Url, token, ValidBody()));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutToken_ReturnsUnauthorized()
    {
        var response = await Client.PostAsJsonAsync(Url, ValidBody());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task List_AsSuperAdmin_ShowsOnlyOneActiveRuleSetAfterTwoSaves()
    {
        var token = await SuperAdminTokenAsync();
        await Client.SendAsync(PostWithToken(Url, token, ValidBody()));
        await Client.SendAsync(PostWithToken(Url, token, ValidBody(financial: 0.40m, social: 0.20m)));

        var response = await Client.SendAsync(GetWithToken(Url, token));
        var body = await ReadApiAsync<List<ScoringRuleSetDto>>(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(body.Data);
        Assert.True(body.Data.Count >= 2);
        Assert.Single(body.Data, ruleSet => ruleSet.IsActive);
        Assert.Equal(body.Data.Max(ruleSet => ruleSet.Version), body.Data[0].Version);
    }

    [Fact]
    public async Task List_AsFieldOfficer_ReturnsForbidden()
    {
        var (email, password) = await CreateUserAsync(AppRoles.FieldOfficer);
        var token = await LoginAsync(email, password);

        var response = await Client.SendAsync(GetWithToken(Url, token));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}