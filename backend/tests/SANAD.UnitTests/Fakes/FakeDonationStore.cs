using SANAD.Application.Features.Donations;
using SANAD.Domain.Enums;
using SANAD.Domain.Models;

namespace SANAD.UnitTests.Fakes;

public sealed class FakeDonationStore : IDonationStore
{
    public List<DonationCategory> Categories { get; } = [];
    public List<Donor> Donors { get; } = [];
    public List<Donation> Donations { get; } = [];
    public List<PaymentTransaction> Transactions { get; } = [];
    public int SaveCount { get; private set; }

    public Task<IReadOnlyList<DonationCategory>> ListCategoriesAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<DonationCategory>>(Categories.ToList());

    public Task<DonationCategory?> GetCategoryAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Categories.FirstOrDefault(category => category.Id == id));

    public Task<Donor?> GetDonorByUserIdAsync(string userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Donors.FirstOrDefault(donor => donor.UserId == userId));

    public Task<Donation?> GetDonationAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Donations.FirstOrDefault(donation => donation.Id == id));

    public Task<PaymentTransaction?> GetTransactionByGatewayRefAsync(string gatewayRef, CancellationToken cancellationToken = default) =>
        Task.FromResult(Transactions.FirstOrDefault(transaction => transaction.GatewayRef == gatewayRef));

    public Task<PaymentTransaction?> GetTransactionByDonationIdAsync(Guid donationId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Transactions.FirstOrDefault(transaction => transaction.DonationId == donationId));

    public Task<IReadOnlyList<Donation>> ListDonationsByDonorAsync(Guid donorId, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Donation>>(Donations.Where(donation => donation.DonorId == donorId).ToList());

    public Task<IReadOnlyList<Donation>> ListDonationsAsync(int skip, int take, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Donation>>(Donations.OrderByDescending(donation => donation.CreatedAt).Skip(skip).Take(take).ToList());

    public Task<IReadOnlyList<Donation>> ListPendingCreatedBeforeAsync(DateTime cutoff, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Donation>>(
            Donations.Where(donation => donation.Status == DonationStatus.Pending && donation.CreatedAt < cutoff).ToList());

    public void AddDonor(Donor donor) => Donors.Add(donor);

    public void AddDonation(Donation donation) => Donations.Add(donation);

    public void AddTransaction(PaymentTransaction transaction) => Transactions.Add(transaction);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.CompletedTask;
    }
}
