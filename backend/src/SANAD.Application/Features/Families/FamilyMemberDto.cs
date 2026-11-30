namespace SANAD.Application.Features.Families;

public sealed record FamilyMemberDto(
    Guid Id,
    Guid FamilyId,
    string FullName,
    string NationalId,
    string NationalIdHash,
    DateOnly BirthDate,
    string Gender,
    string Relation,
    bool IsProvider);
