namespace InstituteManagement.Domain.Enums;

public enum GenderType
{
    Male = 1,
    Female = 2,
    Other = 3
}

public enum StudyStage
{
    FirstStage = 1,
    SecondStage = 2
}

public enum StudentStatus
{
    Active = 1,
    Graduated = 2,
    Suspended = 3,
    Withdrawn = 4
}

public enum EmploymentStatus
{
    Active = 1,
    OnLeave = 2,
    Resigned = 3
}

public enum SemesterName
{
    First = 1,
    Second = 2,
    Summer = 3
}

public enum RoomType
{
    Classroom = 1,
    Lab = 2,
    Office = 3,
    Hall = 4,
    Other = 5
}

public enum EnrollmentStatus
{
    Enrolled = 1,
    Completed = 2,
    Dropped = 3
}

public enum ExamType
{
    Midterm = 1,
    Practical = 2,
    Final = 3,
    Quiz = 4,
    Other = 5
}

public enum ResultStatus
{
    Pending = 0,
    Pass = 1,
    Fail = 2,
    Absent = 3
}

public enum AttendanceStatus
{
    Present = 1,
    Absent = 2,
    Late = 3,
    Excused = 4
}

public enum PaymentStatus
{
    Paid = 1,
    Pending = 2,
    Refunded = 3
}

public enum FeeStatus
{
    Pending = 1,
    Partial = 2,
    Paid = 3,
    Cancelled = 4
}

public enum DocumentStatus
{
    Submitted = 1,
    Missing = 2,
    UnderReview = 3,
    Approved = 4,
    Rejected = 5
}

public enum CopyStatus
{
    Available = 1,
    Borrowed = 2,
    Lost = 3,
    Damaged = 4,
    Reserved = 5
}

public enum BorrowStatus
{
    Borrowed = 1,
    Returned = 2,
    Overdue = 3,
    Lost = 4
}

public enum EquipmentCondition
{
    New = 1,
    Good = 2,
    NeedsMaintenance = 3,
    Damaged = 4
}

public enum AvailabilityStatus
{
    Available = 1,
    Unavailable = 2
}

public enum TrainingStatus
{
    Planned = 1,
    InProgress = 2,
    Completed = 3,
    Cancelled = 4
}

public enum TicketStatus
{
    Open = 1,
    InProgress = 2,
    Resolved = 3,
    Closed = 4
}

public enum PriorityLevel
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}
