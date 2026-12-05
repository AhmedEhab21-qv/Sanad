using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using SANAD.Application.Features.Auth;
using SANAD.Domain.Constants;

namespace SANAD.API.Authorization;

public sealed class CompletedBeneficiaryOnboardingHandler(IIdentityService identityService)
    : AuthorizationHandler<CompletedBeneficiaryOnboardingRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CompletedBeneficiaryOnboardingRequirement requirement)
    {
        if (!context.User.IsInRole(AppRoles.Beneficiary))
        {
            context.Succeed(requirement);
            return;
        }

        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? context.User.FindFirstValue("sub");
        if (string.IsNullOrWhiteSpace(userId))
        {
            return;
        }

        var cancellationToken = (context.Resource as HttpContext)?.RequestAborted ?? CancellationToken.None;
        var account = await identityService.GetAccountAsync(userId, cancellationToken);
        if (account.Succeeded &&
            account.IsOnboardingComplete &&
            account.Roles.Contains(AppRoles.Beneficiary, StringComparer.Ordinal))
        {
            context.Succeed(requirement);
        }
    }
}
