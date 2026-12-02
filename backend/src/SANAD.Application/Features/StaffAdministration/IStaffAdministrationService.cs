namespace SANAD.Application.Features.StaffAdministration;

public interface IStaffAdministrationService
{
    Task<IReadOnlyList<StaffAccountDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<StaffAdministrationResult<StaffAccountDto>> CreateAsync(
        CreateStaffAccountRequest request,
        CancellationToken cancellationToken = default);

    Task<StaffAdministrationResult<StaffAccountDto>> ChangeRoleAsync(
        string userId,
        ChangeStaffRoleRequest request,
        CancellationToken cancellationToken = default);

    Task<StaffAdministrationResult<StaffAccountDto>> SetActiveAsync(
        string userId,
        bool? isActive,
        CancellationToken cancellationToken = default);
}
