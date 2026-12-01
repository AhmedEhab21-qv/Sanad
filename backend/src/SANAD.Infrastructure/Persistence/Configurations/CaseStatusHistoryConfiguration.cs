using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SANAD.Domain.Constants;
using SANAD.Domain.Entities;
using SANAD.Infrastructure.Identity;

namespace SANAD.Infrastructure.Persistence.Configurations;

public sealed class CaseStatusHistoryConfiguration : IEntityTypeConfiguration<CaseStatusHistory>
{
    public void Configure(EntityTypeBuilder<CaseStatusHistory> builder)
    {
        builder.ToTable("CaseStatusHistories", table =>
        {
            table.HasCheckConstraint(
                "CK_CaseStatusHistories_FromStatus",
                $"[FromStatus] IN ({StatusValues()})");
            table.HasCheckConstraint(
                "CK_CaseStatusHistories_ToStatus",
                $"[ToStatus] IN ({StatusValues()})");
        });

        builder.HasKey(history => history.Id);

        builder.Property(history => history.FromStatus)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(history => history.ToStatus)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(history => history.ReviewerId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(history => history.Reason)
            .IsRequired(false)
            .HasMaxLength(1000);

        builder.HasOne(history => history.Case)
            .WithMany(caseEntity => caseEntity.StatusHistory)
            .HasForeignKey(history => history.CaseId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(history => history.ReviewerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(history => !history.Case!.IsDeleted);
    }

    private static string StatusValues() =>
        string.Join(", ", CaseStatus.All.Select(status => $"'{status}'"));
}
