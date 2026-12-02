using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SANAD.Domain.Constants;
using SANAD.Domain.Entities;

namespace SANAD.Infrastructure.Persistence.Configurations;

public sealed class ScoreResultConfiguration : IEntityTypeConfiguration<ScoreResult>
{
    public void Configure(EntityTypeBuilder<ScoreResult> builder)
    {
        builder.ToTable("ScoreResults", table =>
        {
            table.HasCheckConstraint(
                "CK_ScoreResults_PriorityBand",
                $"[PriorityBand] IN ({SqlList(PriorityBand.All)})");
        });

        builder.HasKey(result => result.Id);

        // Scores are 0-100 and rounded to 2 decimals (approved scoring decision 2).
        builder.Property(result => result.FinancialScore).HasPrecision(5, 2);
        builder.Property(result => result.SocialScore).HasPrecision(5, 2);
        builder.Property(result => result.HealthScore).HasPrecision(5, 2);
        builder.Property(result => result.EducationScore).HasPrecision(5, 2);
        builder.Property(result => result.BaseScore).HasPrecision(5, 2);
        builder.Property(result => result.PriorityScore).HasPrecision(5, 2);
        builder.Property(result => result.WaitFactor).HasPrecision(5, 4);

        builder.Property(result => result.WaitDays).IsRequired();

        builder.Property(result => result.PriorityBand)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(result => result.InputsJson).IsRequired();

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

    private static string SqlList(IEnumerable<string> values) =>
        string.Join(", ", values.Select(value => $"'{value}'"));
}