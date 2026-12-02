namespace SANAD.Domain.Constants;

public static class HousingType
{
    public const string Owned = "Owned";
    public const string Rented = "Rented";
    public const string NoStableHousing = "NoStableHousing";

    public static readonly string[] All =
    [
        Owned,
        Rented,
        NoStableHousing
    ];
}
