using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SANAD.Domain.Entities;
using SANAD.Infrastructure.Identity;

namespace SANAD.Infrastructure.Persistence.Configurations;

public sealed class FamilyConfiguration : IEntityTypeConfiguration<Family>
{
    public void Configure(EntityTypeBuilder<Family> builder)
    {
        builder.ToTable("Families", t =>
        {
            t.HasCheckConstraint(
                "CK_Families_SoftDelete",
                "([IsDeleted] = 1 AND [DeletedAt] IS NOT NULL) OR ([IsDeleted] = 0 AND [DeletedAt] IS NULL)");
        });

        builder.HasKey(f => f.Id);

        builder.Property(f => f.PrimaryBeneficiaryUserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.HasIndex(f => f.PrimaryBeneficiaryUserId)
            .IsUnique();

        builder.Property(f => f.HeadFullNameEnc)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(f => f.AddressEnc)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(f => f.PhoneEnc)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(f => f.Governorate)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(f => f.CreatedAt)
            .IsRequired();

        builder.Property(f => f.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(f => f.DeletedAt)
            .IsRequired(false);

        builder.Property(f => f.DeletedById)
            .IsRequired(false)
            .HasMaxLength(450);

        builder.Property(f => f.DeactivationReason)
            .IsRequired(false)
            .HasMaxLength(500);

        // Foreign keys to Identity ApplicationUser
        builder.HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<Family>(f => f.PrimaryBeneficiaryUserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(f => f.DeletedById)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // One-to-many relationship with FamilyMember
        builder.HasMany(f => f.Members)
            .WithOne(m => m.Family)
            .HasForeignKey(m => m.FamilyId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // Global query filter for soft delete
        builder.HasQueryFilter(f => !f.IsDeleted);
    }
}
