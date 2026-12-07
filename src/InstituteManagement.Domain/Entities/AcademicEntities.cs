namespace InstituteManagement.Domain.Entities;

public class AcademicTerm
{
    public int TermId { get; set; }
    public int InstituteId { get; set; }
    public string AcademicYearLabel { get; set; } = string.Empty;
    public string SemesterName { get; set; } = "First";
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsCurrent { get; set; }

    public Institute? Institute { get; set; }
    public ICollection<CourseSection> CourseSections { get; set; } = new List<CourseSection>();
    public ICollection<ExamCommittee> ExamCommittees { get; set; } = new List<ExamCommittee>();
    public ICollection<StudentFee> StudentFees { get; set; } = new List<StudentFee>();
}

public class Course
{
    public int CourseId { get; set; }
    public int DeptId { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public decimal Credits { get; set; }
    public byte? AcademicYear { get; set; }
    public string? Description { get; set; }
    public bool IsDeleted { get; set; }

    public Department? Department { get; set; }
    public ICollection<CourseSection> CourseSections { get; set; } = new List<CourseSection>();
}

public class Room
{
    public int RoomId { get; set; }
    public int InstituteId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomType { get; set; } = "Classroom";
    public int Capacity { get; set; }

    public Institute? Institute { get; set; }
    public Laboratory? Laboratory { get; set; }
    public ICollection<CourseSection> CourseSections { get; set; } = new List<CourseSection>();
    public ICollection<Timetable> Timetables { get; set; } = new List<Timetable>();
    public ICollection<ExamSchedule> ExamSchedules { get; set; } = new List<ExamSchedule>();
    public ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
}

public class CourseSection
{
    public int SectionId { get; set; }
    public int CourseId { get; set; }
    public int TermId { get; set; }
    public int AcademicStaffId { get; set; }
    public int? RoomId { get; set; }
    public string SectionNumber { get; set; } = string.Empty;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int? Duration { get; set; }
    public string? Degree { get; set; }

    public Course? Course { get; set; }
    public AcademicTerm? AcademicTerm { get; set; }
    public AcademicStaff? AcademicStaff { get; set; }
    public Room? Room { get; set; }
    public ICollection<StudentEnrollment> Enrollments { get; set; } = new List<StudentEnrollment>();
    public ICollection<ExamResult> Exams { get; set; } = new List<ExamResult>();
    public ICollection<Timetable> Timetables { get; set; } = new List<Timetable>();
}

public class StudentEnrollment
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public int SectionId { get; set; }
    public DateOnly EnrollmentDate { get; set; }
    public string EnrollmentStatus { get; set; } = "Enrolled";

    public Student? Student { get; set; }
    public CourseSection? CourseSection { get; set; }
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}

public class Timetable
{
    public int TimetableId { get; set; }
    public int SectionId { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int? RoomId { get; set; }

    public CourseSection? CourseSection { get; set; }
    public Room? Room { get; set; }
}

public class ExamCommittee
{
    public int CommitteeId { get; set; }
    public int TermId { get; set; }
    public string CommitteeName { get; set; } = string.Empty;
    public int? HeadStaffId { get; set; }
    public string? Location { get; set; }
    public string? Notes { get; set; }

    public AcademicTerm? AcademicTerm { get; set; }
    public AcademicStaff? HeadStaff { get; set; }
    public ICollection<ExamResult> Exams { get; set; } = new List<ExamResult>();
}

public class ExamResult
{
    public int ExamId { get; set; }
    public string? ExamName { get; set; }
    public int SectionId { get; set; }
    public int? CommitteeId { get; set; }
    public DateOnly ExamDate { get; set; }
    public decimal MaxMark { get; set; }
    public string ExamType { get; set; } = "Final";
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public string? PublishedByUserId { get; set; }

    public CourseSection? CourseSection { get; set; }
    public ExamCommittee? Committee { get; set; }
    public ICollection<StudentResult> StudentResults { get; set; } = new List<StudentResult>();
    public ICollection<ExamSchedule> Schedules { get; set; } = new List<ExamSchedule>();
    public ICollection<GradeImportBatch> GradeImportBatches { get; set; } = new List<GradeImportBatch>();
}

public class ExamSchedule
{
    public int ScheduleId { get; set; }
    public int ExamId { get; set; }
    public int? RoomId { get; set; }
    public DateOnly ExamDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string? InvigilatorName { get; set; }

    public ExamResult? Exam { get; set; }
    public Room? Room { get; set; }
}

public class StudentResult
{
    public int ResultId { get; set; }
    public int ExamId { get; set; }
    public int StudentId { get; set; }
    public decimal PracticalMark { get; set; }
    public decimal TheoreticalMark { get; set; }
    public decimal Mark { get; set; }
    public string? Grade { get; set; }
    public string ResultStatus { get; set; } = "Pending";

    public ExamResult? Exam { get; set; }
    public Student? Student { get; set; }
}

public class Attendance
{
    public int AttendanceId { get; set; }
    public int EnrollmentId { get; set; }
    public DateOnly AttendanceDate { get; set; }
    public string AttendanceStatus { get; set; } = "Present";
    public string? Notes { get; set; }

    public StudentEnrollment? Enrollment { get; set; }
}

public class Training
{
    public int TrainingId { get; set; }
    public int StudentId { get; set; }
    public int DeptId { get; set; }
    public int? SupervisorId { get; set; }
    public string TrainingName { get; set; } = string.Empty;
    public string? TrainingProvider { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string TrainingStatus { get; set; } = "Planned";

    public Student? Student { get; set; }
    public Department? Department { get; set; }
    public AcademicStaff? Supervisor { get; set; }
}
