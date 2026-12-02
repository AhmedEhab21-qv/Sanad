namespace SANAD.Domain.Constants;

public static class CaseApprovalDecision
{
    public const string Approved = "Approved";
    public const string Rejected = "Rejected";

    public static readonly string[] All =
    [
        Approved,
        Rejected
    ];
}
