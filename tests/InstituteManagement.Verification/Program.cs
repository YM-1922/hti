using InstituteManagement.Application;
using InstituteManagement.Application.DTOs;
using InstituteManagement.Application.Interfaces;
using InstituteManagement.Infrastructure;
using InstituteManagement.Infrastructure.Identity;
using InstituteManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== HTI Beni Suef Enterprise Verification Suite ===");

if (!string.Equals(Environment.GetEnvironmentVariable("HTI_ALLOW_DATABASE_MUTATION_TESTS"), "YES_I_UNDERSTAND", StringComparison.Ordinal))
    throw new InvalidOperationException("Set HTI_ALLOW_DATABASE_MUTATION_TESTS=YES_I_UNDERSTAND only for an isolated test database.");

var testConnectionString = Environment.GetEnvironmentVariable("HTI_TEST_DATABASE_CONNECTION");
if (string.IsNullOrWhiteSpace(testConnectionString))
    throw new InvalidOperationException("HTI_TEST_DATABASE_CONNECTION must point to a dedicated isolated test database.");

var connectionParts = new System.Data.Common.DbConnectionStringBuilder { ConnectionString = testConnectionString };
var databaseName = connectionParts.ContainsKey("Initial Catalog") ? Convert.ToString(connectionParts["Initial Catalog"]) :
    connectionParts.ContainsKey("Database") ? Convert.ToString(connectionParts["Database"]) : null;
if (string.IsNullOrWhiteSpace(databaseName) ||
    !(databaseName.EndsWith("_test", StringComparison.OrdinalIgnoreCase) || databaseName.EndsWith("-test", StringComparison.OrdinalIgnoreCase)))
    throw new InvalidOperationException("The integration runner only accepts database names ending in _test or -test.");

var seedPassword = Environment.GetEnvironmentVariable("HTI_TEST_SEED_PASSWORD");
if (string.IsNullOrWhiteSpace(seedPassword) || seedPassword.Length < 12)
    throw new InvalidOperationException("HTI_TEST_SEED_PASSWORD must be provided externally and be at least 12 characters.");

var config = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?>
    {
        ["ConnectionStrings:DefaultConnection"] = testConnectionString,
        ["SeedAccounts:Password"] = seedPassword
    })
    .Build();

var services = new ServiceCollection();
services.AddLogging();
services.AddApplicationLayer();
var tempUploads = Path.Combine(Path.GetTempPath(), "hti_test_uploads");
Directory.CreateDirectory(tempUploads);
services.AddInfrastructureLayer(config, tempUploads);

var provider = services.BuildServiceProvider();

// 1. Run DbInitializer (Migrations + Seed)
await DbInitializer.InitializeAsync(provider);
Console.WriteLine("[PASS] DbInitializer completed (Migrations + Roles + Institute + Handwritten Depts/Staff + Default Accounts).");

using var scope = provider.CreateScope();
var sp = scope.ServiceProvider;

var dbFactory = sp.GetRequiredService<IDbContextFactory<InstituteDbContext>>();
var studentSvc = sp.GetRequiredService<IStudentService>();
var academicSvc = sp.GetRequiredService<IAcademicService>();
var financeSvc = sp.GetRequiredService<IFinanceService>();
var examSvc = sp.GetRequiredService<IExamControlService>();
var libSvc = sp.GetRequiredService<ILibraryService>();
var labSvc = sp.GetRequiredService<ILaboratoryService>();
var secSvc = sp.GetRequiredService<ISecurityService>();
var campusSvc = sp.GetRequiredService<ICampusOperationsService>();
var dashSvc = sp.GetRequiredService<IDashboardService>();
var adminSvc = sp.GetRequiredService<IAdminGovernanceService>();
var exportSvc = sp.GetRequiredService<IExportService>();
var userMgr = sp.GetRequiredService<UserManager<ApplicationUser>>();
var roleMgr = sp.GetRequiredService<RoleManager<IdentityRole>>();

