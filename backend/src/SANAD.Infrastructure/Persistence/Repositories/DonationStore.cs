using Microsoft.EntityFrameworkCore;
using SANAD.Application.Features.Donations;
using SANAD.Domain.Enums;
using SANAD.Domain.Models;

namespace SANAD.Infrastructure.Persistence.Repositories;

public sealed class DonationStore(AppDbContext db) : IDonationStore
{
    public async Task<IReadOnlyList<DonationCategory>> ListCategoriesAsync(CancellationToken cancellationToken = default) =>
        await db.DonationCategories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .ToListAsync(cancellationToken);

    public Task<DonationCategory?> GetCategoryAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.DonationCategories.FirstOrDefaultAsync(category => category.Id == id, cancellationToken);

    public Task<Donor?> GetDonorByUserIdAsync(string userId, CancellationToken cancellationToken = default) =>
        db.Donors.FirstOrDefaultAsync(donor => donor.UserId == userId, cancellationToken);

    public Task<Donation?> GetDonationAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Donations.FirstOrDefaultAsync(donation => donation.Id == id, cancellationToken);

    public Task<PaymentTransaction?> GetTransactionByGatewayRefAsync(string gatewayRef, CancellationToken cancellationToken = default) =>
        db.PaymentTransactions.FirstOrDefaultAsync(transaction => transaction.GatewayRef == gatewayRef, cancellationToken);

    public Task<PaymentTransaction?> GetTransactionByDonationIdAsync(Guid donationId, CancellationToken cancellationToken = default) =>
        db.PaymentTransactions.FirstOrDefaultAsync(transaction => transaction.DonationId == donationId, cancellationToken);

    public async Task<IReadOnlyList<Donation>> ListDonationsByDonorAsync(Guid donorId, CancellationToken cancellationToken = default) =>
        await db.Donations
            .AsNoTracking()
            .Where(donation => donation.DonorId == donorId)
            .OrderByDescending(donation => donation.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Donation>> ListDonationsAsync(int skip, int take, CancellationToken cancellationToken = default) =>
        await db.Donations
            .AsNoTracking()
            .OrderByDescending(donation => donation.CreatedAt)
            .ThenBy(donation => donation.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Donation>> ListPendingCreatedBeforeAsync(DateTime cutoff, CancellationToken cancellationToken = default) =>
        await db.Donations
            .Where(donation => donation.Status == DonationStatus.Pending && donation.CreatedAt < cutoff)
            .ToListAsync(cancellationToken);

    public void AddDonor(Donor donor) => db.Donors.Add(donor);

    public void AddDonation(Donation donation) => db.Donations.Add(donation);

    public void AddTransaction(PaymentTransaction transaction) => db.PaymentTransactions.Add(transaction);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await db.SaveChangesAsync(cancellationToken);
}
