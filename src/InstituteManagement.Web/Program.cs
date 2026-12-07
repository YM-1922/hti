using InstituteManagement.Application;
using InstituteManagement.Application.DTOs;
using InstituteManagement.Application.Interfaces;
using InstituteManagement.Infrastructure;
using InstituteManagement.Infrastructure.Identity;
using InstituteManagement.Infrastructure.Persistence;
using InstituteManagement.Infrastructure.Services;
using InstituteManagement.Web.Components;
using InstituteManagement.Web.Hubs;
using InstituteManagement.Web.Security;
using InstituteManagement.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseStaticWebAssets();

var dataProtectionKeysPath = builder.Configuration["DataProtection:KeysPath"];
if (string.IsNullOrWhiteSpace(dataProtectionKeysPath))
{
    dataProtectionKeysPath = builder.Environment.IsProduction()
        ? Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "private", "keys"))
        : Path.Combine(builder.Environment.ContentRootPath, "App_Data", "DataProtection-Keys");
}
Directory.CreateDirectory(dataProtectionKeysPath);
builder.Services.AddDataProtection()
    .SetApplicationName("HTI.InstituteManagement")
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath));

if (builder.Environment.IsProduction() && string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("DefaultConnection")))
    throw new InvalidOperationException("Production database configuration is required via ConnectionStrings__DefaultConnection.");

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/hti-system-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddApplicationLayer();
var webRootPath = builder.Environment.WebRootPath ?? Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
builder.Services.AddInfrastructureLayer(builder.Configuration, webRootPath);
var privateFilesPath = builder.Configuration["FileStorage:RootPath"]
    ?? Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "private", "files"));
builder.Services.AddSingleton<IPrivateFileStorageService>(_ => new PrivateFileStorageService(privateFilesPath, webRootPath));

builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, AppUserClaimsPrincipalFactory>();
builder.Services.AddSingleton<IAuthorizationHandler, DepartmentScopeHandler>();
builder.Services.AddScoped<AppUiState>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<PublicSiteService>();
builder.Services.AddSingleton<INotificationBroadcaster, SignalRNotificationBroadcaster>();
builder.Services.AddSignalR();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AppPolicies.SuperAdminOnly, p => p.RequireRole(AppRoles.SuperAdmin));
    options.AddPolicy(AppPolicies.LeadershipAccess, p => p.RequireRole(AppRoles.SuperAdmin, AppRoles.Dean));
    options.AddPolicy(AppPolicies.StudentAffairsAccess, p => p.AddRequirements(
        new DepartmentScopeRequirement(new[] { "StudentAffairs" }, AppRoles.DepartmentManager, AppRoles.Employee)));
    options.AddPolicy(AppPolicies.FinancialAffairsAccess, p => p.AddRequirements(
        new DepartmentScopeRequirement(new[] { "FinancialAffairs" }, AppRoles.DepartmentManager, AppRoles.Employee)));
    options.AddPolicy(AppPolicies.AcademicAffairsAccess, p => p.AddRequirements(
        new DepartmentScopeRequirement(new[] { "AcademicAffairs", "AcademicStaff" }, AppRoles.DepartmentManager, AppRoles.Employee, AppRoles.AcademicStaff)));
    options.AddPolicy(AppPolicies.ExamsControlAccess, p => p.AddRequirements(
        new DepartmentScopeRequirement(new[] { "ExamsControl" }, AppRoles.DepartmentManager, AppRoles.Employee)));
    options.AddPolicy(AppPolicies.AcademicStaffAccess, p => p.AddRequirements(
        new DepartmentScopeRequirement(new[] { "AcademicStaff", "AcademicAffairs" }, AppRoles.AcademicStaff, AppRoles.DepartmentManager)));
    options.AddPolicy(AppPolicies.PublicRelationsAccess, p => p.AddRequirements(
        new DepartmentScopeRequirement(new[] { "PublicRelations" }, AppRoles.DepartmentManager, AppRoles.Employee)));
    options.AddPolicy(AppPolicies.MarketingAccess, p => p.AddRequirements(
        new DepartmentScopeRequirement(new[] { "Marketing" }, AppRoles.DepartmentManager, AppRoles.Employee)));
    options.AddPolicy(AppPolicies.YouthCareAccess, p => p.AddRequirements(
        new DepartmentScopeRequirement(new[] { "YouthCare" }, AppRoles.DepartmentManager, AppRoles.Employee)));
    options.AddPolicy(AppPolicies.SecurityAccess, p => p.AddRequirements(
        new DepartmentScopeRequirement(new[] { "Security" }, AppRoles.DepartmentManager, AppRoles.Employee)));
    options.AddPolicy(AppPolicies.LibraryAccess, p => p.AddRequirements(
        new DepartmentScopeRequirement(new[] { "Library" }, AppRoles.DepartmentManager, AppRoles.Employee)));
    options.AddPolicy(AppPolicies.LaboratoriesAccess, p => p.AddRequirements(
        new DepartmentScopeRequirement(new[] { "Laboratories" }, AppRoles.DepartmentManager, AppRoles.Employee, AppRoles.AcademicStaff)));
    options.AddPolicy(AppPolicies.ItDepartmentAccess, p => p.AddRequirements(
        new DepartmentScopeRequirement(new[] { "IT" }, AppRoles.DepartmentManager, AppRoles.Employee)));
    options.AddPolicy(AppPolicies.CafeteriaAccess, p => p.AddRequirements(
        new DepartmentScopeRequirement(new[] { "Cafeteria" }, AppRoles.DepartmentManager, AppRoles.Employee)));
    options.AddPolicy(AppPolicies.StudentPortalAccess, p => p.RequireAuthenticatedUser());
});

