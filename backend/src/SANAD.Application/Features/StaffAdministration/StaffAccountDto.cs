namespace SANAD.Application.Features.StaffAdministration;

public sealed record StaffAccountDto(string Id, string Email, string Role, bool IsActive);
