namespace SANAD.Domain.Constants;

/// <summary>
/// Allowed CASESURVEY.HomeCondition values for scoring (approved scoring decision 4).
/// Module 1 stores this field as a free string; scoring reads it case-insensitively.
/// </summary>
public static class HomeCondition
{
    public const string Poor = "Poor";
    public const string Fair = "Fair";
    public const string Good = "Good";

    public static readonly string[] All =
    [
        Poor,
        Fair,
        Good
    ];
}