var app = builder.Build();

// Ensure uploads directory exists and seed data. Migrations are automatic only in Development;
// production deployments apply reviewed migration scripts explicitly.
Directory.CreateDirectory(Path.Combine(app.Environment.WebRootPath ?? Path.Combine(app.Environment.ContentRootPath, "wwwroot"), "uploads"));
var applyMigrationsOnStartup = app.Environment.IsDevelopment() && builder.Configuration.GetValue("Database:ApplyMigrationsOnStartup", true);
if (app.Environment.IsDevelopment())
    await DbInitializer.InitializeAsync(app.Services, applyMigrationsOnStartup);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/uploads/students", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }

    await next();
});
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// Authentication HTTP Endpoints (required for cookie issuance outside SignalR circuits)
app.MapPost("/auth/login", async (
    HttpContext http,
    IAntiforgery antiforgery,
    SignInManager<ApplicationUser> signInManager,
    UserManager<ApplicationUser> userManager,
    IAdminGovernanceService adminService) =>
{
    try { await antiforgery.ValidateRequestAsync(http); }
    catch (AntiforgeryValidationException) { return Results.BadRequest(); }

    var form = await http.Request.ReadFormAsync();
    var email = form["email"].ToString().Trim();
    var password = form["password"].ToString();
    var rememberMe = form["rememberMe"].ToString() == "true" || form["rememberMe"].ToString() == "on";
    var returnUrl = form["returnUrl"].ToString();

    var user = await userManager.FindByEmailAsync(email) ?? await userManager.FindByNameAsync(email);
    if (user is null || !user.IsActive)
        return Results.Redirect("/Account/Login?error=invalid");

    if (!user.LockoutEnabled)
        await userManager.SetLockoutEnabledAsync(user, true);

    var result = await signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: true);
    if (!result.Succeeded)
        return Results.Redirect("/Account/Login?error=invalid");

    await adminService.LogAuditAsync(user.Id, user.FullName, "Login", "Auth", user.Id, "Successful login");

    if (LocalReturnUrlPolicy.IsLocal(returnUrl))
        return Results.LocalRedirect(returnUrl!);

    return Results.Redirect("/dashboard");
});

app.MapPost("/auth/logout", async (
    HttpContext http,
    IAntiforgery antiforgery,
    SignInManager<ApplicationUser> signInManager,
    IAdminGovernanceService adminService) =>
{
    try { await antiforgery.ValidateRequestAsync(http); }
    catch (AntiforgeryValidationException) { return Results.BadRequest(); }

    var name = http.User.Identity?.Name;
    await signInManager.SignOutAsync();
    await adminService.LogAuditAsync(null, name, "Logout", "Auth", null, "User logged out");
    return Results.Redirect("/Account/Login");
}).RequireAuthorization();

