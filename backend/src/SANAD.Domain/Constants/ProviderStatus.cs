namespace SANAD.Domain.Constants;

/// <summary>
/// Allowed CASESURVEY.ProviderStatus values for scoring (approved scoring decision 4).
/// Any other value is scored as Other.
/// </summary>
public static class ProviderStatus
{
    public const string Widow = "Widow";
    public const string OrphanHousehold = "OrphanHousehold";
    public const string DisabledProvider = "DisabledProvider";
    public const string Unemployed = "Unemployed";
    public const string DailyWorker = "DailyWorker";
    public const string Other = "Other";

    public static readonly string[] All =
    [
        Widow,
        OrphanHousehold,
        DisabledProvider,
        Unemployed,
        DailyWorker,
        Other
    ];
}