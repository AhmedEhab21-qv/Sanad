using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SANAD.Domain.Entities;
using SANAD.Domain.Models;
using SANAD.Infrastructure.Identity;
using SANAD.Infrastructure.Persistence.Interceptors;

namespace SANAD.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Family> Families => Set<Family>();

    public DbSet<FamilyMember> FamilyMembers => Set<FamilyMember>();

    public DbSet<Case> Cases => Set<Case>();

    public DbSet<CaseSurvey> CaseSurveys => Set<CaseSurvey>();

    public DbSet<CaseStatusHistory> CaseStatusHistories => Set<CaseStatusHistory>();

    public DbSet<CaseApproval> CaseApprovals => Set<CaseApproval>();

    // Module 4: Fund Allocation & Payouts.
    public DbSet<DonationAllocation> DonationAllocations => Set<DonationAllocation>();

    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();

    public DbSet<Payout> Payouts => Set<Payout>();

    public DbSet<PayoutApproval> PayoutApprovals => Set<PayoutApproval>();

    public DbSet<Donor> Donors => Set<Donor>();

    public DbSet<DonationCategory> DonationCategories => Set<DonationCategory>();

    public DbSet<Donation> Donations => Set<Donation>();

    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Writes the ledger entries of a donation in the same save that confirms it.
        optionsBuilder.AddInterceptors(DonationLedgerInterceptor.Instance);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<ApplicationUser>()
            .Property(user => user.IsActive)
            .HasDefaultValue(true);
        builder.Entity<ApplicationUser>()
            .Property(user => user.IsOnboardingComplete)
            .HasDefaultValue(true);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
