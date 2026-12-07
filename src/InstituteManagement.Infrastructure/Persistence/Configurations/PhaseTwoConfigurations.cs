using InstituteManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InstituteManagement.Infrastructure.Persistence.Configurations;

public sealed class ExpenseCategoryConfiguration : IEntityTypeConfiguration<ExpenseCategory>
{
    public void Configure(EntityTypeBuilder<ExpenseCategory> builder)
    {
        builder.ToTable("Expense_Categories");
        builder.HasKey(x => x.ExpenseCategoryId);
        builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
        builder.HasIndex(x => x.Name).IsUnique();
    }
}

public sealed class InstituteExpenseConfiguration : IEntityTypeConfiguration<InstituteExpense>
{
    public void Configure(EntityTypeBuilder<InstituteExpense> builder)
    {
        builder.ToTable("Institute_Expenses");
        builder.HasKey(x => x.ExpenseId);
        builder.Property(x => x.TransactionNumber).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(300).IsRequired();
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.PaymentMethod).HasMaxLength(40).IsRequired();
        builder.Property(x => x.ResponsibleUserId).HasMaxLength(450);
        builder.Property(x => x.CreatedByUserId).HasMaxLength(450);
        builder.Property(x => x.Beneficiary).HasMaxLength(200);
        builder.Property(x => x.AttachmentPath).HasMaxLength(500);
        builder.Property(x => x.Notes).HasMaxLength(1000);
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => x.TransactionNumber).IsUnique();
        builder.HasIndex(x => new { x.ExpenseDate, x.ExpenseCategoryId });
        builder.HasOne(x => x.Category).WithMany(x => x.Expenses).HasForeignKey(x => x.ExpenseCategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.ToTable(t => t.HasCheckConstraint("CK_InstituteExpenses_Amount", "[Amount] > 0"));
    }
}

public sealed class GradeImportBatchConfiguration : IEntityTypeConfiguration<GradeImportBatch>
{
    public void Configure(EntityTypeBuilder<GradeImportBatch> builder)
    {
        builder.ToTable("Grade_Import_Batches");
        builder.HasKey(x => x.GradeImportBatchId);
        builder.Property(x => x.FileName).HasMaxLength(260).IsRequired();
        builder.Property(x => x.UploadedByUserId).HasMaxLength(450);
        builder.Property(x => x.Status).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => new { x.ExamId, x.UploadedAt });
        builder.HasOne(x => x.Exam).WithMany(x => x.GradeImportBatches).HasForeignKey(x => x.ExamId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class GradeImportBatchRowConfiguration : IEntityTypeConfiguration<GradeImportBatchRow>
{
    public void Configure(EntityTypeBuilder<GradeImportBatchRow> builder)
    {
        builder.ToTable("Grade_Import_Batch_Rows");
        builder.HasKey(x => x.GradeImportBatchRowId);
        builder.Property(x => x.StudentCode).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.Property(x => x.ErrorDetails).HasMaxLength(1000);
        builder.Property(x => x.PracticalMark).HasPrecision(9, 2);
        builder.Property(x => x.TheoreticalMark).HasPrecision(9, 2);
        builder.HasIndex(x => new { x.GradeImportBatchId, x.RowNumber }).IsUnique();
        builder.HasOne(x => x.Batch).WithMany(x => x.Rows).HasForeignKey(x => x.GradeImportBatchId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.StudentResult).WithMany().HasForeignKey(x => x.StudentResultId).OnDelete(DeleteBehavior.SetNull);
    }
}