app.MapGet("/api/exams/{examId:int}/grade-template.xlsx", (int examId, IExamControlService examService) =>
    Results.File(examService.CreateGradeImportTemplate(examId),
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        $"Exam_{examId}_Grades_Template.xlsx"))
    .RequireAuthorization(AppPolicies.ExamsControlAccess);

app.MapGet("/api/export/expenses/excel", async (
    IFinanceService financeService, IExportService exportService, string? search, int? categoryId, DateOnly? fromDate, DateOnly? toDate) =>
{
    var rows = await financeService.GetExpensesAsync(search, categoryId, fromDate, toDate);
    return Results.File(exportService.ExportExpensesToExcel(rows),
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        $"Institute_Expenses_{DateTime.Now:yyyyMMdd}.xlsx");
}).RequireAuthorization(AppPolicies.FinancialAffairsAccess);

app.MapGet("/api/exam-imports/{batchId:int}/excel", async (
    int batchId, IExamControlService examService, IExportService exportService) =>
{
    var rows = await examService.GetGradeImportBatchRowsAsync(batchId);
    return Results.File(exportService.ExportGradeImportBatchToExcel(rows),
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        $"Grade_Import_{batchId}_Report.xlsx");
}).RequireAuthorization(AppPolicies.ExamsControlAccess);

app.MapGet("/api/students/{studentId:int}/documents/{documentId:int}", async (
    int studentId, int documentId, HttpContext context, IAuthorizationService authorization,
    InstituteDbContext db, IWebHostEnvironment environment, IPrivateFileStorageService privateStorage) =>
{
    if (!await CanReadStudentRecordAsync(context.User, studentId, authorization, db))
        return Results.Forbid();

    var document = await db.StudentDocuments.AsNoTracking()
        .FirstOrDefaultAsync(d => d.DocumentId == documentId && d.StudentId == studentId);
    if (document is null || !privateStorage.TryResolveStudentPath(document.FilePath, "documents", environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), out var filePath))
        return Results.NotFound();

    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    return Results.File(filePath, "application/octet-stream", Path.GetFileName(document.FileName ?? filePath));
}).RequireAuthorization();

app.MapGet("/api/students/{studentId:int}/photo", async (
    int studentId, HttpContext context, IAuthorizationService authorization,
    InstituteDbContext db, IWebHostEnvironment environment, IPrivateFileStorageService privateStorage) =>
{
    if (!await CanReadStudentRecordAsync(context.User, studentId, authorization, db))
        return Results.Forbid();

    var photoPath = await db.Students.AsNoTracking()
        .Where(s => s.StudentId == studentId && !s.IsDeleted)
        .Select(s => s.ProfilePicturePath).FirstOrDefaultAsync();
    if (!privateStorage.TryResolveStudentPath(photoPath, "photos", environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), out var filePath))
        return Results.NotFound();

    var contentType = Path.GetExtension(filePath).ToLowerInvariant() switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        ".webp" => "image/webp",
        _ => null
    };
    if (contentType is null) return Results.NotFound();

    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["Content-Security-Policy"] = "default-src 'none'; sandbox";
    return Results.File(filePath, contentType);
}).RequireAuthorization();

// Export & PDF Report Endpoints
static async Task<string?> ResolveLogoPathAsync(IAdminGovernanceService adminService, IWebHostEnvironment env)
{
    var rel = await adminService.GetInstituteLogoPathAsync();
    var trimmed = (rel ?? "/images/hti-logo.jpg").TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
    var full = Path.Combine(env.WebRootPath, trimmed);
    if (File.Exists(full)) return full;
    var fallback = Path.Combine(env.WebRootPath, "images", "hti-logo.jpg");
    return File.Exists(fallback) ? fallback : null;
}

static async Task<bool> CanReadStudentRecordAsync(
    System.Security.Claims.ClaimsPrincipal user, int studentId,
    IAuthorizationService authorization, InstituteDbContext db)
{
    if (user.IsInRole(AppRoles.Student))
    {
        var userId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        return !string.IsNullOrWhiteSpace(userId) && await db.Students.AsNoTracking()
            .AnyAsync(s => s.StudentId == studentId && s.UserId == userId && !s.IsDeleted);
    }

    return (await authorization.AuthorizeAsync(user, AppPolicies.StudentAffairsAccess)).Succeeded;
}

