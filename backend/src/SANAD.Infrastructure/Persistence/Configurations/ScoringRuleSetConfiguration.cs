using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SANAD.Domain.Entities;
using SANAD.Infrastructure.Identity;

namespace SANAD.Infrastructure.Persistence.Configurations;

public sealed class ScoringRuleSetConfiguration : IEntityTypeConfiguration<ScoringRuleSet>
{
    public void Configure(EntityTypeBuilder<ScoringRuleSet> builder)
    {
        builder.ToTable("ScoringRuleSets");

        builder.HasKey(x => x.Id);

        // Each saved rule set is a new version; version numbers are unique.
        builder.HasIndex(x => x.Version).IsUnique();

        builder.Property(x => x.WeightFinancial).HasPrecision(5, 4);
        builder.Property(x => x.WeightSocial).HasPrecision(5, 4);
        builder.Property(x => x.WeightHealth).HasPrecision(5, 4);
        builder.Property(x => x.WeightEducation).HasPrecision(5, 4);

        builder.Property(x => x.PovertyThreshold).HasPrecision(18, 2);
        builder.Property(x => x.WaitLambda).HasPrecision(5, 4);

        builder.Property(x => x.PointTablesJson).IsRequired();

        // Only one rule set may be active at a time.
        builder.HasIndex(x => x.IsActive).IsUnique().HasFilter("[IsActive] = 1");

        // CreatedById references the existing ASP.NET Core Identity user (string key).
        builder.Property(x => x.CreatedById).IsRequired().HasMaxLength(450);
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}