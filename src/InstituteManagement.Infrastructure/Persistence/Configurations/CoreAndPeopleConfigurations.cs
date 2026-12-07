using InstituteManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InstituteManagement.Infrastructure.Persistence.Configurations;

public class InstituteConfiguration : IEntityTypeConfiguration<Institute>
{
    public void Configure(EntityTypeBuilder<Institute> builder)
    {
        builder.ToTable("Institute");
        builder.HasKey(x => x.InstituteId);
        builder.Property(x => x.InstituteId).HasColumnName("Institute_ID");
        builder.Property(x => x.InstituteName).HasColumnName("Institute_Name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.InstituteNameEn).HasColumnName("Institute_Name_En").HasMaxLength(200);
        builder.Property(x => x.Address).HasMaxLength(250);
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Email).HasMaxLength(120);
        builder.Property(x => x.Website).HasMaxLength(200);
        builder.Property(x => x.LogoPath).HasColumnName("Logo_Path").HasMaxLength(500);
        builder.Property(x => x.CreatedAt).HasColumnName("Created_At");
        builder.Property(x => x.UpdatedAt).HasColumnName("Updated_At");
    }
}

public class AdministrationConfiguration : IEntityTypeConfiguration<Administration>
{
    public void Configure(EntityTypeBuilder<Administration> builder)
    {
        builder.ToTable("Administration");
        builder.HasKey(x => x.AdministrationId);
        builder.Property(x => x.AdministrationId).HasColumnName("Administration_ID");
        builder.Property(x => x.InstituteId).HasColumnName("Institute_ID");
        builder.Property(x => x.AdministrationName).HasColumnName("Administration_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.AdministrationCode).HasColumnName("Administration_Code").HasMaxLength(50);
        builder.Property(x => x.HeadName).HasColumnName("Head_Name").HasMaxLength(150);
        builder.Property(x => x.Location).HasMaxLength(150);
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Email).HasMaxLength(120);
        builder.Property(x => x.CreatedAt).HasColumnName("Created_At");
        builder.Property(x => x.UpdatedAt).HasColumnName("Updated_At");
        builder.HasOne(x => x.Institute).WithMany(x => x.Administrations).HasForeignKey(x => x.InstituteId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class BoardOfDirectorsConfiguration : IEntityTypeConfiguration<BoardOfDirectors>
{
    public void Configure(EntityTypeBuilder<BoardOfDirectors> builder)
    {
        builder.ToTable("Board_Of_Directors");
        builder.HasKey(x => x.BoardId);
        builder.Property(x => x.BoardId).HasColumnName("Board_ID");
        builder.Property(x => x.AdministrationId).HasColumnName("Administration_ID");
        builder.Property(x => x.BoardName).HasColumnName("Board_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.MeetingDate).HasColumnName("Meeting_Date");
        builder.Property(x => x.CreatedAt).HasColumnName("Created_At");
        builder.HasOne(x => x.Administration).WithMany(x => x.Boards).HasForeignKey(x => x.AdministrationId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class FinancialAffairsConfiguration : IEntityTypeConfiguration<FinancialAffairs>
{
    public void Configure(EntityTypeBuilder<FinancialAffairs> builder)
    {
        builder.ToTable("Financial_Affairs", t => t.HasCheckConstraint("CK_Financial_Budget", "[Budget] >= 0"));
        builder.HasKey(x => x.FinancialId);
        builder.Property(x => x.FinancialId).HasColumnName("Financial_ID");
        builder.Property(x => x.AdministrationId).HasColumnName("Administration_ID");
        builder.Property(x => x.DepartmentName).HasColumnName("Department_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Budget).HasPrecision(14, 2);
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Email).HasMaxLength(120);
        builder.HasOne(x => x.Administration).WithMany(x => x.FinancialAffairs).HasForeignKey(x => x.AdministrationId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AlumniAffairsConfiguration : IEntityTypeConfiguration<AlumniAffairs>
{
    public void Configure(EntityTypeBuilder<AlumniAffairs> builder)
    {
        builder.ToTable("Alumni_Affairs");
        builder.HasKey(x => x.AlumniId);
        builder.Property(x => x.AlumniId).HasColumnName("Alumni_ID");
        builder.Property(x => x.AdministrationId).HasColumnName("Administration_ID");
        builder.Property(x => x.DepartmentName).HasColumnName("Department_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Email).HasMaxLength(120);
        builder.HasOne(x => x.Administration).WithMany(x => x.AlumniAffairs).HasForeignKey(x => x.AdministrationId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ItDepartmentConfiguration : IEntityTypeConfiguration<ItDepartment>
{
    public void Configure(EntityTypeBuilder<ItDepartment> builder)
    {
        builder.ToTable("IT_Department");
        builder.HasKey(x => x.ItId);
        builder.Property(x => x.ItId).HasColumnName("IT_ID");
        builder.Property(x => x.AdministrationId).HasColumnName("Administration_ID");
        builder.Property(x => x.DepartmentName).HasColumnName("Department_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Email).HasMaxLength(120);
        builder.HasOne(x => x.Administration).WithMany(x => x.ItDepartments).HasForeignKey(x => x.AdministrationId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class GeneralAdministrationConfiguration : IEntityTypeConfiguration<GeneralAdministration>
{
    public void Configure(EntityTypeBuilder<GeneralAdministration> builder)
    {
        builder.ToTable("General_Administration");
        builder.HasKey(x => x.GeneralAdminId);
        builder.Property(x => x.GeneralAdminId).HasColumnName("General_Admin_ID");
        builder.Property(x => x.AdministrationId).HasColumnName("Administration_ID");
        builder.Property(x => x.DepartmentName).HasColumnName("Department_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Location).HasMaxLength(150);
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Email).HasMaxLength(120);
        builder.HasOne(x => x.Administration).WithMany(x => x.GeneralAdministrations).HasForeignKey(x => x.AdministrationId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Department");
        builder.HasKey(x => x.DeptId);
        builder.Property(x => x.DeptId).HasColumnName("Dept_ID");
        builder.Property(x => x.InstituteId).HasColumnName("Institute_ID");
        builder.Property(x => x.DeptCode).HasColumnName("Dept_Code").HasMaxLength(30);
        builder.Property(x => x.DeptName).HasColumnName("Dept_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.DeptNameEn).HasColumnName("Dept_Name_En").HasMaxLength(150);
        builder.Property(x => x.IsDeleted).HasColumnName("Is_Deleted");
        builder.Property(x => x.CreatedAt).HasColumnName("Created_At");
        builder.Property(x => x.UpdatedAt).HasColumnName("Updated_At");
        builder.HasIndex(x => new { x.InstituteId, x.DeptName }).IsUnique();
        builder.HasOne(x => x.Institute).WithMany(x => x.Departments).HasForeignKey(x => x.InstituteId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Student", t =>
        {
            t.HasCheckConstraint("CK_Student_Academic_Year", "[Academic_Year] IS NULL OR ([Academic_Year] BETWEEN 1 AND 4)");
            t.HasCheckConstraint("CK_Student_Status", "[Status] IN ('Active','Graduated','Suspended','Withdrawn')");
        });
        builder.HasKey(x => x.StudentId);
        builder.Property(x => x.StudentId).HasColumnName("Student_ID");
        builder.Property(x => x.DeptId).HasColumnName("Dept_ID");
        builder.Property(x => x.StudentCode).HasColumnName("Student_Code").HasMaxLength(30).IsRequired();
        builder.Property(x => x.NationalId).HasColumnName("National_ID").HasMaxLength(14);
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.BirthDate).HasColumnName("Birth_Date");
        builder.Property(x => x.Gender).HasMaxLength(10);
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Email).HasMaxLength(120);
        builder.Property(x => x.Address).HasMaxLength(300);
        builder.Property(x => x.AdmissionDate).HasColumnName("Admission_Date");
        builder.Property(x => x.AcademicYear).HasColumnName("Academic_Year");
        builder.Property(x => x.StudyStage).HasColumnName("Study_Stage").HasMaxLength(20);
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.Property(x => x.ProfilePicturePath).HasColumnName("Profile_Picture_Path").HasMaxLength(500);
        builder.Property(x => x.UserId).HasColumnName("User_Id").HasMaxLength(450);
        builder.Property(x => x.IsDeleted).HasColumnName("Is_Deleted");
        builder.Property(x => x.CreatedAt).HasColumnName("Created_At");
        builder.Property(x => x.UpdatedAt).HasColumnName("Updated_At");

        builder.HasIndex(x => x.StudentCode).IsUnique();
        builder.HasIndex(x => x.Email).IsUnique().HasFilter("[Email] IS NOT NULL");
        builder.HasIndex(x => x.NationalId).IsUnique().HasFilter("[National_ID] IS NOT NULL");
        builder.HasIndex(x => new { x.DeptId, x.Status }).HasDatabaseName("idx_student_dept_status");
        builder.HasIndex(x => x.AdmissionDate).HasDatabaseName("idx_student_admission_date");

        builder.HasOne(x => x.Department).WithMany(x => x.Students).HasForeignKey(x => x.DeptId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AcademicStaffConfiguration : IEntityTypeConfiguration<AcademicStaff>
{
    public void Configure(EntityTypeBuilder<AcademicStaff> builder)
    {
        builder.ToTable("Academic_Staff", t => t.HasCheckConstraint("CK_AcademicStaff_Salary", "[Salary] >= 0"));
        builder.HasKey(x => x.AcademicStaffId);
        builder.Property(x => x.AcademicStaffId).HasColumnName("Academic_Staff_ID");
        builder.Property(x => x.InstituteId).HasColumnName("Institute_ID");
        builder.Property(x => x.DeptId).HasColumnName("Dept_ID");
        builder.Property(x => x.AdministrationId).HasColumnName("Administration_ID");
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(120);
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Salary).HasPrecision(12, 2);
        builder.Property(x => x.HireDate).HasColumnName("Hire_Date");
        builder.Property(x => x.AcademicRank).HasColumnName("Academic_Rank").HasMaxLength(100);
        builder.Property(x => x.Specialization).HasMaxLength(150);
        builder.Property(x => x.UserId).HasColumnName("User_Id").HasMaxLength(450);
        builder.Property(x => x.IsDeleted).HasColumnName("Is_Deleted");
        builder.Property(x => x.CreatedAt).HasColumnName("Created_At");
        builder.Property(x => x.UpdatedAt).HasColumnName("Updated_At");

        builder.HasIndex(x => x.Email).IsUnique().HasFilter("[Email] IS NOT NULL");
        builder.HasIndex(x => x.DeptId).HasDatabaseName("idx_staff_department");

        builder.HasOne(x => x.Institute).WithMany(x => x.AcademicStaff).HasForeignKey(x => x.InstituteId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Department).WithMany(x => x.AcademicStaff).HasForeignKey(x => x.DeptId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Administration).WithMany(x => x.AcademicStaff).HasForeignKey(x => x.AdministrationId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class CleaningStaffConfiguration : IEntityTypeConfiguration<CleaningStaff>
{
    public void Configure(EntityTypeBuilder<CleaningStaff> builder)
    {
        builder.ToTable("Cleaning_Staff", t => t.HasCheckConstraint("CK_CleaningStaff_Salary", "[Salary] >= 0"));
        builder.HasKey(x => x.CleaningId);
        builder.Property(x => x.CleaningId).HasColumnName("Cleaning_ID");
        builder.Property(x => x.InstituteId).HasColumnName("Institute_ID");
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(120);
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Salary).HasPrecision(12, 2);
        builder.Property(x => x.HireDate).HasColumnName("Hire_Date");
        builder.Property(x => x.EmploymentStatus).HasColumnName("Employment_Status").HasMaxLength(20).IsRequired();
        builder.HasIndex(x => x.Email).IsUnique().HasFilter("[Email] IS NOT NULL");
        builder.HasOne(x => x.Institute).WithMany(x => x.CleaningStaff).HasForeignKey(x => x.InstituteId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class SecurityStaffConfiguration : IEntityTypeConfiguration<SecurityStaff>
{
    public void Configure(EntityTypeBuilder<SecurityStaff> builder)
    {
        builder.ToTable("Security_Staff", t => t.HasCheckConstraint("CK_SecurityStaff_Salary", "[Salary] >= 0"));
        builder.HasKey(x => x.SecurityId);
        builder.Property(x => x.SecurityId).HasColumnName("Security_ID");
        builder.Property(x => x.InstituteId).HasColumnName("Institute_ID");
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(120);
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Salary).HasPrecision(12, 2);
        builder.Property(x => x.HireDate).HasColumnName("Hire_Date");
        builder.Property(x => x.Shift).HasMaxLength(50);
        builder.Property(x => x.AssignedGate).HasColumnName("Assigned_Gate").HasMaxLength(100);
        builder.Property(x => x.EmploymentStatus).HasColumnName("Employment_Status").HasMaxLength(20).IsRequired();
        builder.HasIndex(x => x.Email).IsUnique().HasFilter("[Email] IS NOT NULL");
        builder.HasOne(x => x.Institute).WithMany(x => x.SecurityStaff).HasForeignKey(x => x.InstituteId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class DepartmentEmployeeConfiguration : IEntityTypeConfiguration<DepartmentEmployee>
{
    public void Configure(EntityTypeBuilder<DepartmentEmployee> builder)
    {
        builder.ToTable("Department_Employees");
        builder.HasKey(x => x.EmployeeId);
        builder.Property(x => x.EmployeeId).HasColumnName("Employee_ID");
        builder.Property(x => x.AdministrationId).HasColumnName("Administration_ID");
        builder.Property(x => x.FullName).HasColumnName("Full_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.JobTitle).HasColumnName("Job_Title").HasMaxLength(120).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Email).HasMaxLength(120);
        builder.Property(x => x.HireDate).HasColumnName("Hire_Date");
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.Property(x => x.UserId).HasColumnName("User_Id").HasMaxLength(450);
        builder.HasOne(x => x.Administration).WithMany(x => x.Employees).HasForeignKey(x => x.AdministrationId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class StudentGuardianConfiguration : IEntityTypeConfiguration<StudentGuardian>
{
    public void Configure(EntityTypeBuilder<StudentGuardian> builder)
    {
        builder.ToTable("Student_Guardians");
        builder.HasKey(x => x.GuardianId);
        builder.Property(x => x.GuardianId).HasColumnName("Guardian_ID");
        builder.Property(x => x.StudentId).HasColumnName("Student_ID");
        builder.Property(x => x.FullName).HasColumnName("Full_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Relationship).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(30).IsRequired();
        builder.Property(x => x.NationalId).HasColumnName("National_ID").HasMaxLength(14);
        builder.Property(x => x.Occupation).HasMaxLength(100);
        builder.Property(x => x.Address).HasMaxLength(250);
        builder.HasOne(x => x.Student).WithMany(x => x.Guardians).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class StudentTransferConfiguration : IEntityTypeConfiguration<StudentTransfer>
{
    public void Configure(EntityTypeBuilder<StudentTransfer> builder)
    {
        builder.ToTable("Student_Transfers");
        builder.HasKey(x => x.TransferId);
        builder.Property(x => x.TransferId).HasColumnName("Transfer_ID");
        builder.Property(x => x.StudentId).HasColumnName("Student_ID");
        builder.Property(x => x.FromDeptId).HasColumnName("From_Dept_ID");
        builder.Property(x => x.ToDeptId).HasColumnName("To_Dept_ID");
        builder.Property(x => x.ExternalInstitute).HasColumnName("External_Institute").HasMaxLength(200);
        builder.Property(x => x.TransferType).HasColumnName("Transfer_Type").HasMaxLength(30).IsRequired();
        builder.Property(x => x.TransferDate).HasColumnName("Transfer_Date");
        builder.Property(x => x.Reason).HasMaxLength(300);
        builder.Property(x => x.ApprovalStatus).HasColumnName("Approval_Status").HasMaxLength(20).IsRequired();
        builder.HasOne(x => x.Student).WithMany(x => x.Transfers).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class StudentDisciplinaryConfiguration : IEntityTypeConfiguration<StudentDisciplinaryRecord>
{
    public void Configure(EntityTypeBuilder<StudentDisciplinaryRecord> builder)
    {
        builder.ToTable("Student_Disciplinary_Records");
        builder.HasKey(x => x.RecordId);
        builder.Property(x => x.RecordId).HasColumnName("Record_ID");
        builder.Property(x => x.StudentId).HasColumnName("Student_ID");
        builder.Property(x => x.IncidentDate).HasColumnName("Incident_Date");
        builder.Property(x => x.ViolationType).HasColumnName("Violation_Type").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Penalty).HasMaxLength(200);
        builder.Property(x => x.Notes).HasMaxLength(500);
        builder.HasOne(x => x.Student).WithMany(x => x.DisciplinaryRecords).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
    }
}
