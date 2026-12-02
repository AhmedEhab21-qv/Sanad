using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SANAD.Domain.Constants;
using SANAD.Domain.Entities;
using SANAD.Infrastructure.Identity;

namespace SANAD.Infrastructure.Persistence.Configurations;

public sealed class CaseApprovalConfiguration : IEntityTypeConfiguration<CaseApproval>
{
    public void Configure(EntityTypeBuilder<CaseApproval> builder)
    {
        builder.ToTable("CaseApprovals", table =>
        {
            table.HasCheckConstraint(
                "CK_CaseApprovals_Step",
                $"[Step] IN ({In(CaseApprovalStep.All)})");
            table.HasCheckConstraint(
                "CK_CaseApprovals_Decision",
                $"[Decision] IN ({In(CaseApprovalDecision.All)})");
        });

        builder.HasKey(approval => approval.Id);

        builder.Property(approval => approval.ActorId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(approval => approval.Step)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(approval => approval.Decision)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(approval => approval.Comment)
            .IsRequired(false)
            .HasMaxLength(1000);

        builder.HasIndex(approval => approval.CaseId);

        builder.HasOne(approval => approval.Case)
            .WithMany(caseEntity => caseEntity.Approvals)
            .HasForeignKey(approval => approval.CaseId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(approval => approval.ActorId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(approval => !approval.Case!.IsDeleted);
    }

    private static string In(IEnumerable<string> values) =>
        string.Join(", ", values.Select(value => $"'{value}'"));
}
