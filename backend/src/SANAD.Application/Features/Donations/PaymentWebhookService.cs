using System.Security.Cryptography;
using System.Text;
using SANAD.Domain.Enums;

namespace SANAD.Application.Features.Donations;

public sealed class PaymentWebhookService(IDonationStore store, IPaymentGateway gateway, TimeProvider time) : IPaymentWebhookService
{
    public async Task<WebhookOutcome> HandleAsync(
        string payload,
        IReadOnlyDictionary<string, string> parameters,
        CancellationToken cancellationToken = default)
    {
        var webhookEvent = gateway.VerifyAndParseWebhook(payload, parameters);
        if (webhookEvent is null)
        {
            return WebhookOutcome.InvalidSignature;
        }

        return await HandleVerifiedAsync(webhookEvent, payload, cancellationToken);
    }

    public async Task<WebhookOutcome> HandleVerifiedAsync(
        GatewayWebhookEvent webhookEvent,
        string payload,
        CancellationToken cancellationToken = default)
    {
        if (webhookEvent.Ignore)
        {
            return WebhookOutcome.Ignored;
        }

        var transaction = await store.GetTransactionByGatewayRefAsync(webhookEvent.GatewayRef, cancellationToken);
        if (transaction is null)
        {
            return WebhookOutcome.UnknownReference;
        }

        var donation = await store.GetDonationAsync(transaction.DonationId, cancellationToken);
        if (donation is null)
        {
            return WebhookOutcome.UnknownReference;
        }

        var canApply = donation.Status == DonationStatus.Pending
                       || (donation.Status == DonationStatus.Failed && webhookEvent.Succeeded);
        if (!canApply)
        {
            return WebhookOutcome.Duplicate;
        }

        var now = time.GetUtcNow().UtcDateTime;
        var payloadHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload)));

        if (webhookEvent.Succeeded)
        {
            transaction.RecordWebhook("Succeeded", payloadHash, now, webhookEvent.GatewayTransactionId);
            donation.MarkSucceeded(now);
        }
        else
        {
            transaction.RecordWebhook("Failed", payloadHash, now, webhookEvent.GatewayTransactionId);
            donation.MarkFailed();
        }

        await store.SaveChangesAsync(cancellationToken);
        return WebhookOutcome.Processed;
    }
}
