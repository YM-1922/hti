namespace InstituteManagement.Domain.Entities;

public class Student
{
    public int StudentId { get; set; }
    public int DeptId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string? NationalId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly? BirthDate { get; set; }
    public string? Gender { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public DateOnly AdmissionDate { get; set; }
    public byte? AcademicYear { get; set; }
    public string? StudyStage { get; set; }
    public string Status { get; set; } = "Active";
    public string? ProfilePicturePath { get; set; }
    public string? UserId { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Department? Department { get; set; }
    public ICollection<StudentEnrollment> Enrollments { get; set; } = new List<StudentEnrollment>();
    public ICollection<StudentResult> Results { get; set; } = new List<StudentResult>();
    public ICollection<StudentPayment> Payments { get; set; } = new List<StudentPayment>();
    public ICollection<StudentFee> Fees { get; set; } = new List<StudentFee>();
    public ICollection<StudentDocument> Documents { get; set; } = new List<StudentDocument>();
    public ICollection<StudentBorrowing> Borrowings { get; set; } = new List<StudentBorrowing>();
    public ICollection<Training> Trainings { get; set; } = new List<Training>();
    public ICollection<StudentGuardian> Guardians { get; set; } = new List<StudentGuardian>();
    public ICollection<StudentTransfer> Transfers { get; set; } = new List<StudentTransfer>();
    public ICollection<StudentDisciplinaryRecord> DisciplinaryRecords { get; set; } = new List<StudentDisciplinaryRecord>();
    public ICollection<ActivityRegistration> ActivityRegistrations { get; set; } = new List<ActivityRegistration>();
}

public class AcademicStaff
{
    public int AcademicStaffId { get; set; }
    public int InstituteId { get; set; }
    public int DeptId { get; set; }
    public int? AdministrationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public decimal Salary { get; set; }
    public DateOnly? HireDate { get; set; }
    public string? AcademicRank { get; set; }
    public string? Specialization { get; set; }
    public string? UserId { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Institute? Institute { get; set; }
    public Department? Department { get; set; }
    public Administration? Administration { get; set; }
    public ICollection<CourseSection> CourseSections { get; set; } = new List<CourseSection>();
    public ICollection<Training> SupervisedTrainings { get; set; } = new List<Training>();
    public ICollection<ExamCommittee> HeadedCommittees { get; set; } = new List<ExamCommittee>();
}

public class CleaningStaff
{
    public int CleaningId { get; set; }
    public int InstituteId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public decimal Salary { get; set; }
    public DateOnly? HireDate { get; set; }
    public string EmploymentStatus { get; set; } = "Active";

    public Institute? Institute { get; set; }
}

public class SecurityStaff
{
    public int SecurityId { get; set; }
    public int InstituteId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public decimal Salary { get; set; }
    public DateOnly? HireDate { get; set; }
    public string? Shift { get; set; }
    public string? AssignedGate { get; set; }
    public string EmploymentStatus { get; set; } = "Active";

    public Institute? Institute { get; set; }
    public ICollection<SecurityIncident> Incidents { get; set; } = new List<SecurityIncident>();
    public ICollection<VisitorLog> RecordedVisitors { get; set; } = new List<VisitorLog>();
}

public class DepartmentEmployee
{
    public int EmployeeId { get; set; }
    public int AdministrationId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public DateOnly? HireDate { get; set; }
    public string Status { get; set; } = "Active";
    public string? UserId { get; set; }

    public Administration? Administration { get; set; }
}

public class StudentGuardian
{
    public int GuardianId { get; set; }
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Relationship { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? NationalId { get; set; }
    public string? Occupation { get; set; }
    public string? Address { get; set; }

    public Student? Student { get; set; }
}

public class StudentTransfer
{
    public int TransferId { get; set; }
    public int StudentId { get; set; }
    public int? FromDeptId { get; set; }
    public int? ToDeptId { get; set; }
    public string? ExternalInstitute { get; set; }
    public string TransferType { get; set; } = "Internal";
    public DateOnly TransferDate { get; set; }
    public string? Reason { get; set; }
    public string ApprovalStatus { get; set; } = "Pending";

    public Student? Student { get; set; }
}

public class StudentDisciplinaryRecord
{
    public int RecordId { get; set; }
    public int StudentId { get; set; }
    public DateOnly IncidentDate { get; set; }
    public string ViolationType { get; set; } = string.Empty;
    public string? Penalty { get; set; }
    public string? Notes { get; set; }

    public Student? Student { get; set; }
}
