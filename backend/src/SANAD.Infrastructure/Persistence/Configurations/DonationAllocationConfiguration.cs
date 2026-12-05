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

        // Foreign keys to Donation (Module 3), Case (Module 1) and SpecificNeed (Module 2)
        // are added once those entities exist on the shared branch.
        builder.HasIndex(x => x.DonationId);
        builder.HasIndex(x => x.CaseId);
        builder.HasIndex(x => x.NeedId);
    }
}