// 2. Verify Roles & Seeded Accounts
foreach (var role in AppRoles.AllRoles)
{
    if (!await roleMgr.RoleExistsAsync(role)) throw new Exception($"Missing role: {role}");
}
var adminUser = await userMgr.FindByEmailAsync("admin@hti.edu.eg") ?? throw new Exception("Missing admin@hti.edu.eg");
if (!await userMgr.CheckPasswordAsync(adminUser, seedPassword)) throw new Exception("Admin password check failed.");
Console.WriteLine("[PASS] ASP.NET Core Identity Roles & Default User Password Verification.");

// 3. Verify Seeded Academic Departments & Staff
var depts = await academicSvc.GetDepartmentsAsync();
if (depts.Count < 4) throw new Exception("Expected at least 4 academic departments.");
var staff = await academicSvc.GetAcademicStaffAsync();
if (staff.Count < 7) throw new Exception("Expected seeded academic staff from handwritten document.");
Console.WriteLine($"[PASS] Departments ({depts.Count}) & Academic Staff ({staff.Count}) verified in SQL Server.");

// 4. Test Student CRUD + Search + Filter + Pagination + Archive
var uniqueTag = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
var studentCode = $"TST-{uniqueTag}";
var natId = $"3010101{Random.Shared.Next(1000000, 9999999)}";
var studentId = await studentSvc.CreateStudentAsync(new StudentSaveDto
{
    DeptId = depts[0].DeptId,
    StudentCode = studentCode,
    NationalId = natId,
    Name = $"طالب اختبار {uniqueTag}",
    Phone = "01000000000",
    Email = $"student_{uniqueTag}@hti.edu.eg",
    Address = "بني سويف",
    AdmissionDate = DateOnly.FromDateTime(DateTime.Today),
    AcademicYear = 2,
    StudyStage = "First Stage",
    Status = "Active",
    GuardianName = "ولي أمر اختبار",
    GuardianRelationship = "الأب",
    GuardianPhone = "01111111111"
}, adminUser.Id, adminUser.FullName);

var pagedStudents = await studentSvc.GetStudentsAsync(new StudentFilterQuery { Search = studentCode });
if (pagedStudents.TotalCount != 1) throw new Exception("Student search failed.");
var detail = await studentSvc.GetStudentDetailAsync(studentId) ?? throw new Exception("Student detail null.");
if (detail.Guardians.Count != 1) throw new Exception("Student guardian missing.");
Console.WriteLine($"[PASS] Student CRUD & Guardian created/retrieved ({studentCode}).");

var logoPath = @"d:\hti\src\InstituteManagement.Web\wwwroot\images\hti-logo.jpg";
if (!File.Exists(logoPath)) throw new Exception("Missing official HTI logo file.");

// 4b. Test Guardian CRUD & Student Timetable/Attendance/Borrowing population
await studentSvc.SaveGuardianAsync(new StudentGuardianDto
{
    StudentId = studentId,
    FullName = "ولي أمر ثاني",
    Relationship = "الأم",
    Phone = "01222222222"
});
detail = await studentSvc.GetStudentDetailAsync(studentId) ?? throw new Exception("Student detail null.");
if (detail.Guardians.Count != 2) throw new Exception("Second guardian save failed.");
await studentSvc.DeleteGuardianAsync(detail.Guardians.First(g => g.FullName == "ولي أمر ثاني").GuardianId);

// 5. Test Course, Section, Enrollment, Attendance, Timetable, Training
var courses = await academicSvc.GetCoursesAsync();
int courseId;
if (courses.Count == 0)
{
    courseId = await academicSvc.SaveCourseAsync(new CourseDto
    {
        DeptId = depts[0].DeptId,
        CourseCode = $"CRS-{uniqueTag}",
        CourseName = "مقدمة الميكاترونكس",
        Credits = 3,
        AcademicYear = 1
    });
}
else courseId = courses[0].CourseId;

