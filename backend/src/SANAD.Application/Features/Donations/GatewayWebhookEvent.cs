namespace SANAD.Application.Features.Donations;

public sealed record GatewayWebhookEvent(string GatewayRef, bool Succeeded);
