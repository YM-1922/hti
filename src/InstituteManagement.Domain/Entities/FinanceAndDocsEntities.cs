namespace InstituteManagement.Domain.Entities;

public class StudentFee
{
    public int FeeId { get; set; }
    public int StudentId { get; set; }
    public int? TermId { get; set; }
    public string FeeTitle { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public DateOnly? DueDate { get; set; }
    public string FeeStatus { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Student? Student { get; set; }
    public AcademicTerm? AcademicTerm { get; set; }
    public ICollection<StudentPayment> Payments { get; set; } = new List<StudentPayment>();
}

public class StudentPayment
{
    public int PaymentId { get; set; }
    public int StudentId { get; set; }
    public int? FinancialId { get; set; }
    public int? FeeId { get; set; }
    public DateOnly PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string PaymentType { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = "Cash";
    public string PaymentStatus { get; set; } = "Paid";
    public string? ReceiptNumber { get; set; }
    public string? Notes { get; set; }
    public string? RecordedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Student? Student { get; set; }
    public FinancialAffairs? FinancialAffairs { get; set; }
    public StudentFee? StudentFee { get; set; }
}

public class StudentDocument
{
    public int DocumentId { get; set; }
    public int StudentId { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public string? FileName { get; set; }
    public string? FilePath { get; set; }
    public DateOnly UploadDate { get; set; }
    public string DocumentStatus { get; set; } = "Submitted";

    public Student? Student { get; set; }
}

public class ExpenseCategory
{
    public int ExpenseCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public ICollection<InstituteExpense> Expenses { get; set; } = new List<InstituteExpense>();
}

public class InstituteExpense
{
    public int ExpenseId { get; set; }
    public string TransactionNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int ExpenseCategoryId { get; set; }
    public DateOnly ExpenseDate { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public string? ResponsibleUserId { get; set; }
    public string? Beneficiary { get; set; }
    public string? AttachmentPath { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = "Paid";
    public string? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ExpenseCategory? Category { get; set; }
}

public class GradeImportBatch
{
    public int GradeImportBatchId { get; set; }
    public int ExamId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? UploadedByUserId { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public int TotalRows { get; set; }
    public int SuccessfulRows { get; set; }
    public int FailedRows { get; set; }
    public int SkippedRows { get; set; }
    public int UpdatedRows { get; set; }
    public string Status { get; set; } = "Completed";
    public ExamResult? Exam { get; set; }
    public ICollection<GradeImportBatchRow> Rows { get; set; } = new List<GradeImportBatchRow>();
}

public class GradeImportBatchRow
{
    public int GradeImportBatchRowId { get; set; }
    public int GradeImportBatchId { get; set; }
    public int RowNumber { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public int? StudentId { get; set; }
    public int? StudentResultId { get; set; }
    public decimal? PracticalMark { get; set; }
    public decimal? TheoreticalMark { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ErrorDetails { get; set; }
    public GradeImportBatch? Batch { get; set; }
    public Student? Student { get; set; }
    public StudentResult? StudentResult { get; set; }
}
