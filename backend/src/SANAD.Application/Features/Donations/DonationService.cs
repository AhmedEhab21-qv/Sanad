using SANAD.Domain.Enums;
using SANAD.Domain.Models;

namespace SANAD.Application.Features.Donations;

public sealed class DonationService(
    IDonationStore store,
    IPaymentGateway gateway,
    DonationSettings settings,
    TimeProvider time) : IDonationService
{
    private const int MaxPageSize = 100;

    public async Task<IReadOnlyList<DonationCategoryDto>> ListCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var categories = await store.ListCategoriesAsync(cancellationToken);
        return categories
            .Where(category => category.IsActive)
            .Select(category => new DonationCategoryDto(category.Id, category.Name))
            .ToList();
    }

    public async Task<ServiceResult<CreateDonationResponse>> CreateAsync(
        string userId,
        CreateDonationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Fail<CreateDonationResponse>(ServiceStatus.Forbidden, "A user is required to donate.");
        }

        if (request.CategoryId is null || request.CategoryId == Guid.Empty)
        {
            return Fail<CreateDonationResponse>(ServiceStatus.Invalid, "A donation category is required.");
        }

        if (request.Amount is null)
        {
            return Fail<CreateDonationResponse>(ServiceStatus.Invalid, "An amount is required.");
        }

        var amount = request.Amount.Value;
        if (decimal.Round(amount, 2) != amount)
        {
            return Fail<CreateDonationResponse>(ServiceStatus.Invalid, "Amount cannot have more than two decimal places.");
        }

        if (amount < settings.MinAmount || amount > settings.MaxAmount)
        {
            return Fail<CreateDonationResponse>(
                ServiceStatus.Invalid,
                $"Amount must be between {settings.MinAmount:0.##} and {settings.MaxAmount:0.##}.");
        }

        var category = await store.GetCategoryAsync(request.CategoryId.Value, cancellationToken);
        if (category is null || !category.IsActive)
        {
            return Fail<CreateDonationResponse>(ServiceStatus.Invalid, "The donation category is unknown or inactive.");
        }

        var donor = await store.GetDonorByUserIdAsync(userId, cancellationToken);
        if (donor is null)
        {
            donor = Donor.Create(userId, PreferredChannel.Email);
            store.AddDonor(donor);
        }
        else if (donor.IsDeleted)
        {
            return Fail<CreateDonationResponse>(ServiceStatus.Forbidden, "The donor account is disabled.");
        }

        var now = time.GetUtcNow().UtcDateTime;
        var fee = DonationFeeCalculator.Calculate(amount, settings.FeePercentage);
        var donation = Donation.Create(donor.Id, category.Id, amount, fee, settings.Currency, now);
        store.AddDonation(donation);
        await store.SaveChangesAsync(cancellationToken);

        GatewayPaymentSession session;
        try
        {
            session = await gateway.CreatePaymentAsync(
                new GatewayPaymentRequest(donation.Id, donation.Amount, donation.Currency, settings.ExpiryMinutes * 60),
                cancellationToken);
        }
        catch (PaymentGatewayException)
        {
            donation.MarkFailed();
            await store.SaveChangesAsync(cancellationToken);
            return Fail<CreateDonationResponse>(ServiceStatus.Unavailable, "The payment gateway is unavailable. Try again later.");
        }

        store.AddTransaction(PaymentTransaction.Create(donation.Id, gateway.Name, session.GatewayRef, "Initiated"));
        await store.SaveChangesAsync(cancellationToken);

        return ServiceResult<CreateDonationResponse>.Ok(new CreateDonationResponse(
            donation.Id,
            session.PaymentUrl,
            donation.Amount,
            donation.FeeAmount,
            donation.Currency,
            donation.CreatedAt.AddMinutes(settings.ExpiryMinutes)));
    }

    public async Task<IReadOnlyList<DonationDto>> ListMineAsync(string userId, CancellationToken cancellationToken = default)
    {
        var donor = await store.GetDonorByUserIdAsync(userId, cancellationToken);
        if (donor is null)
        {
            return [];
        }

        var donations = await store.ListDonationsByDonorAsync(donor.Id, cancellationToken);
        return await MapAsync(donations, cancellationToken);
    }

    public async Task<IReadOnlyList<DonationDto>> ListAllAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var safePage = Math.Max(page, 1);
        var safeSize = Math.Clamp(pageSize, 1, MaxPageSize);
        var donations = await store.ListDonationsAsync((safePage - 1) * safeSize, safeSize, cancellationToken);
        return await MapAsync(donations, cancellationToken);
    }

    public async Task<ServiceResult<DonationDto>> RefundAsync(Guid donationId, CancellationToken cancellationToken = default)
    {
        var donation = await store.GetDonationAsync(donationId, cancellationToken);
        if (donation is null)
        {
            return Fail<DonationDto>(ServiceStatus.NotFound, "Donation not found.");
        }

        if (donation.Status != DonationStatus.Succeeded)
        {
            return Fail<DonationDto>(ServiceStatus.Conflict, "Only a succeeded donation can be refunded.");
        }

        var transaction = await store.GetTransactionByDonationIdAsync(donation.Id, cancellationToken);
        if (transaction is null)
        {
            return Fail<DonationDto>(ServiceStatus.Conflict, "The donation has no payment transaction to refund.");
        }

        try
        {
            await gateway.RefundAsync(
                transaction.GatewayRef,
                transaction.GatewayTransactionId,
                donation.Amount,
                donation.Currency,
                cancellationToken);
        }
        catch (PaymentGatewayException)
        {
            return Fail<DonationDto>(ServiceStatus.Unavailable, "The payment gateway could not process the refund.");
        }

        donation.MarkRefunded();
        await store.SaveChangesAsync(cancellationToken);

        var category = await store.GetCategoryAsync(donation.CategoryId, cancellationToken);
        return ServiceResult<DonationDto>.Ok(ToDto(donation, category?.Name ?? string.Empty));
    }

    private async Task<IReadOnlyList<DonationDto>> MapAsync(IReadOnlyList<Donation> donations, CancellationToken cancellationToken)
    {
        var categories = await store.ListCategoriesAsync(cancellationToken);
        var names = categories.ToDictionary(category => category.Id, category => category.Name);
        return donations
            .Select(donation => ToDto(donation, names.GetValueOrDefault(donation.CategoryId, string.Empty)))
            .ToList();
    }

    private static DonationDto ToDto(Donation donation, string categoryName) => new(
        donation.Id,
        donation.DonorId,
        donation.CategoryId,
        categoryName,
        donation.Amount,
        donation.FeeAmount,
        donation.Currency,
        donation.Status.ToString(),
        donation.CreatedAt,
        donation.ConfirmedAt);

    private static ServiceResult<T> Fail<T>(ServiceStatus status, string error) => ServiceResult<T>.Failure(status, error);
}
