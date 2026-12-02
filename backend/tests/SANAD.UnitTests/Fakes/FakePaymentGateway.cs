using SANAD.Application.Features.Donations;

namespace SANAD.UnitTests.Fakes;

public sealed class FakePaymentGateway : IPaymentGateway
{
    public string Name => "Fake";

    public bool FailCreate { get; set; }

    public bool FailRefund { get; set; }

    public GatewayWebhookEvent? NextWebhookEvent { get; set; }

    public List<string> Refunded { get; } = [];

    public Task<GatewayPaymentSession> CreatePaymentAsync(GatewayPaymentRequest request, CancellationToken cancellationToken = default)
    {
        if (FailCreate)
        {
            throw new PaymentGatewayException("Gateway unavailable.");
        }

        return Task.FromResult(new GatewayPaymentSession($"ref-{Guid.NewGuid():N}", "https://pay.test/session"));
    }

    public GatewayWebhookEvent? VerifyAndParseWebhook(string payload, IReadOnlyDictionary<string, string> parameters) => NextWebhookEvent;

    public Task RefundAsync(string gatewayRef, decimal amount, string currency, CancellationToken cancellationToken = default)
    {
        if (FailRefund)
        {
            throw new PaymentGatewayException("Refund failed.");
        }

        Refunded.Add(gatewayRef);
        return Task.CompletedTask;
    }
}
