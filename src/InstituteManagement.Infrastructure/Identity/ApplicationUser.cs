using Microsoft.AspNetCore.Identity;

namespace InstituteManagement.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? DepartmentScope { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public static class AppRoles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Dean = "Dean";
    public const string DepartmentManager = "DepartmentManager";
    public const string Employee = "Employee";
    public const string AcademicStaff = "AcademicStaff";
    public const string Student = "Student";

    public static readonly string[] AllRoles =
    {
        SuperAdmin,
        Dean,
        DepartmentManager,
        Employee,
        AcademicStaff,
        Student
    };
}