app.MapGet("/api/managed-files/{id:guid}", async (
    Guid id, HttpContext context, IAuthorizationService authorization, IManagedFileService fileService) =>
{
    var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrWhiteSpace(userId)) return Results.Unauthorized();
    var isAdmin = (await authorization.AuthorizeAsync(context.User, AppPolicies.SuperAdminOnly)).Succeeded;
    ManagedFileDownload? file;
    try { file = await fileService.GetForDownloadAsync(id, userId, isAdmin); }
    catch (UnauthorizedAccessException) { return Results.Forbid(); }
    if (file is null) return Results.NotFound();
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    if (file.InlinePreview) context.Response.Headers["Content-Security-Policy"] = "default-src 'none'; sandbox";
    return Results.File(file.AbsolutePath, file.ContentType, file.InlinePreview ? null : file.DisplayName, enableRangeProcessing: true);
}).RequireAuthorization();

app.MapGet("/api/export/financial-report/csv", async (
    IFinanceService financeService, DateOnly? fromDate, DateOnly? toDate, int? departmentId, byte? academicYear) =>
{
    var report = await financeService.GetFinancialReportAsync(new FinancialReportRequest
    {
        FromDate = fromDate, ToDate = toDate, DepartmentId = departmentId, AcademicYear = academicYear
    });
    static string Cell(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
    var rows = new List<string>
    {
        string.Join(',', new[] { Cell("البند"), Cell("إيراد"), Cell("مصروف") }),
        string.Join(',', new[] { Cell("تحصيل الطلاب"), report.StudentRevenue.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), "0.00" }),
        string.Join(',', new[] { Cell("إيرادات أخرى"), report.OtherRevenue.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), "0.00" }),
        string.Join(',', new[] { Cell("الاستردادات"), "0.00", report.RefundedStudentPayments.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) }),
        string.Join(',', new[] { Cell("المصروفات"), "0.00", report.Expenses.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) }),
        string.Join(',', new[] { Cell("صافي الرصيد"), report.NetBalance.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), "" }),
        string.Join(',', new[] { Cell("رسوم طلاب مستحقة حالياً"), report.OutstandingStudentFees.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), "" })
    };
    rows.AddRange(report.ByCategory.Select(line => string.Join(',', new[] { Cell(line.Category), line.Revenue.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), line.Expense.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) })));
    var csv = "\uFEFF" + string.Join("\r\n", rows);
    return Results.File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv; charset=utf-8", $"financial-report-{DateTime.UtcNow:yyyyMMdd}.csv");
}).RequireAuthorization(AppPolicies.FinancialAffairsAccess);

app.MapGet("/api/export/students/excel", async (
    IStudentService studentService,
    IExportService exportService,
    string? search,
    int? deptId) =>
{
    var data = await studentService.GetStudentsAsync(new StudentFilterQuery
    {
        Search = search,
        DeptId = deptId,
        Page = 1,
        PageSize = 5000
    });
    var bytes = exportService.ExportStudentsToExcel(data.Items);
    return Results.File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        $"HTI_Students_{DateTime.Now:yyyyMMdd}.xlsx");
}).RequireAuthorization(AppPolicies.StudentAffairsAccess);

app.MapGet("/api/export/students/pdf", async (
    IStudentService studentService,
    IExportService exportService,
    IAdminGovernanceService adminService,
    IWebHostEnvironment env,
    string? search,
    int? deptId) =>
{
    var data = await studentService.GetStudentsAsync(new StudentFilterQuery
    {
        Search = search,
        DeptId = deptId,
        Page = 1,
        PageSize = 5000
    });
    var logo = await ResolveLogoPathAsync(adminService, env);
    var bytes = exportService.GenerateStudentsPdf(data.Items, "المعهد التكنولوجي العالي ببني سويف", logo);
    return Results.File(bytes, "application/pdf", $"HTI_Students_{DateTime.Now:yyyyMMdd}.pdf");
}).RequireAuthorization(AppPolicies.StudentAffairsAccess);

