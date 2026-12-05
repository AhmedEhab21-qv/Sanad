using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SANAD.Domain.Entities;

namespace SANAD.Infrastructure.Persistence.Configurations;

public sealed class DonationAllocationConfiguration : IEntityTypeConfiguration<DonationAllocation>
{
    public void Configure(EntityTypeBuilder<DonationAllocation> builder)
    {
        builder.ToTable("DonationAllocations");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.AllocatedAt).IsRequired();

        // The Donation foreign key is added once Module 3's entity is merged into the shared branch.
        builder.HasOne<Case>()
            .WithMany()
            .HasForeignKey(x => x.CaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SpecificNeed>()
            .WithMany()
            .HasForeignKey(x => x.NeedId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.DonationId);
        builder.HasIndex(x => x.CaseId);
        builder.HasIndex(x => x.NeedId);
    }
}
