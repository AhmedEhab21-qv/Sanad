namespace SANAD.Application.Features.Families;

/// <summary>
/// Non-identifying summary of a family profile used in the paginated list endpoint.
/// PII fields (HeadFullName, Address, Phone, National IDs) and internal identifiers
/// (PrimaryBeneficiaryUserId) are intentionally excluded; staff must call
/// GET /api/families/{id} to retrieve the approved full profile.
/// </summary>
public sealed record FamilySummaryDto(
    Guid Id,
    string Governorate,
    DateTime CreatedAt,
    int MemberCount,
    bool IsActive);