app.MapGet("/api/export/students/{id:int}/pdf", async (
    int id,
    IStudentService studentService,
    IExportService exportService,
    IAdminGovernanceService adminService,
    IWebHostEnvironment env) =>
{
    var student = await studentService.GetStudentDetailAsync(id);
    if (student is null) return Results.NotFound();
    var logo = await ResolveLogoPathAsync(adminService, env);
    var bytes = exportService.GenerateStudentProfilePdf(student, "المعهد التكنولوجي العالي ببني سويف", logo);
    return Results.File(bytes, "application/pdf", $"Student_{student.StudentCode}.pdf");
}).RequireAuthorization(AppPolicies.StudentAffairsAccess);

app.MapGet("/api/export/payments/excel", async (
    IFinanceService financeService,
    IExportService exportService,
    string? search,
    string? status,
    DateOnly? fromDate,
    DateOnly? toDate,
    int? departmentId,
    byte? academicYear,
    string? paymentMethod,
    string? paymentType) =>
{
    var data = await financeService.GetPaymentsAsync(new PagedQuery { Search = search, Page = 1, PageSize = 5000 }, status, fromDate, toDate,
        departmentId: departmentId, academicYear: academicYear, paymentMethod: paymentMethod, paymentType: paymentType);
    var bytes = exportService.ExportPaymentsToExcel(data.Items);
    return Results.File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        $"HTI_Payments_{DateTime.Now:yyyyMMdd}.xlsx");
}).RequireAuthorization(AppPolicies.FinancialAffairsAccess);

app.MapGet("/api/export/payments/pdf", async (
    IFinanceService financeService,
    IExportService exportService,
    IAdminGovernanceService adminService,
    IWebHostEnvironment env,
    string? search,
    string? status,
    DateOnly? fromDate,
    DateOnly? toDate,
    int? departmentId,
    byte? academicYear,
    string? paymentMethod,
    string? paymentType) =>
{
    var data = await financeService.GetPaymentsAsync(new PagedQuery { Search = search, Page = 1, PageSize = 5000 }, status, fromDate, toDate,
        departmentId: departmentId, academicYear: academicYear, paymentMethod: paymentMethod, paymentType: paymentType);
    var logo = await ResolveLogoPathAsync(adminService, env);
    var bytes = exportService.GeneratePaymentsReportPdf(data.Items, "المعهد التكنولوجي العالي ببني سويف", logo);
    return Results.File(bytes, "application/pdf", $"HTI_Payments_{DateTime.Now:yyyyMMdd}.pdf");
}).RequireAuthorization(AppPolicies.FinancialAffairsAccess);

app.MapGet("/api/export/payments/{id:int}/receipt", async (
    int id,
    IFinanceService financeService,
    IExportService exportService,
    IAdminGovernanceService adminService,
    IWebHostEnvironment env) =>
{
    var payment = await financeService.GetPaymentByIdAsync(id);
    if (payment is null) return Results.NotFound();
    var logo = await ResolveLogoPathAsync(adminService, env);
    var bytes = exportService.GeneratePaymentReceiptPdf(payment, "المعهد التكنولوجي العالي ببني سويف", logo);
    return Results.File(bytes, "application/pdf", $"Receipt_{payment.ReceiptNumber ?? id.ToString()}.pdf");
}).RequireAuthorization(AppPolicies.FinancialAffairsAccess);

app.MapGet("/api/export/results/excel", async (
    IExamControlService examService,
    IExportService exportService,
    int? examId) =>
{
    var data = await examService.GetResultsAsync(examId);
    var bytes = exportService.ExportExamResultsToExcel(data);
    return Results.File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        $"HTI_Results_{DateTime.Now:yyyyMMdd}.xlsx");
}).RequireAuthorization(AppPolicies.ExamsControlAccess);

app.MapGet("/api/export/results/pdf", async (
    IExamControlService examService,
    IExportService exportService,
    IAdminGovernanceService adminService,
    IWebHostEnvironment env,
    int? examId) =>
{
    var data = await examService.GetResultsAsync(examId);
    var logo = await ResolveLogoPathAsync(adminService, env);
    var bytes = exportService.GenerateExamResultsPdf(data, "المعهد التكنولوجي العالي ببني سويف", "كشف نتائج الامتحانات الرسمي", logo);
    return Results.File(bytes, "application/pdf", $"HTI_Results_{DateTime.Now:yyyyMMdd}.pdf");
}).RequireAuthorization(AppPolicies.ExamsControlAccess);

