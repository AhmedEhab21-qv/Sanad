using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SANAD.Domain.Constants;
using SANAD.Domain.Entities;
using SANAD.Infrastructure.Identity;

namespace SANAD.Infrastructure.Persistence.Configurations;

public sealed class SpecificNeedConfiguration : IEntityTypeConfiguration<SpecificNeed>
{
    public void Configure(EntityTypeBuilder<SpecificNeed> builder)
    {
        builder.ToTable("SpecificNeeds", table =>
        {
            // ERD rule: IsDeleted = true requires DeletedAt, IsDeleted = false requires NULL.
            table.HasCheckConstraint(
                "CK_SpecificNeeds_SoftDelete",
                "([IsDeleted] = 1 AND [DeletedAt] IS NOT NULL) OR ([IsDeleted] = 0 AND [DeletedAt] IS NULL)");

            table.HasCheckConstraint(
                "CK_SpecificNeeds_Status",
                $"[Status] IN ({SqlList(NeedStatus.All)})");

            // No overfunding: funded amount stays between 0 and the estimated price (requirements FR-NEED-5).
            table.HasCheckConstraint(
                "CK_SpecificNeeds_Funding",
                "[EstimatedPrice] >= 0 AND [FundedAmount] >= 0 AND [FundedAmount] <= [EstimatedPrice]");

            // A recorded partial-assistance decision always carries a reason (requirements FR-DOC-10).
            table.HasCheckConstraint(
                "CK_SpecificNeeds_PartialAssistance",
                "[PartialAssistanceSuitable] IS NULL OR ([PartialAssistanceReason] IS NOT NULL AND LEN([PartialAssistanceReason]) > 0)");
        });

        builder.HasKey(need => need.Id);

        builder.Property(need => need.ValuedById)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(need => need.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(need => need.Category)
            .IsRequired()
            .HasMaxLength(100);

        // Money uses decimal(18,2) (requirements DR-5).
        builder.Property(need => need.EstimatedPrice).HasPrecision(18, 2);
        builder.Property(need => need.FundedAmount).HasPrecision(18, 2);

        // Open becomes Funded automatically when fully funded. Purchased and Closed have no transitions yet.
        builder.Property(need => need.Status)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(need => need.PartialAssistanceSuitable)
            .IsRequired(false);

        // The maximum length is our own choice; the ERD does not define it.
        builder.Property(need => need.PartialAssistanceReason)
            .IsRequired(false)
            .HasMaxLength(1000);

        builder.Property(need => need.CreatedAt).IsRequired();

        builder.Property(need => need.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(need => need.DeletedAt)
            .IsRequired(false);

        builder.Property(need => need.DeletedById)
            .IsRequired(false)
            .HasMaxLength(450);

        // Module 1 owns Case; we only reference it. No cascade delete.
        builder.HasOne<Case>()
            .WithMany()
            .HasForeignKey(need => need.CaseId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // Identity user keys are strings.
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(need => need.ValuedById)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(need => need.DeletedById)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(need => need.CaseId);

        builder.HasQueryFilter(need => !need.IsDeleted);
    }

    private static string SqlList(IEnumerable<string> values) =>
        string.Join(", ", values.Select(value => $"'{value}'"));
}