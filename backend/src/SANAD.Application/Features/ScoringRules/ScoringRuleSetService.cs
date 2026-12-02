using System.Text.Json;
using SANAD.Domain.Entities;

namespace SANAD.Application.Features.ScoringRules;

/// <summary>
/// Saves scoring rule sets as new versions (requirements FR-SC-7 and FR-SC-8).
/// Invalid input throws ArgumentException, which the API maps to HTTP 400.
/// </summary>
public sealed class ScoringRuleSetService(IScoringRuleSetRepository repository) : IScoringRuleSetService
{
    public async Task<ScoringRuleSetDto> CreateAsync(
        CreateScoringRuleSetRequest request,
        string actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

        var ruleSet = new ScoringRuleSet
        {
            Id = Guid.NewGuid(),
            WeightFinancial = request.WeightFinancial,
            WeightSocial = request.WeightSocial,
            WeightHealth = request.WeightHealth,
            WeightEducation = request.WeightEducation,
            PovertyThreshold = request.PovertyThreshold,
            WaitLambda = request.WaitLambda,
            WaitMaxDays = request.WaitMaxDays,
            PointTablesJson = request.PointTablesJson,
            IsActive = true,
            CreatedById = actorUserId,
            CreatedAt = DateTime.UtcNow
        };

        Validate(ruleSet);

        var latestVersion = await repository.GetLatestVersionAsync(cancellationToken);
        ruleSet.Version = latestVersion + 1;

        await repository.AddAndActivateAsync(ruleSet, cancellationToken);

        return ToDto(ruleSet);
    }

    public async Task<ScoringRuleSetDto?> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        var active = await repository.GetActiveAsync(cancellationToken);
        return active is null ? null : ToDto(active);
    }

    public async Task<IReadOnlyList<ScoringRuleSetDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var all = await repository.ListAsync(cancellationToken);
        return all.Select(ToDto).ToList();
    }

    private static void Validate(ScoringRuleSet ruleSet)
    {
        if (!ruleSet.HasValidWeights())
        {
            throw new ArgumentException("Each weight must be between 0 and 1, and the four weights must sum to 1.00.");
        }

        if (ruleSet.PovertyThreshold <= 0m)
        {
            throw new ArgumentException("The poverty threshold must be greater than zero.");
        }

        if (ruleSet.WaitLambda < 0m)
        {
            throw new ArgumentException("The waiting boost (lambda) cannot be negative.");
        }

        if (ruleSet.WaitMaxDays < 1)
        {
            throw new ArgumentException("The maximum waiting days must be at least 1.");
        }

        EnsureJsonObject(ruleSet.PointTablesJson);
    }

    private static void EnsureJsonObject(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                throw new ArgumentException("The point tables must be a JSON object.");
            }
        }
        catch (JsonException)
        {
            throw new ArgumentException("The point tables must be valid JSON.");
        }
    }

    private static ScoringRuleSetDto ToDto(ScoringRuleSet ruleSet) =>
        new(
            ruleSet.Id,
            ruleSet.Version,
            ruleSet.WeightFinancial,
            ruleSet.WeightSocial,
            ruleSet.WeightHealth,
            ruleSet.WeightEducation,
            ruleSet.PovertyThreshold,
            ruleSet.WaitLambda,
            ruleSet.WaitMaxDays,
            ruleSet.PointTablesJson,
            ruleSet.IsActive,
            ruleSet.CreatedById,
            ruleSet.CreatedAt);
}