namespace SANAD.Domain.Constants;

/// <summary>
/// The approved SPECIFICNEED.Status values from the ERD.
/// Only Open to Funded is automatic for now; Purchased and Closed have no transitions yet.
/// </summary>
public static class NeedStatus
{
    public const string Open = "Open";
    public const string Funded = "Funded";
    public const string Purchased = "Purchased";
    public const string Closed = "Closed";

    public static readonly string[] All =
    [
        Open,
        Funded,
        Purchased,
        Closed
    ];
}