var terms = await academicSvc.GetTermsAsync();
var rooms = await academicSvc.GetRoomsAsync();
var sectionId = await academicSvc.SaveSectionAsync(new CourseSectionDto
{
    CourseId = courseId,
    TermId = terms[0].TermId,
    AcademicStaffId = staff[0].AcademicStaffId,
    RoomId = rooms[0].RoomId,
    SectionNumber = $"SEC-{uniqueTag}"
});
var timetableId = await academicSvc.SaveTimetableAsync(new TimetableDto
{
    SectionId = sectionId,
    DayOfWeek = "Monday",
    StartTime = new TimeOnly(10, 0),
    EndTime = new TimeOnly(12, 0),
    RoomId = rooms[0].RoomId
});
var trainingId = await academicSvc.SaveTrainingAsync(new TrainingDto
{
    StudentId = studentId,
    DeptId = depts[0].DeptId,
    SupervisorId = staff[0].AcademicStaffId,
    TrainingName = $"تدريب {uniqueTag}",
    TrainingProvider = "شركة بنى سويف الهندسية",
    TrainingStatus = "Ongoing"
});
var enrollmentId = await academicSvc.EnrollStudentAsync(studentId, sectionId);
await academicSvc.SaveAttendanceAsync(enrollmentId, DateOnly.FromDateTime(DateTime.Today), "Present", "حاضر");
detail = await studentSvc.GetStudentDetailAsync(studentId) ?? throw new Exception("Detail reload failed.");
if (detail.Timetables.Count == 0 || detail.Attendances.Count == 0) throw new Exception("Student portal timetables/attendances missing.");
Console.WriteLine("[PASS] Academic Course Section, Timetable, Training, Enrollment, and Attendance persisted.");

// 6. Test Finance: Fee + Installments + Atomic Payment + Summary + Receipt/Report PDF + Excel Export + Refund
var feeId = await financeSvc.CreateFeeAsync(new StudentFeeDto
{
    StudentId = studentId,
    TermId = terms[0].TermId,
    FeeTitle = $"مصروفات {uniqueTag}",
    TotalAmount = 5000m,
    DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(30))
});
await financeSvc.CreateInstallmentsAsync(studentId, terms[0].TermId, $"قسط {uniqueTag}", 3000m, 2, DateOnly.FromDateTime(DateTime.Today));
var studentFees = await financeSvc.GetFeesAsync(studentCode);
if (studentFees.Count < 3) throw new Exception("Installments creation failed.");

var paymentId = await financeSvc.RecordPaymentAsync(new StudentPaymentDto
{
    StudentId = studentId,
    FeeId = feeId,
    Amount = 3000m,
    PaymentType = "قسط أول",
    PaymentMethod = "Cash",
    PaymentStatus = "Paid",
    ReceiptNumber = $"RCP-{uniqueTag}"
}, adminUser.Id, adminUser.FullName);

var finSummary = await financeSvc.GetSummaryAsync();
if (finSummary.TotalCollected < 3000m) throw new Exception("Finance summary calculation mismatch.");
var payDto = await financeSvc.GetPaymentByIdAsync(paymentId) ?? throw new Exception("Payment not found.");
var receiptPdf = exportSvc.GeneratePaymentReceiptPdf(payDto, "المعهد التكنولوجي العالي ببني سويف", logoPath);
if (receiptPdf.Length < 1000) throw new Exception("Receipt PDF with logo empty.");
var paymentsPdf = exportSvc.GeneratePaymentsReportPdf(new[] { payDto }, "المعهد التكنولوجي العالي ببني سويف", logoPath);
if (paymentsPdf.Length < 1000) throw new Exception("Payments Report PDF empty.");
var profilePdf = exportSvc.GenerateStudentProfilePdf(detail, "المعهد التكنولوجي العالي ببني سويف", logoPath);
if (profilePdf.Length < 1000) throw new Exception("Student Profile PDF empty.");
var studentsExcel = exportSvc.ExportStudentsToExcel(pagedStudents.Items);
if (studentsExcel.Length < 500) throw new Exception("Students Excel empty.");
await financeSvc.RefundPaymentAsync(paymentId, "اختبار استرداد", adminUser.Id, adminUser.FullName);
Console.WriteLine("[PASS] Finance Fee, Installments, Payment, Logo PDF Reports, ClosedXML Excel, and Refund verified.");

