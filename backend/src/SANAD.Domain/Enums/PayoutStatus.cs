namespace SANAD.Domain.Enums;

/// <summary>
/// Approved ERD values for PAYOUT.Status. Allowed transitions for Returned, Failed,
/// retry and cancel are UNRESOLVED and intentionally not modelled here.
/// </summary>
public enum PayoutStatus
{
    Requested,
    Authorized,
    AuditApproved,
    Returned,
    Executed,
    Failed
}
