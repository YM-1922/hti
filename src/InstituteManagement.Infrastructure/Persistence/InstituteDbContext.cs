using InstituteManagement.Domain.Entities;
using InstituteManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace InstituteManagement.Infrastructure.Persistence;

public class InstituteDbContext : IdentityDbContext<ApplicationUser>
{
    public InstituteDbContext(DbContextOptions<InstituteDbContext> options) : base(options)
    {
    }

    // 1. Institute & Administration
    public DbSet<Institute> Institutes => Set<Institute>();
    public DbSet<Administration> Administrations => Set<Administration>();
    public DbSet<BoardOfDirectors> BoardsOfDirectors => Set<BoardOfDirectors>();
    public DbSet<FinancialAffairs> FinancialAffairs => Set<FinancialAffairs>();
    public DbSet<AlumniAffairs> AlumniAffairs => Set<AlumniAffairs>();
    public DbSet<ItDepartment> ItDepartments => Set<ItDepartment>();
    public DbSet<GeneralAdministration> GeneralAdministrations => Set<GeneralAdministration>();

    // 2. Academic Departments, Students & Staff
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<AcademicStaff> AcademicStaff => Set<AcademicStaff>();
    public DbSet<CleaningStaff> CleaningStaff => Set<CleaningStaff>();
    public DbSet<SecurityStaff> SecurityStaff => Set<SecurityStaff>();
    public DbSet<DepartmentEmployee> DepartmentEmployees => Set<DepartmentEmployee>();
    public DbSet<StudentGuardian> StudentGuardians => Set<StudentGuardian>();
    public DbSet<StudentTransfer> StudentTransfers => Set<StudentTransfer>();
    public DbSet<StudentDisciplinaryRecord> StudentDisciplinaryRecords => Set<StudentDisciplinaryRecord>();

    // 3. Academic Calendar, Courses & Enrollment
    public DbSet<AcademicTerm> AcademicTerms => Set<AcademicTerm>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<CourseSection> CourseSections => Set<CourseSection>();
    public DbSet<StudentEnrollment> StudentEnrollments => Set<StudentEnrollment>();
    public DbSet<Timetable> Timetables => Set<Timetable>();
    public DbSet<Training> Trainings => Set<Training>();

    // 4. Exams, Results & Attendance
    public DbSet<ExamCommittee> ExamCommittees => Set<ExamCommittee>();
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();
    public DbSet<ExamSchedule> ExamSchedules => Set<ExamSchedule>();
    public DbSet<StudentResult> StudentResults => Set<StudentResult>();
    public DbSet<Attendance> Attendances => Set<Attendance>();

    // 5. Financial Affairs & Documents
    public DbSet<StudentFee> StudentFees => Set<StudentFee>();
    public DbSet<StudentPayment> StudentPayments => Set<StudentPayment>();
    public DbSet<StudentDocument> StudentDocuments => Set<StudentDocument>();
    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();
    public DbSet<InstituteExpense> InstituteExpenses => Set<InstituteExpense>();
    public DbSet<GradeImportBatch> GradeImportBatches => Set<GradeImportBatch>();
    public DbSet<GradeImportBatchRow> GradeImportBatchRows => Set<GradeImportBatchRow>();

    // 6. Library & Borrowing
    public DbSet<Library> Libraries => Set<Library>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BookCopy> BookCopies => Set<BookCopy>();
    public DbSet<StudentBorrowing> StudentBorrowings => Set<StudentBorrowing>();

    // 7. Laboratories & Equipment
    public DbSet<Laboratory> Laboratories => Set<Laboratory>();
    public DbSet<Equipment> Equipment => Set<Equipment>();

    // 8. Cafeteria & Products
    public DbSet<Cafeteria> Cafeterias => Set<Cafeteria>();
    public DbSet<Product> Products => Set<Product>();

    // 9. Administrative Departments, Governance & Audit
    public DbSet<PublicAnnouncement> PublicAnnouncements => Set<PublicAnnouncement>();
    public DbSet<MarketingCampaign> MarketingCampaigns => Set<MarketingCampaign>();
    public DbSet<YouthActivity> YouthActivities => Set<YouthActivity>();
    public DbSet<ActivityRegistration> ActivityRegistrations => Set<ActivityRegistration>();
    public DbSet<SecurityIncident> SecurityIncidents => Set<SecurityIncident>();
    public DbSet<VisitorLog> VisitorLogs => Set<VisitorLog>();
    public DbSet<MaintenanceRequest> MaintenanceRequests => Set<MaintenanceRequest>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<ItAsset> ItAssets => Set<ItAsset>();
    public DbSet<SystemNotification> SystemNotifications => Set<SystemNotification>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();
    public DbSet<PublicFacultyProfile> PublicFacultyProfiles => Set<PublicFacultyProfile>();
    public DbSet<PublicContactMessage> PublicContactMessages => Set<PublicContactMessage>();
    public DbSet<ManagedFile> ManagedFiles => Set<ManagedFile>();
    public DbSet<ManagedFileVersion> ManagedFileVersions => Set<ManagedFileVersion>();
    public DbSet<OtherRevenueCategory> OtherRevenueCategories => Set<OtherRevenueCategory>();
    public DbSet<OtherRevenueTransaction> OtherRevenueTransactions => Set<OtherRevenueTransaction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(InstituteDbContext).Assembly);
    }
}
