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
