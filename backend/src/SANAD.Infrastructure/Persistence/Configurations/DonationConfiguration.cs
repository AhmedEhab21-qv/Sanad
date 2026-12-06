using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SANAD.Domain.Models;

namespace SANAD.Infrastructure.Persistence.Configurations;

public sealed class DonationConfiguration : IEntityTypeConfiguration<Donation>
{
    public void Configure(EntityTypeBuilder<Donation> builder)
    {
        builder.ToTable("Donations", table =>
        {
            table.HasCheckConstraint("CK_Donations_Amount", "[Amount] > 0");
            table.HasCheckConstraint("CK_Donations_FeeAmount", "[FeeAmount] >= 0");
            table.HasCheckConstraint(
                "CK_Donations_ConfirmedAt",
                "([Status] IN ('Pending', 'Failed') AND [ConfirmedAt] IS NULL) OR ([Status] IN ('Succeeded', 'Refunded') AND [ConfirmedAt] IS NOT NULL)");
        });

        builder.HasKey(donation => donation.Id);
        builder.Property(donation => donation.Id).ValueGeneratedNever();

        builder.Property(donation => donation.Amount).HasPrecision(18, 2);
        builder.Property(donation => donation.FeeAmount).HasPrecision(18, 2);
        builder.Property(donation => donation.Currency).IsRequired().HasMaxLength(10);
        builder.Property(donation => donation.Status).HasConversion<string>().HasMaxLength(16);

        builder.HasOne<Donor>()
            .WithMany()
            .HasForeignKey(donation => donation.DonorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DonationCategory>()
            .WithMany()
            .HasForeignKey(donation => donation.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
