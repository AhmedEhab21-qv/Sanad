using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SANAD.Domain.Entities;

namespace SANAD.Infrastructure.Persistence.Configurations;

public sealed class ScoreResultConfiguration : IEntityTypeConfiguration<ScoreResult>
{
    public void Configure(EntityTypeBuilder<ScoreResult> builder)
    {
        builder.ToTable("ScoreResults");

        builder.HasKey(result => result.Id);

        // Storage precision only (scores are 0-100). The rounding rule itself is
        // still UNRESOLVED and is not decided here.
        builder.Property(result => result.FinancialScore).HasPrecision(7, 4);
        builder.Property(result => result.SocialScore).HasPrecision(7, 4);
        builder.Property(result => result.HealthScore).HasPrecision(7, 4);
        builder.Property(result => result.EducationScore).HasPrecision(7, 4);
        builder.Property(result => result.BaseScore).HasPrecision(7, 4);
        builder.Property(result => result.PriorityScore).HasPrecision(7, 4);
        builder.Property(result => result.WaitFactor).HasPrecision(5, 4);

        builder.Property(result => result.WaitDays).IsRequired();

        builder.Property(result => result.PriorityBand)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(result => result.CalculatedAt).IsRequired();

        // Module 1 owns Case; we only reference it. No cascade delete.
        builder.HasOne<Case>()
            .WithMany()
            .HasForeignKey(result => result.CaseId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // Historical results keep the rule set version they were calculated with.
        builder.HasOne<ScoringRuleSet>()
            .WithMany()
            .HasForeignKey(result => result.RuleSetId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(result => result.CaseId);
        builder.HasIndex(result => result.RuleSetId);
    }
}