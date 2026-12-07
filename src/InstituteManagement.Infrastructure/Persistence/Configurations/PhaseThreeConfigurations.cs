using InstituteManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InstituteManagement.Infrastructure.Persistence.Configurations;

public sealed class ManagedFileConfiguration : IEntityTypeConfiguration<ManagedFile>
{
    public void Configure(EntityTypeBuilder<ManagedFile> builder)
    {
        builder.ToTable("Managed_Files");
        builder.HasKey(x => x.ManagedFileId);
        builder.Property(x => x.ManagedFileId).HasColumnName("Managed_File_ID");
        builder.Property(x => x.DisplayName).HasMaxLength(260).IsRequired();
        builder.Property(x => x.Category).HasMaxLength(40).IsRequired();
        builder.Property(x => x.OwnerUserId).HasMaxLength(450).IsRequired();
        builder.Property(x => x.UploadedByUserId).HasMaxLength(450).IsRequired();
        builder.Property(x => x.UploadedByName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("Created_At");
        builder.Property(x => x.IsDeleted).HasColumnName("Is_Deleted");
        builder.HasIndex(x => new { x.OwnerUserId, x.IsDeleted, x.CreatedAt });
        builder.HasIndex(x => new { x.Category, x.IsDeleted, x.CreatedAt });
        builder.HasMany(x => x.Versions).WithOne(x => x.File).HasForeignKey(x => x.ManagedFileId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ManagedFileVersionConfiguration : IEntityTypeConfiguration<ManagedFileVersion>
{
    public void Configure(EntityTypeBuilder<ManagedFileVersion> builder)
    {
        builder.ToTable("Managed_File_Versions", t => t.HasCheckConstraint("CK_ManagedFileVersions_Size", "[SizeBytes] > 0"));
        builder.HasKey(x => x.ManagedFileVersionId);
        builder.Property(x => x.ManagedFileVersionId).HasColumnName("Managed_File_Version_ID");
        builder.Property(x => x.ManagedFileId).HasColumnName("Managed_File_ID");
        builder.Property(x => x.OriginalFileName).HasMaxLength(260).IsRequired();
        builder.Property(x => x.StoragePath).HasMaxLength(500).IsRequired();
        builder.Property(x => x.ContentType).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Sha256).HasMaxLength(64).IsRequired();
        builder.Property(x => x.UploadedByUserId).HasMaxLength(450).IsRequired();
        builder.Property(x => x.UploadedAt).HasColumnName("Uploaded_At");
        builder.HasIndex(x => new { x.ManagedFileId, x.VersionNumber }).IsUnique();
    }
}

public sealed class OtherRevenueCategoryConfiguration : IEntityTypeConfiguration<OtherRevenueCategory>
{
    public void Configure(EntityTypeBuilder<OtherRevenueCategory> builder)
    {
        builder.ToTable("Other_Revenue_Categories");
        builder.HasKey(x => x.OtherRevenueCategoryId);
        builder.Property(x => x.OtherRevenueCategoryId).HasColumnName("Other_Revenue_Category_ID");
        builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
        builder.HasIndex(x => x.Name).IsUnique();
    }
}

public sealed class OtherRevenueTransactionConfiguration : IEntityTypeConfiguration<OtherRevenueTransaction>
{
    public void Configure(EntityTypeBuilder<OtherRevenueTransaction> builder)
    {
        builder.ToTable("Other_Revenue_Transactions", t => t.HasCheckConstraint("CK_OtherRevenue_Amount", "[Amount] > 0"));
        builder.HasKey(x => x.OtherRevenueTransactionId);
        builder.Property(x => x.OtherRevenueTransactionId).HasColumnName("Other_Revenue_Transaction_ID");
        builder.Property(x => x.TransactionNumber).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(300).IsRequired();
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.CategoryId).HasColumnName("Category_ID");
        builder.Property(x => x.PaymentMethod).HasMaxLength(40).IsRequired();
        builder.Property(x => x.PayerName).HasMaxLength(180);
        builder.Property(x => x.ReferenceNumber).HasMaxLength(100);
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.Property(x => x.CreatedByUserId).HasMaxLength(450);
        builder.Property(x => x.CreatedAt).HasColumnName("Created_At");
        builder.Property(x => x.UpdatedAt).HasColumnName("Updated_At");
        builder.HasIndex(x => x.TransactionNumber).IsUnique();
        builder.HasIndex(x => new { x.TransactionDate, x.CategoryId, x.Status });
        builder.HasOne(x => x.Category).WithMany(x => x.Transactions).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}
