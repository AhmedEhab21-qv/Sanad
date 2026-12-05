using System.Reflection;
using SANAD.Application.Common;
using SANAD.Application.Features.Cases;

namespace SANAD.UnitTests.Fakes;

/// <summary>
/// Runtime stand-in for ICaseService. Only the payout hook is supported, so changes to the rest
/// of Module 1's interface never break these tests.
/// </summary>
public class FakeCaseService : DispatchProxy
{
    public List<(Guid CaseId, string ActorId)> Closed { get; } = [];

    public bool CloseSucceeds { get; set; } = true;

    public static (ICaseService Service, FakeCaseService Control) Create()
    {
        var service = Create<ICaseService, FakeCaseService>();
        return (service, (FakeCaseService)(object)service);
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod?.Name != nameof(ICaseService.CloseAfterFinalPayoutAsync))
        {
            throw new NotSupportedException($"{targetMethod?.Name} is not used by payout tests.");
        }

        Closed.Add(((Guid)args![0]!, (string)args[1]!));
        var result = CloseSucceeds
            ? ApiResponse<CaseDto>.Ok(null!)
            : ApiResponse<CaseDto>.Fail("Only a Verified case can be closed after final payout.");
        return Task.FromResult(result);
    }
}
