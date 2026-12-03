using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SANAD.Application.Features.Donations;
using SANAD.Infrastructure.Configuration;
using SANAD.Infrastructure.Payments;
using SANAD.Infrastructure.Persistence.Repositories;

namespace SANAD.Infrastructure.DependencyInjection;

public static class DonationsServiceCollectionExtensions
{
    public static IServiceCollection AddDonationsModule(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var settings = configuration.GetSection(DonationSettings.SectionName).Get<DonationSettings>() ?? new DonationSettings();
        ValidateSettings(settings);

        var gateway = configuration["Payments:Gateway"] ?? "Fake";
        if (!string.Equals(gateway, "Fake", StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException($"Payment gateway '{gateway}' is not implemented yet.");
        }

        var fakeOptions = configuration.GetSection(FakeGatewayOptions.SectionName).Get<FakeGatewayOptions>()
                          ?? new FakeGatewayOptions();
        var fakeDisabled = environment.IsProduction();

        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton(settings);
        services.AddSingleton<IPaymentGateway>(provider => new FakePaymentGateway(
            fakeOptions,
            fakeDisabled,
            provider.GetRequiredService<ILogger<FakePaymentGateway>>()));

        services.AddScoped<IDonationStore, DonationStore>();
        services.AddScoped<IDonationService, DonationService>();
        services.AddScoped<IPaymentWebhookService, PaymentWebhookService>();
        services.AddScoped<IPaymentSimulationService, PaymentSimulationService>();
        services.AddScoped<IDonationExpiryService, DonationExpiryService>();
        services.AddHostedService<DonationExpiryBackgroundService>();

        return services;
    }

    private static void ValidateSettings(DonationSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.Currency))
        {
            throw new InvalidOperationException("Donations:Currency is required.");
        }

        if (settings.MinAmount <= 0 || settings.MaxAmount < settings.MinAmount)
        {
            throw new InvalidOperationException("Donations amount limits are invalid.");
        }

        if (settings.FeePercentage < 0 || settings.FeePercentage > 100)
        {
            throw new InvalidOperationException("Donations:FeePercentage must be between 0 and 100.");
        }

        if (settings.ExpiryMinutes <= 0)
        {
            throw new InvalidOperationException("Donations:ExpiryMinutes must be greater than zero.");
        }
    }
}
