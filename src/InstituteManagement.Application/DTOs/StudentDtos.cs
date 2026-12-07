namespace InstituteManagement.Application.DTOs;

public class StudentFilterQuery : PagedQuery
{
    public int? DeptId { get; set; }
    public byte? AcademicYear { get; set; }
    public string? Status { get; set; }
    public string? StudyStage { get; set; }
}

public class StudentImportRowDto
{
    public int RowNumber { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string DepartmentReference { get; set; } = string.Empty;
    public string? NationalId { get; set; }
    public string? Phone { get; set; }
    public byte AcademicYear { get; set; }
    public int? DepartmentId { get; set; }
    public string Status { get; set; } = "جديد";
    public string? Error { get; set; }
    public bool IsValid => string.IsNullOrWhiteSpace(Error) && DepartmentId.HasValue && Status == "جديد";
}

public class StudentImportPreviewDto
{
    public List<StudentImportRowDto> Rows { get; set; } = new();
    public int NewCount => Rows.Count(r => r.IsValid);
    public int DuplicateCount => Rows.Count(r => r.Status == "مكرر");
    public int InvalidCount => Rows.Count(r => !r.IsValid && r.Status != "مكرر");
}

public class StudentListDto
{
    public int StudentId { get; set; }
    public int DeptId { get; set; }
    public string DeptName { get; set; } = string.Empty;
    public string StudentCode { get; set; } = string.Empty;
    public string? NationalId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public byte? AcademicYear { get; set; }
    public string? StudyStage { get; set; }
    public string Status { get; set; } = "Active";
    public DateOnly AdmissionDate { get; set; }
    public string? ProfilePicturePath { get; set; }
}

public class StudentSaveDto
{
    public int StudentId { get; set; }
    public int DeptId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string? NationalId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly? BirthDate { get; set; }
    public string? Gender { get; set; } = "Male";
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public DateOnly AdmissionDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public byte? AcademicYear { get; set; } = 1;
    public string? StudyStage { get; set; } = "First Stage";
    public string Status { get; set; } = "Active";
    public string? ProfilePicturePath { get; set; }

    // Optional Guardian
    public string? GuardianName { get; set; }
    public string? GuardianRelationship { get; set; }
    public string? GuardianPhone { get; set; }
}

public class StudentDetailDto : StudentListDto
{
    public DateOnly? BirthDate { get; set; }
    public string? Gender { get; set; }
    public string? Address { get; set; }
    public string? UserId { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal TotalPendingFees { get; set; }
    public double AttendanceRate { get; set; }
    public List<StudentGuardianDto> Guardians { get; set; } = new();
    public List<StudentDocumentDto> Documents { get; set; } = new();
    public List<StudentPaymentSummaryItemDto> Payments { get; set; } = new();
    public List<StudentFeeItemDto> Fees { get; set; } = new();
    public List<StudentEnrollmentHistoryDto> Enrollments { get; set; } = new();
    public List<StudentExamResultItemDto> ExamResults { get; set; } = new();
    public List<StudentTransferDto> Transfers { get; set; } = new();
    public List<StudentDisciplinaryDto> DisciplinaryRecords { get; set; } = new();
    public List<TimetableDto> Timetables { get; set; } = new();
    public List<AttendanceRecordDto> Attendances { get; set; } = new();
    public List<BorrowingDto> Borrowings { get; set; } = new();
}

public class StudentGuardianDto
{
    public int GuardianId { get; set; }
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Relationship { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? NationalId { get; set; }
    public string? Occupation { get; set; }
    public string? Address { get; set; }
}

public class StudentDocumentDto
{
    public int DocumentId { get; set; }
    public int StudentId { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public string? FileName { get; set; }
    public string? FilePath { get; set; }
    public DateOnly UploadDate { get; set; }
    public string DocumentStatus { get; set; } = "Submitted";
}

public class StudentPaymentSummaryItemDto
{
    public int PaymentId { get; set; }
    public DateOnly PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string PaymentType { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string? ReceiptNumber { get; set; }
}

public class StudentFeeItemDto
{
    public int FeeId { get; set; }
    public string FeeTitle { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount => Math.Max(0, TotalAmount - PaidAmount);
    public DateOnly? DueDate { get; set; }
    public string FeeStatus { get; set; } = "Pending";
}

public class StudentEnrollmentHistoryDto
{
    public int EnrollmentId { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string TermLabel { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public string EnrollmentStatus { get; set; } = string.Empty;
    public DateOnly EnrollmentDate { get; set; }
}

public class StudentExamResultItemDto
{
    public int ResultId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string ExamType { get; set; } = string.Empty;
    public DateOnly ExamDate { get; set; }
    public decimal MaxMark { get; set; }
    public decimal PracticalMark { get; set; }
    public decimal TheoreticalMark { get; set; }
    public decimal Mark { get; set; }
    public string? Grade { get; set; }
    public string ResultStatus { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
}

public class StudentTransferDto
{
    public int TransferId { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int? FromDeptId { get; set; }
    public string? FromDeptName { get; set; }
    public int? ToDeptId { get; set; }
    public string? ToDeptName { get; set; }
    public string? ExternalInstitute { get; set; }
    public string TransferType { get; set; } = "Internal";
    public DateOnly TransferDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string? Reason { get; set; }
    public string ApprovalStatus { get; set; } = "Pending";
}

public class StudentDisciplinaryDto
{
    public int RecordId { get; set; }
    public int StudentId { get; set; }
    public DateOnly IncidentDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string ViolationType { get; set; } = string.Empty;
    public string? Penalty { get; set; }
    public string? Notes { get; set; }
}
