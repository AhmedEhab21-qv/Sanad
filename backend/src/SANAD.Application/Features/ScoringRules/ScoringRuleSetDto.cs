namespace SANAD.Application.Features.ScoringRules;

public sealed record ScoringRuleSetDto(
    Guid Id,
    int Version,
    decimal WeightFinancial,
    decimal WeightSocial,
    decimal WeightHealth,
    decimal WeightEducation,
    decimal PovertyThreshold,
    decimal WaitLambda,
    int WaitMaxDays,
    string PointTablesJson,
    bool IsActive,
    string CreatedById,
    DateTime CreatedAt);