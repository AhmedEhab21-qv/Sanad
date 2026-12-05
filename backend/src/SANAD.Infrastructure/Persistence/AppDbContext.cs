using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SANAD.Domain.Entities;
using SANAD.Infrastructure.Identity;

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