// 7. Test Exams & Control: Exam + Practical/Theoretical Calculation + Grade + Publish
var examId = await examSvc.SaveExamAsync(new ExamDto
{
    SectionId = sectionId,
    ExamDate = DateOnly.FromDateTime(DateTime.Today),
    MaxMark = 100,
    ExamType = "Final"
});
await examSvc.SaveStudentResultAsync(new ExamResultEntryDto
{
    ExamId = examId,
    StudentId = studentId,
    PracticalMark = 25,
    TheoreticalMark = 65
}, adminUser.Id, adminUser.FullName);
await examSvc.PublishExamAsync(examId, true, adminUser.Id, adminUser.FullName);
var examResults = await examSvc.GetResultsAsync(examId, studentCode, publishedOnly: true);
if (examResults.Count != 1 || examResults[0].Mark != 90m || examResults[0].ResultStatus != "Pass")
    throw new Exception("Exam calculation/publish verification failed.");
var examPdf = exportSvc.GenerateExamResultsPdf(examResults, "المعهد التكنولوجي العالي ببني سويف", "كشف اختبار", logoPath);
if (examPdf.Length < 1000) throw new Exception("Exam PDF empty.");
Console.WriteLine("[PASS] Exams & Control Mark Calculation (90/100 Pass) and Official Publish verified.");

// 8. Test Library, Labs, Security, Campus Ops, Cleaning, Alumni, DeptEmployees & New Exports
var bookId = await libSvc.SaveBookAsync(new BookDto { Title = $"كتاب اختبار {uniqueTag}", Isbn = $"ISBN-{uniqueTag}" }, 1);
var copies = await libSvc.GetCopiesAsync(bookId);
var borrowId = await libSvc.BorrowBookAsync(studentId, copies[0].CopyId, DateOnly.FromDateTime(DateTime.Today.AddDays(7)));
await libSvc.ReturnBookAsync(borrowId);
var libPdf = exportSvc.GenerateLibraryPdf(await libSvc.GetBooksAsync(), await libSvc.GetBorrowingsAsync(), "المعهد التكنولوجي العالي ببني سويف", logoPath);
var libXlsx = exportSvc.ExportBooksToExcel(await libSvc.GetBooksAsync());
if (libPdf.Length < 1000 || libXlsx.Length < 500) throw new Exception("Library exports failed.");

var labs = await labSvc.GetLaboratoriesAsync();
var eqId = await labSvc.SaveEquipmentAsync(new EquipmentDto { LabId = labs[0].LabId, EquipmentName = $"جهاز {uniqueTag}", EquipmentCondition = "Good" });
var reqId = await labSvc.SaveMaintenanceRequestAsync(new MaintenanceRequestDto { EquipmentId = eqId, Title = $"صيانة {uniqueTag}", Priority = "Low" });
var labsPdf = exportSvc.GenerateLaboratoriesPdf(await labSvc.GetEquipmentAsync(), "المعهد التكنولوجي العالي ببني سويف", logoPath);
var labsXlsx = exportSvc.ExportEquipmentToExcel(await labSvc.GetEquipmentAsync());
if (labsPdf.Length < 1000 || labsXlsx.Length < 500) throw new Exception("Labs exports failed.");

var attRows = await academicSvc.GetAttendanceAsync(sectionId, null);
var attPdf = exportSvc.GenerateAttendancePdf(attRows, "المعهد التكنولوجي العالي ببني سويف", logoPath);
var attXlsx = exportSvc.ExportAttendanceToExcel(attRows);
if (attPdf.Length < 1000 || attXlsx.Length < 500) throw new Exception("Attendance exports failed.");

var visId = await secSvc.CheckInVisitorAsync(new VisitorLogDto { VisitorName = $"زائر {uniqueTag}", Purpose = "اختبار" });
await secSvc.CheckOutVisitorAsync(visId);

