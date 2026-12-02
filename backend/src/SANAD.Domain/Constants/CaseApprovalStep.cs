namespace SANAD.Domain.Constants;

/// <summary>
/// Approved case-approval steps. Case status remains one of the seven CASE.Status values;
/// this append-only approval record preserves each role's decision.
/// </summary>
public static class CaseApprovalStep
{
    public const string FieldAssessment = "FieldAssessment";
    public const string DocumentVerification = "DocumentVerification";
    public const string Eligibility = "Eligibility";

    public static readonly string[] All =
    [
        FieldAssessment,
        DocumentVerification,
        Eligibility
    ];

    public static bool IsFinal(string step) =>
        string.Equals(step, Eligibility, StringComparison.Ordinal);
}
