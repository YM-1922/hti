namespace InstituteManagement.Application.DTOs;

public class DepartmentDto
{
    public int DeptId { get; set; }
    public int InstituteId { get; set; }
    public string? DeptCode { get; set; }
    public string DeptName { get; set; } = string.Empty;
    public string? DeptNameEn { get; set; }
    public string? Description { get; set; }
    public int StudentCount { get; set; }
    public int CourseCount { get; set; }
    public int StaffCount { get; set; }
}

public class CourseDto
{
    public int CourseId { get; set; }
    public int DeptId { get; set; }
    public string DeptName { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public decimal Credits { get; set; }
    public byte? AcademicYear { get; set; }
    public string? Description { get; set; }
}

public class AcademicTermDto
{
    public int TermId { get; set; }
    public int InstituteId { get; set; }
    public string AcademicYearLabel { get; set; } = string.Empty;
    public string SemesterName { get; set; } = "First";
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsCurrent { get; set; }
}

public class RoomDto
{
    public int RoomId { get; set; }
    public int InstituteId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomType { get; set; } = "Classroom";
    public int Capacity { get; set; }
}

public class AcademicStaffDto
{
    public int AcademicStaffId { get; set; }
    public int InstituteId { get; set; }
    public int DeptId { get; set; }
    public string DeptName { get; set; } = string.Empty;
    public int? AdministrationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public decimal Salary { get; set; }
    public DateOnly? HireDate { get; set; }
    public string? AcademicRank { get; set; }
    public string? Specialization { get; set; }
}

public class CourseSectionDto
{
    public int SectionId { get; set; }
    public int CourseId { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public int TermId { get; set; }
    public string TermLabel { get; set; } = string.Empty;
    public int AcademicStaffId { get; set; }
    public string StaffName { get; set; } = string.Empty;
    public int? RoomId { get; set; }
    public string? RoomNumber { get; set; }
    public string SectionNumber { get; set; } = string.Empty;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int? Duration { get; set; }
    public string? Degree { get; set; }
    public int EnrolledCount { get; set; }
}

public class EnrollmentDto
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public int SectionId { get; set; }
    public string SectionDisplay { get; set; } = string.Empty;
    public DateOnly EnrollmentDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string EnrollmentStatus { get; set; } = "Enrolled";
}

public class AttendanceRecordDto
{
    public int AttendanceId { get; set; }
    public int EnrollmentId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public DateOnly AttendanceDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string AttendanceStatus { get; set; } = "Present";
    public string? Notes { get; set; }
}

public class TimetableDto
{
    public int TimetableId { get; set; }
    public int SectionId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public string DayOfWeek { get; set; } = "Saturday";
    public TimeOnly StartTime { get; set; } = new(9, 0);
    public TimeOnly EndTime { get; set; } = new(11, 0);
    public int? RoomId { get; set; }
    public string? RoomNumber { get; set; }
}

public class TrainingDto
{
    public int TrainingId { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int DeptId { get; set; }
    public string DeptName { get; set; } = string.Empty;
    public int? SupervisorId { get; set; }
    public string? SupervisorName { get; set; }
    public string TrainingName { get; set; } = string.Empty;
    public string? TrainingProvider { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string TrainingStatus { get; set; } = "Planned";
}
