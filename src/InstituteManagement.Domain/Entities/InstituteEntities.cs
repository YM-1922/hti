namespace InstituteManagement.Domain.Entities;

public class Institute
{
    public int InstituteId { get; set; }
    public string InstituteName { get; set; } = string.Empty;
    public string? InstituteNameEn { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? LogoPath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Administration> Administrations { get; set; } = new List<Administration>();
    public ICollection<Department> Departments { get; set; } = new List<Department>();
    public ICollection<AcademicStaff> AcademicStaff { get; set; } = new List<AcademicStaff>();
    public ICollection<CleaningStaff> CleaningStaff { get; set; } = new List<CleaningStaff>();
    public ICollection<SecurityStaff> SecurityStaff { get; set; } = new List<SecurityStaff>();
    public ICollection<AcademicTerm> AcademicTerms { get; set; } = new List<AcademicTerm>();
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
    public ICollection<Library> Libraries { get; set; } = new List<Library>();
    public ICollection<Cafeteria> Cafeterias { get; set; } = new List<Cafeteria>();
}

public class Administration
{
    public int AdministrationId { get; set; }
    public int InstituteId { get; set; }
    public string AdministrationName { get; set; } = string.Empty;
    public string? AdministrationCode { get; set; }
    public string? HeadName { get; set; }
    public string? Location { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Institute? Institute { get; set; }
    public ICollection<BoardOfDirectors> Boards { get; set; } = new List<BoardOfDirectors>();
    public ICollection<FinancialAffairs> FinancialAffairs { get; set; } = new List<FinancialAffairs>();
    public ICollection<AlumniAffairs> AlumniAffairs { get; set; } = new List<AlumniAffairs>();
    public ICollection<ItDepartment> ItDepartments { get; set; } = new List<ItDepartment>();
    public ICollection<GeneralAdministration> GeneralAdministrations { get; set; } = new List<GeneralAdministration>();
    public ICollection<AcademicStaff> AcademicStaff { get; set; } = new List<AcademicStaff>();
    public ICollection<DepartmentEmployee> Employees { get; set; } = new List<DepartmentEmployee>();
}

public class BoardOfDirectors
{
    public int BoardId { get; set; }
    public int AdministrationId { get; set; }
    public string BoardName { get; set; } = string.Empty;
    public DateOnly? MeetingDate { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Administration? Administration { get; set; }
}

public class FinancialAffairs
{
    public int FinancialId { get; set; }
    public int AdministrationId { get; set; }
    public string DepartmentName { get; set; } = "Financial Affairs";
    public decimal Budget { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }

    public Administration? Administration { get; set; }
    public ICollection<StudentPayment> StudentPayments { get; set; } = new List<StudentPayment>();
}

public class AlumniAffairs
{
    public int AlumniId { get; set; }
    public int AdministrationId { get; set; }
    public string DepartmentName { get; set; } = "Alumni Affairs";
    public string? Phone { get; set; }
    public string? Email { get; set; }

    public Administration? Administration { get; set; }
}

public class ItDepartment
{
    public int ItId { get; set; }
    public int AdministrationId { get; set; }
    public string DepartmentName { get; set; } = "IT Department";
    public string? Phone { get; set; }
    public string? Email { get; set; }

    public Administration? Administration { get; set; }
    public ICollection<ItAsset> Assets { get; set; } = new List<ItAsset>();
}

public class GeneralAdministration
{
    public int GeneralAdminId { get; set; }
    public int AdministrationId { get; set; }
    public string DepartmentName { get; set; } = "General Administration";
    public string? Location { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }

    public Administration? Administration { get; set; }
}

public class Department
{
    public int DeptId { get; set; }
    public int InstituteId { get; set; }
    public string? DeptCode { get; set; }
    public string DeptName { get; set; } = string.Empty;
    public string? DeptNameEn { get; set; }
    public string? Description { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Institute? Institute { get; set; }
    public ICollection<Student> Students { get; set; } = new List<Student>();
    public ICollection<AcademicStaff> AcademicStaff { get; set; } = new List<AcademicStaff>();
    public ICollection<Course> Courses { get; set; } = new List<Course>();
    public ICollection<Laboratory> Laboratories { get; set; } = new List<Laboratory>();
    public ICollection<Training> Trainings { get; set; } = new List<Training>();
}
