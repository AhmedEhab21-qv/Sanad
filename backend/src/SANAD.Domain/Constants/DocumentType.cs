namespace SANAD.Domain.Constants;

/// <summary>
/// The approved DOCUMENT.Type values from the ERD. Do not add values without approval.
/// </summary>
public static class DocumentType
{
    public const string Id = "ID";
    public const string BirthCert = "BirthCert";
    public const string Income = "Income";
    public const string Medical = "Medical";
    public const string Housing = "Housing";

    public static readonly string[] All =
    [
        Id,
        BirthCert,
        Income,
        Medical,
        Housing
    ];
}