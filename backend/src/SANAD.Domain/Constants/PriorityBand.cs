namespace SANAD.Domain.Constants;

/// <summary>
/// Priority bands for SCORERESULT.PriorityBand (requirements section 5.4).
/// </summary>
public static class PriorityBand
{
    public const string Critical = "Critical";
    public const string High = "High";
    public const string Medium = "Medium";
    public const string Low = "Low";

    public static readonly string[] All =
    [
        Critical,
        High,
        Medium,
        Low
    ];
}