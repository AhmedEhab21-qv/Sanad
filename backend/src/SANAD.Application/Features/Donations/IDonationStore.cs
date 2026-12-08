using SANAD.Domain.Models;

namespace SANAD.Application.Features.Donations;

public interface IDonationStore
{
    Task<IReadOnlyList<DonationCategory>> ListCategoriesAsync(CancellationToken cancellationToken = default);

    Task<DonationCategory?> GetCategoryAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Donor?> GetDonorByUserIdAsync(string userId, CancellationToken cancellationToken = default);

    Task<Donation?> GetDonationAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PaymentTransaction?> GetTransactionByGatewayRefAsync(string gatewayRef, CancellationToken cancellationToken = default);

    Task<PaymentTransaction?> GetTransactionByDonationIdAsync(Guid donationId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Donation>> ListDonationsByDonorAsync(Guid donorId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Donation>> ListDonationsAsync(int skip, int take, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Donation>> ListPendingCreatedBeforeAsync(DateTime cutoff, CancellationToken cancellationToken = default);

    void AddDonor(Donor donor);

    void AddDonation(Donation donation);

    void AddTransaction(PaymentTransaction transaction);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