app.MapGet("/api/export/library/excel", async (
    ILibraryService libraryService,
    IExportService exportService,
    string? search) =>
{
    var books = await libraryService.GetBooksAsync(search);
    var bytes = exportService.ExportBooksToExcel(books);
    return Results.File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        $"HTI_Library_{DateTime.Now:yyyyMMdd}.xlsx");
}).RequireAuthorization(AppPolicies.LibraryAccess);

app.MapGet("/api/export/library/pdf", async (
    ILibraryService libraryService,
    IExportService exportService,
    IAdminGovernanceService adminService,
    IWebHostEnvironment env,
    string? search) =>
{
    var books = await libraryService.GetBooksAsync(search);
    var borrowings = await libraryService.GetBorrowingsAsync();
    var logo = await ResolveLogoPathAsync(adminService, env);
    var bytes = exportService.GenerateLibraryPdf(books, borrowings, "المعهد التكنولوجي العالي ببني سويف", logo);
    return Results.File(bytes, "application/pdf", $"HTI_Library_{DateTime.Now:yyyyMMdd}.pdf");
}).RequireAuthorization(AppPolicies.LibraryAccess);

app.MapGet("/api/export/labs/excel", async (
    ILaboratoryService labService,
    IExportService exportService,
    int? labId) =>
{
    var eq = await labService.GetEquipmentAsync(labId);
    var bytes = exportService.ExportEquipmentToExcel(eq);
    return Results.File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        $"HTI_Labs_{DateTime.Now:yyyyMMdd}.xlsx");
}).RequireAuthorization(AppPolicies.LaboratoriesAccess);

app.MapGet("/api/export/labs/pdf", async (
    ILaboratoryService labService,
    IExportService exportService,
    IAdminGovernanceService adminService,
    IWebHostEnvironment env,
    int? labId) =>
{
    var eq = await labService.GetEquipmentAsync(labId);
    var logo = await ResolveLogoPathAsync(adminService, env);
    var bytes = exportService.GenerateLaboratoriesPdf(eq, "المعهد التكنولوجي العالي ببني سويف", logo);
    return Results.File(bytes, "application/pdf", $"HTI_Labs_{DateTime.Now:yyyyMMdd}.pdf");
}).RequireAuthorization(AppPolicies.LaboratoriesAccess);

app.MapGet("/api/export/attendance/excel", async (
    HttpContext http,
    IAcademicService academicService,
    IExportService exportService,
    int? sectionId,
    DateOnly? date) =>
{
    var isRestrictedFaculty = http.User.IsInRole(AppRoles.AcademicStaff) && !http.User.IsInRole(AppRoles.SuperAdmin) && !http.User.IsInRole(AppRoles.Dean);
    var rows = isRestrictedFaculty
        ? await academicService.GetAttendanceForStaffAsync(http.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException(), sectionId, date)
        : await academicService.GetAttendanceAsync(sectionId, date);
    var bytes = exportService.ExportAttendanceToExcel(rows);
    return Results.File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        $"HTI_Attendance_{DateTime.Now:yyyyMMdd}.xlsx");
}).RequireAuthorization(AppPolicies.AcademicStaffAccess);

app.MapGet("/api/export/attendance/pdf", async (
    HttpContext http,
    IAcademicService academicService,
    IExportService exportService,
    IAdminGovernanceService adminService,
    IWebHostEnvironment env,
    int? sectionId,
    DateOnly? date) =>
{
    var isRestrictedFaculty = http.User.IsInRole(AppRoles.AcademicStaff) && !http.User.IsInRole(AppRoles.SuperAdmin) && !http.User.IsInRole(AppRoles.Dean);
    var rows = isRestrictedFaculty
        ? await academicService.GetAttendanceForStaffAsync(http.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException(), sectionId, date)
        : await academicService.GetAttendanceAsync(sectionId, date);
    var logo = await ResolveLogoPathAsync(adminService, env);
    var bytes = exportService.GenerateAttendancePdf(rows, "المعهد التكنولوجي العالي ببني سويف", logo);
    return Results.File(bytes, "application/pdf", $"HTI_Attendance_{DateTime.Now:yyyyMMdd}.pdf");
}).RequireAuthorization(AppPolicies.AcademicStaffAccess);

app.MapStaticAssets();
app.MapHub<NotificationHub>("/hubs/notifications");
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