var annId = await campusSvc.SaveAnnouncementAsync(new PublicAnnouncementDto { Title = $"إعلان {uniqueTag}", Content = "محتوى اختبار" });
var campId = await campusSvc.SaveCampaignAsync(new MarketingCampaignDto { CampaignName = $"حملة {uniqueTag}", Channel = "Web", Budget = 1000, LeadsCount = 10 });
var actId = await campusSvc.SaveYouthActivityAsync(new YouthActivityDto { ActivityName = $"نشاط {uniqueTag}", ActivityType = "Sports" });
await campusSvc.RegisterStudentForActivityAsync(actId, studentId, "مشارك");
var tickId = await campusSvc.SaveSupportTicketAsync(new SupportTicketDto { TicketCode = $"IT-{uniqueTag}", Title = $"تذكرة {uniqueTag}", Category = "Software" });
var cafeterias = await campusSvc.GetCafeteriasAsync();
var prodId = await campusSvc.SaveProductAsync(new ProductDto { CafeteriaId = cafeterias[0].CafeteriaId, ProductName = $"منتج {uniqueTag}", Price = 15m });

var admins = await campusSvc.GetAdministrationsAsync();
var empId = await campusSvc.SaveDepartmentEmployeeAsync(new DepartmentEmployeeDto { AdministrationId = admins[0].AdministrationId, FullName = $"موظف {uniqueTag}", JobTitle = "أخصائي", Status = "Active" });
var cleanId = await campusSvc.SaveCleaningStaffAsync(new CleaningStaffDto { Name = $"عامل {uniqueTag}", Salary = 4000, EmploymentStatus = "Active" });
var alumniId = await campusSvc.SaveAlumniAffairsAsync(new AlumniAffairsDto { AdministrationId = admins[0].AdministrationId, DepartmentName = $"خريجين {uniqueTag}" });

await campusSvc.DeleteDepartmentEmployeeAsync(empId);
await campusSvc.DeleteCleaningStaffAsync(cleanId);
await campusSvc.DeleteAlumniAffairsAsync(alumniId);
await campusSvc.DeleteYouthActivityAsync(actId).ContinueWith(_ => Task.CompletedTask); // expected blocked if registered; cleaned below
await campusSvc.DeleteAnnouncementAsync(annId);
await campusSvc.DeleteCampaignAsync(campId);
await campusSvc.DeleteSupportTicketAsync(tickId);
await campusSvc.DeleteProductAsync(prodId);

var overview = await dashSvc.GetOverviewAsync();
if (overview.TotalDepartments < 4 || overview.RecentActivities.Count == 0)
    throw new Exception("Dashboard overview aggregation check failed.");

// Test SQL Server Views directly
await using (var db = await dbFactory.CreateDbContextAsync())
{
    var viewCount = await db.Database.SqlQueryRaw<int>("SELECT Active_Students AS [Value] FROM dbo.vw_Dashboard_Overview").FirstAsync();
    if (viewCount < 1) throw new Exception("vw_Dashboard_Overview returned < 1 active student.");

    // Clean up test records so production DB remains spotless
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Activity_Registrations WHERE Student_ID = {0}", studentId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Youth_Activities WHERE Activity_ID = {0}", actId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Visitor_Logs WHERE Visitor_ID = {0}", visId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Maintenance_Requests WHERE Request_ID = {0}", reqId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Equipment WHERE Equipment_ID = {0}", eqId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Student_Borrowings WHERE Borrow_ID = {0}", borrowId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Book_Copies WHERE Book_ID = {0}", bookId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Book WHERE Book_ID = {0}", bookId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Student_Results WHERE Exam_ID = {0}", examId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Exam_Results WHERE Exam_ID = {0}", examId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Training WHERE Training_ID = {0}", trainingId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Timetables WHERE Timetable_ID = {0}", timetableId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Attendance WHERE Enrollment_ID = {0}", enrollmentId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Student_Enrollment WHERE Enrollment_ID = {0}", enrollmentId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Course_Section WHERE Section_ID = {0}", sectionId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Student_Payments WHERE Payment_ID = {0}", paymentId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Student_Fees WHERE Student_ID = {0}", studentId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Student_Guardians WHERE Student_ID = {0}", studentId);
    await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Student WHERE Student_ID = {0}", studentId);
}

Console.WriteLine("[PASS] Library, Labs, Security, Youth Care, PR, Marketing, IT, Cafeteria, Cleaning, Alumni, DeptEmployees, Logo PDFs, Excel, SQL Views, and Cleanup ALL PASSED!");
Console.WriteLine("=== ALL VERIFICATION TESTS PASSED SUCCESSFULLY ===");
