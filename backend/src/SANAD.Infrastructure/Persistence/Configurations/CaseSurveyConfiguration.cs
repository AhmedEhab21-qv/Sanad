using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SANAD.Domain.Entities;

namespace SANAD.Infrastructure.Persistence.Configurations;

public sealed class CaseSurveyConfiguration : IEntityTypeConfiguration<CaseSurvey>
{
    public void Configure(EntityTypeBuilder<CaseSurvey> builder)
    {
        builder.ToTable("CaseSurveys");

        builder.HasKey(survey => survey.CaseId);

        builder.Property(survey => survey.MonthlyIncome)
            .HasPrecision(18, 2);

        builder.Property(survey => survey.MonthlyRent)
            .HasPrecision(18, 2);

        builder.Property(survey => survey.HousingType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(survey => survey.ProviderStatus)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(survey => survey.DisabilitySeverity)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(survey => survey.MonthlyMedicalSpend)
            .HasPrecision(18, 2);

        builder.Property(survey => survey.HomeCondition)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasOne(survey => survey.Case)
            .WithOne(caseEntity => caseEntity.Survey)
            .HasForeignKey<CaseSurvey>(survey => survey.CaseId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(survey => !survey.Case!.IsDeleted);
    }
}
