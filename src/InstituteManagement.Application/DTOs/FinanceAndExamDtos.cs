namespace InstituteManagement.Application.DTOs;

public class FinancialSummaryDto
{
    public decimal TotalBilled { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal TotalPending { get; set; }
    public decimal TotalRefunded { get; set; }
    public double CollectionPercentage { get; set; }
    public decimal TodayCollected { get; set; }
    public decimal MonthCollected { get; set; }
    public decimal YearCollected { get; set; }
}

public class StudentFeeDto
{
    public int FeeId { get; set; }
    public int StudentId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public int? TermId { get; set; }
    public string? TermLabel { get; set; }
    public string FeeTitle { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount => Math.Max(0, TotalAmount - PaidAmount);
    public DateOnly? DueDate { get; set; }
    public string FeeStatus { get; set; } = "Pending";
}

public class StudentPaymentDto
{
    public int PaymentId { get; set; }
    public int StudentId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string DeptName { get; set; } = string.Empty;
    public int? FeeId { get; set; }
    public DateOnly PaymentDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public decimal Amount { get; set; }
    public string PaymentType { get; set; } = "Tuition";
    public string PaymentMethod { get; set; } = "Cash";
    public string PaymentStatus { get; set; } = "Paid";
    public string? ReceiptNumber { get; set; }
    public string? Notes { get; set; }
}

public class ExamCommitteeDto
{
    public int CommitteeId { get; set; }
    public int TermId { get; set; }
    public string TermLabel { get; set; } = string.Empty;
    public string CommitteeName { get; set; } = string.Empty;
    public int? HeadStaffId { get; set; }
    public string? HeadStaffName { get; set; }
    public string? Location { get; set; }
    public string? Notes { get; set; }
}

public class ExamDto
{
    public int ExamId { get; set; }
    public string ExamName { get; set; } = string.Empty;
    public int SectionId { get; set; }
    public int DeptId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public byte? AcademicYear { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string SectionNumber { get; set; } = string.Empty;
    public int? CommitteeId { get; set; }
    public string? CommitteeName { get; set; }
    public DateOnly ExamDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public decimal MaxMark { get; set; } = 100;
    public string ExamType { get; set; } = "Final";
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public int ResultsCount { get; set; }
}

public class ExamScheduleDto
{
    public int ScheduleId { get; set; }
    public int ExamId { get; set; }
    public string ExamLabel { get; set; } = string.Empty;
    public int? RoomId { get; set; }
    public string? RoomNumber { get; set; }
    public DateOnly ExamDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public TimeOnly StartTime { get; set; } = new(9, 0);
    public TimeOnly EndTime { get; set; } = new(12, 0);
    public string? InvigilatorName { get; set; }
}

public class ExamResultEntryDto
{
    public int ResultId { get; set; }
    public int ExamId { get; set; }
    public int StudentId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string ExamType { get; set; } = string.Empty;
    public decimal MaxMark { get; set; }
    public decimal PracticalMark { get; set; }
    public decimal TheoreticalMark { get; set; }
    public decimal Mark { get; set; }
    public string? Grade { get; set; }
    public string ResultStatus { get; set; } = "Pending";
    public bool IsPublished { get; set; }
}

public class ExamAnalyticsDto
{
    public int TotalResults { get; set; }
    public int PassCount { get; set; }
    public int FailCount { get; set; }
    public int AbsentCount { get; set; }
    public double PassRate => TotalResults == 0 ? 0 : Math.Round((double)PassCount / TotalResults * 100, 1);
    public List<GradeDistributionDto> GradeDistribution { get; set; } = new();
}

public class GradeImportRowDto
{
    public int RowNumber { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public decimal PracticalMark { get; set; }
    public decimal TheoreticalMark { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public bool HasExistingGrade { get; set; }
    public string? Error { get; set; }
    public bool IsValid => string.IsNullOrWhiteSpace(Error);
}

public class GradeImportPreviewDto
{
    public int ExamId { get; set; }
    public List<GradeImportRowDto> Rows { get; set; } = new();
    public int ValidCount => Rows.Count(r => r.IsValid && !r.HasExistingGrade);
    public int ConflictCount => Rows.Count(r => r.IsValid && r.HasExistingGrade);
    public int InvalidCount => Rows.Count(r => !r.IsValid);
}

public class ExpenseCategoryDto
{
    public int ExpenseCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class InstituteExpenseDto
{
    public int ExpenseId { get; set; }
    public string TransactionNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int ExpenseCategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public DateOnly ExpenseDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string PaymentMethod { get; set; } = "Cash";
    public string? ResponsibleUserId { get; set; }
    public string? ResponsibleName { get; set; }
    public string? Beneficiary { get; set; }
    public string? AttachmentPath { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = "Paid";
    public DateTime CreatedAt { get; set; }
}

public class ExpenseSummaryDto
{
    public decimal TotalExpenses { get; set; }
    public decimal MonthExpenses { get; set; }
    public decimal TodayExpenses { get; set; }
    public int TransactionCount { get; set; }
    public List<(string Category, decimal Amount)> ByCategory { get; set; } = new();
}

public class OtherRevenueCategoryDto
{
    public int OtherRevenueCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class OtherRevenueTransactionDto
{
    public int OtherRevenueTransactionId { get; set; }
    public string TransactionNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public DateOnly TransactionDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string PaymentMethod { get; set; } = "Cash";
    public string? PayerName { get; set; }
    public string? ReferenceNumber { get; set; }
    public string Status { get; set; } = "Paid";
}

public class FinancialReportRequest
{
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public int? DepartmentId { get; set; }
    public byte? AcademicYear { get; set; }
}

public class FinancialReportLineDto
{
    public string Category { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public decimal Expense { get; set; }
}

public class FinancialReportDto
{
    public decimal StudentRevenue { get; set; }
    public decimal OtherRevenue { get; set; }
    public decimal GrossRevenue => StudentRevenue + OtherRevenue;
    public decimal RefundedStudentPayments { get; set; }
    public decimal Expenses { get; set; }
    public decimal NetBalance => InstituteManagement.Application.Validation.PhaseThreeValidationRules.CalculateNetBalance(StudentRevenue, OtherRevenue, RefundedStudentPayments, Expenses);
    public decimal OutstandingStudentFees { get; set; }
    public string? ScopeNote { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public List<FinancialReportLineDto> ByCategory { get; set; } = new();
}

public class ManagedFileDto
{
    public Guid ManagedFileId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string OwnerUserId { get; set; } = string.Empty;
    public string UploadedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int LatestVersionNumber { get; set; }
    public int VersionCount { get; set; }
    public string? LatestFileName { get; set; }
    public string? LatestContentType { get; set; }
    public long LatestSizeBytes { get; set; }
}

public class ManagedFileVersionDto
{
    public int VersionNumber { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string UploadedByUserId { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
}

public record PrivateFileWriteResult(string StoragePath, string ContentType, long SizeBytes, string Sha256);
public record ManagedFileDownload(string AbsolutePath, string DisplayName, string ContentType, bool InlinePreview);

public class GradeImportBatchDto
{
    public int GradeImportBatchId { get; set; }
    public int ExamId { get; set; }
    public string ExamName { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string? UploadedByUserId { get; set; }
    public string? UploadedByName { get; set; }
    public DateTime UploadedAt { get; set; }
    public int TotalRows { get; set; }
    public int SuccessfulRows { get; set; }
    public int FailedRows { get; set; }
    public int SkippedRows { get; set; }
    public int UpdatedRows { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class GradeImportBatchRowDto
{
    public int RowNumber { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string? StudentName { get; set; }
    public decimal? PracticalMark { get; set; }
    public decimal? TheoreticalMark { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ErrorDetails { get; set; }
}

public class GradeDistributionDto
{
    public string Grade { get; set; } = string.Empty;
    public int Count { get; set; }
}
