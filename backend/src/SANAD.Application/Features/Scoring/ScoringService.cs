using System.Text.Json;
using SANAD.Application.Features.Cases;
using SANAD.Application.Features.ScoringRules;
using SANAD.Domain.Constants;
using SANAD.Domain.Entities;
using SANAD.Domain.Scoring;

namespace SANAD.Application.Features.Scoring;

/// <summary>
/// Scores a Verified case (requirements section 5.4 and the approved scoring decisions).
/// Full precision during the calculation, rounding once at the end (decision 2).
/// </summary>
public sealed class ScoringService(
    ICaseRepository cases,
    IScoringRuleSetRepository ruleSets,
    IScoreResultRepository results,
    TimeProvider timeProvider) : IScoringService
{
    public async Task<ScoreResultDto?> CalculateAsync(Guid caseId, CancellationToken cancellationToken = default)
    {
        var caseEntity = await cases.GetByIdAsync(caseId, includeDetails: true, cancellationToken);
        if (caseEntity is null)
        {
            return null;
        }

        if (caseEntity.Status != CaseStatus.Verified)
        {
            throw new ArgumentException("Only a Verified case can be scored.");
        }

        var survey = caseEntity.Survey
            ?? throw new ArgumentException("The case has no survey, so it cannot be scored.");

        if (caseEntity.SubmittedAt is null)
        {
            throw new ArgumentException("The case has no submission date, so it cannot be scored.");
        }

        var ruleSet = await ruleSets.GetActiveAsync(cancellationToken)
            ?? throw new ArgumentException("There is no active scoring rule set.");

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var waitDays = Math.Max(0, (now.Date - caseEntity.SubmittedAt.Value.Date).Days - caseEntity.PausedDays);

        // The calculators throw ArgumentException for invalid survey data (approved decisions 1, 4 and 5).
        var financial = FinancialScoreCalculator.Calculate(
            survey.MonthlyIncome,
            survey.MonthlyRent,
            survey.FamilySize,
            survey.HousingType,
            ruleSet.PovertyThreshold);

        var social = SocialScoreCalculator.Calculate(
            survey.ProviderStatus,
            survey.FamilySize,
            survey.ChildrenUnder6);

        var health = HealthScoreCalculator.Calculate(
            survey.ChronicIllnessCount,
            survey.DisabilitySeverity,
            survey.MonthlyMedicalSpend,
            survey.MonthlyIncome);

        var education = EducationScoreCalculator.Calculate(
            survey.SchoolAgeChildren,
            survey.ChildrenInSchool,
            survey.HomeCondition);

        var baseScore = BaseScoreCalculator.Calculate(financial, social, health, education, ruleSet);
        var waitFactor = PriorityCalculator.CalculateWaitFactor(waitDays, ruleSet.WaitLambda, ruleSet.WaitMaxDays);
        var priority = PriorityCalculator.CalculatePriorityScore(baseScore, waitFactor);

        var result = new ScoreResult
        {
            Id = Guid.NewGuid(),
            CaseId = caseId,
            RuleSetId = ruleSet.Id,
            FinancialScore = ScoreRounding.RoundScore(financial),
            SocialScore = ScoreRounding.RoundScore(social),
            HealthScore = ScoreRounding.RoundScore(health),
            EducationScore = ScoreRounding.RoundScore(education),
            BaseScore = ScoreRounding.RoundScore(baseScore),
            WaitDays = waitDays,
            WaitFactor = ScoreRounding.RoundWaitFactor(waitFactor),
            PriorityScore = ScoreRounding.RoundScore(priority),
            PriorityBand = PriorityBandCalculator.FromScore(priority),
            InputsJson = BuildInputsJson(caseEntity, survey, waitDays),
            CalculatedAt = now
        };

        // A new row is written only when the outcome changed (approved scoring decision 9).
        var latest = await results.GetLatestByCaseAsync(caseId, cancellationToken);
        if (latest is not null && IsSameOutcome(latest, result))
        {
            return ToDto(latest);
        }

        await results.AddAsync(result, cancellationToken);
        return ToDto(result);
    }

    public async Task<ScoreResultDto?> GetLatestAsync(Guid caseId, CancellationToken cancellationToken = default)
    {
        var latest = await results.GetLatestByCaseAsync(caseId, cancellationToken);
        return latest is null ? null : ToDto(latest);
    }

    private static bool IsSameOutcome(ScoreResult left, ScoreResult right) =>
        left.RuleSetId == right.RuleSetId
        && left.FinancialScore == right.FinancialScore
        && left.SocialScore == right.SocialScore
        && left.HealthScore == right.HealthScore
        && left.EducationScore == right.EducationScore
        && left.BaseScore == right.BaseScore
        && left.WaitFactor == right.WaitFactor
        && left.PriorityScore == right.PriorityScore
        && left.PriorityBand == right.PriorityBand;

    private static string BuildInputsJson(Case caseEntity, CaseSurvey survey, int waitDays) =>
        JsonSerializer.Serialize(new
        {
            survey.MonthlyIncome,
            survey.MonthlyRent,
            survey.FamilySize,
            survey.HousingType,
            survey.ProviderStatus,
            survey.ChildrenUnder6,
            survey.ChronicIllnessCount,
            survey.DisabilitySeverity,
            survey.MonthlyMedicalSpend,
            survey.SchoolAgeChildren,
            survey.ChildrenInSchool,
            survey.HomeCondition,
            caseEntity.SubmittedAt,
            caseEntity.PausedDays,
            WaitDays = waitDays
        });

    private static ScoreResultDto ToDto(ScoreResult result) =>
        new(
            result.Id,
            result.CaseId,
            result.RuleSetId,
            result.FinancialScore,
            result.SocialScore,
            result.HealthScore,
            result.EducationScore,
            result.BaseScore,
            result.WaitDays,
            result.WaitFactor,
            result.PriorityScore,
            result.PriorityBand,
            result.CalculatedAt);
}