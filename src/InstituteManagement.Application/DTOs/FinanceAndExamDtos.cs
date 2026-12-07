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
    public int SectionId { get; set; }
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

public class GradeDistributionDto
{
    public string Grade { get; set; } = string.Empty;
    public int Count { get; set; }
}
