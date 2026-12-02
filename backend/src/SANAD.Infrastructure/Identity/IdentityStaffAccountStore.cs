using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using SANAD.Application.Features.StaffAdministration;
using SANAD.Domain.Constants;

namespace SANAD.Infrastructure.Identity;

public sealed class IdentityStaffAccountStore(
    UserManager<ApplicationUser> users,
    RoleManager<IdentityRole> roles,
    ILogger<IdentityStaffAccountStore> logger) : IStaffAccountStore
{
    public async Task<IReadOnlyList<StaffAccountDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var candidates = new Dictionary<string, ApplicationUser>(StringComparer.Ordinal);

        foreach (var role in AppRoles.StaffAdministration)
        {
            foreach (var user in await users.GetUsersInRoleAsync(role))
            {
                candidates.TryAdd(user.Id, user);
            }
        }

        var accounts = new List<StaffAccountDto>();
        foreach (var user in candidates.Values)
        {
            var userRoles = await users.GetRolesAsync(user);
            if (userRoles.Count == 1 && AppRoles.StaffAdministration.Contains(userRoles[0], StringComparer.Ordinal))
            {
                accounts.Add(ToDto(user, userRoles[0]));
            }
        }

        return accounts
            .OrderBy(account => account.Email, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public async Task<StaffAdministrationResult<StaffAccountDto>> CreateAsync(
        CreateStaffAccountRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var email = request.Email.Trim();
        if (await users.FindByEmailAsync(email) is not null)
        {
            return StaffAdministrationResult<StaffAccountDto>.Conflict("An account with this email already exists.");
        }

        if (!AppRoles.StaffAdministration.Contains(request.Role, StringComparer.Ordinal) ||
            !await roles.RoleExistsAsync(request.Role))
        {
            return StaffAdministrationResult<StaffAccountDto>.Invalid("Invalid staff role.");
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = false,
            IsActive = true
        };
        var created = await users.CreateAsync(user, request.Password);
        if (!created.Succeeded)
        {
            LogIdentityFailure("Staff account creation failed.", created.Errors);
            return StaffAdministrationResult<StaffAccountDto>.Invalid(
                "The account could not be created. Check the email and password requirements.");
        }

        var assigned = await users.AddToRoleAsync(user, request.Role);
        if (!assigned.Succeeded)
        {
            LogIdentityFailure("Staff account role assignment failed.", assigned.Errors);
            var deleted = await users.DeleteAsync(user);
            if (!deleted.Succeeded)
            {
                LogIdentityFailure("Incomplete staff account cleanup failed.", deleted.Errors, critical: true);
                throw new InvalidOperationException("Incomplete staff account could not be removed.");
            }

            return StaffAdministrationResult<StaffAccountDto>.Invalid(
                "The staff account could not be assigned its role.");
        }

        return StaffAdministrationResult<StaffAccountDto>.Success(ToDto(user, request.Role));
    }

    public async Task<StaffAdministrationResult<StaffAccountDto>> ChangeRoleAsync(
        string userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await users.FindByIdAsync(userId);
        if (user is null)
        {
            return StaffAdministrationResult<StaffAccountDto>.NotFound("Staff account not found.");
        }

        var currentRoles = await users.GetRolesAsync(user);
        if (currentRoles.Count != 1 ||
            !AppRoles.StaffAdministration.Contains(currentRoles[0], StringComparer.Ordinal))
        {
            return StaffAdministrationResult<StaffAccountDto>.Conflict(
                "Only an existing staff account can have its staff role changed.");
        }

        if (!AppRoles.StaffAdministration.Contains(role, StringComparer.Ordinal) ||
            !await roles.RoleExistsAsync(role))
        {
            return StaffAdministrationResult<StaffAccountDto>.Invalid("Invalid staff role.");
        }

        if (string.Equals(currentRoles[0], role, StringComparison.Ordinal))
        {
            return StaffAdministrationResult<StaffAccountDto>.Success(ToDto(user, role));
        }

        var removed = await users.RemoveFromRoleAsync(user, currentRoles[0]);
        if (!removed.Succeeded)
        {
            LogIdentityFailure("Existing staff role removal failed.", removed.Errors);
            return StaffAdministrationResult<StaffAccountDto>.Conflict("The staff role could not be changed.");
        }

        var added = await users.AddToRoleAsync(user, role);
        if (!added.Succeeded)
        {
            LogIdentityFailure("New staff role assignment failed.", added.Errors);
            var restored = await users.AddToRoleAsync(user, currentRoles[0]);
            if (!restored.Succeeded)
            {
                LogIdentityFailure("Staff role rollback failed.", restored.Errors, critical: true);
                throw new InvalidOperationException("Staff role change could not be rolled back.");
            }

            return StaffAdministrationResult<StaffAccountDto>.Conflict("The staff role could not be changed.");
        }

        return StaffAdministrationResult<StaffAccountDto>.Success(ToDto(user, role));
    }

    public async Task<StaffAdministrationResult<StaffAccountDto>> SetActiveAsync(
        string userId,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await users.FindByIdAsync(userId);
        if (user is null)
        {
            return StaffAdministrationResult<StaffAccountDto>.NotFound("Staff account not found.");
        }

        var userRoles = await users.GetRolesAsync(user);
        if (userRoles.Count != 1 ||
            !AppRoles.StaffAdministration.Contains(userRoles[0], StringComparer.Ordinal))
        {
            return StaffAdministrationResult<StaffAccountDto>.Conflict(
                "Only an existing staff account can be activated or deactivated.");
        }

        if (user.IsActive == isActive)
        {
            return StaffAdministrationResult<StaffAccountDto>.Success(ToDto(user, userRoles[0]));
        }

        user.IsActive = isActive;
        var updated = await users.UpdateAsync(user);
        if (!updated.Succeeded)
        {
            LogIdentityFailure("Staff account activation state update failed.", updated.Errors);
            return StaffAdministrationResult<StaffAccountDto>.Conflict(
                "The staff account status could not be changed.");
        }

        return StaffAdministrationResult<StaffAccountDto>.Success(ToDto(user, userRoles[0]));
    }

    private static StaffAccountDto ToDto(ApplicationUser user, string role) =>
        new(user.Id, user.Email ?? string.Empty, role, user.IsActive);

    private void LogIdentityFailure(string message, IEnumerable<IdentityError> errors, bool critical = false)
    {
        var errorCodes = string.Join(", ", errors.Select(error => error.Code));
        if (critical)
        {
            logger.LogCritical("{Message} Identity error codes: {ErrorCodes}", message, errorCodes);
        }
        else
        {
            logger.LogError("{Message} Identity error codes: {ErrorCodes}", message, errorCodes);
        }
    }
}
