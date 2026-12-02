namespace SANAD.Domain.Constants;

/// <summary>
/// Allowed CASESURVEY.DisabilitySeverity values for scoring (approved scoring decision 4).
/// Module 1 stores this field as a free string; scoring reads it case-insensitively.
/// </summary>
public static class DisabilitySeverity
{
    public const string None = "None";
    public const string Mild = "Mild";
    public const string Moderate = "Moderate";
    public const string Severe = "Severe";

    public static readonly string[] All =
    [
        None,
        Mild,
        Moderate,
        Severe
    ];
}