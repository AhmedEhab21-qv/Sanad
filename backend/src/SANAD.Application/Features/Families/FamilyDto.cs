namespace SANAD.Application.Features.Families;

public sealed record FamilyDto(
    Guid Id,
    string HeadFullName,
    string Address,
    string Phone,
    string Governorate,
    DateTime CreatedAt,
    IReadOnlyList<FamilyMemberDto> Members);
