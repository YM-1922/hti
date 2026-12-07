using InstituteManagement.Application;
using InstituteManagement.Application.DTOs;
using InstituteManagement.Application.Interfaces;
using InstituteManagement.Infrastructure;
using InstituteManagement.Infrastructure.Identity;
using InstituteManagement.Infrastructure.Persistence;
using InstituteManagement.Web.Components;
using InstituteManagement.Web.Hubs;
using InstituteManagement.Web.Security;
using InstituteManagement.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseStaticWebAssets();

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

builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, AppUserClaimsPrincipalFactory>();
builder.Services.AddSingleton<IAuthorizationHandler, DepartmentScopeHandler>();
builder.Services.AddScoped<AppUiState>();
builder.Services.AddScoped<ToastService>();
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

// Ensure uploads directory exists and initialize database + seed data
Directory.CreateDirectory(Path.Combine(app.Environment.WebRootPath ?? Path.Combine(app.Environment.ContentRootPath, "wwwroot"), "uploads"));
await DbInitializer.InitializeAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// Authentication HTTP Endpoints (required for cookie issuance outside SignalR circuits)
app.MapPost("/auth/login", async (
    HttpContext http,
    SignInManager<ApplicationUser> signInManager,
    UserManager<ApplicationUser> userManager,
    IAdminGovernanceService adminService) =>
{
    var form = await http.Request.ReadFormAsync();
    var email = form["email"].ToString().Trim();
    var password = form["password"].ToString();
    var rememberMe = form["rememberMe"].ToString() == "true" || form["rememberMe"].ToString() == "on";
    var returnUrl = form["returnUrl"].ToString();

    var user = await userManager.FindByEmailAsync(email) ?? await userManager.FindByNameAsync(email);
    if (user is null || !user.IsActive)
        return Results.Redirect("/Account/Login?error=invalid");

    var result = await signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: false);
    if (!result.Succeeded)
        return Results.Redirect("/Account/Login?error=invalid");

    await adminService.LogAuditAsync(user.Id, user.FullName, "Login", "Auth", user.Id, "Successful login");

    if (!string.IsNullOrWhiteSpace(returnUrl) && Uri.IsWellFormedUriString(returnUrl, UriKind.Relative))
        return Results.Redirect(returnUrl);

    return Results.Redirect("/");
}).DisableAntiforgery();

app.MapPost("/auth/logout", async (
    HttpContext http,
    SignInManager<ApplicationUser> signInManager,
    IAdminGovernanceService adminService) =>
{
    var name = http.User.Identity?.Name;
    await signInManager.SignOutAsync();
    await adminService.LogAuditAsync(null, name, "Logout", "Auth", null, "User logged out");
    return Results.Redirect("/Account/Login");
}).DisableAntiforgery();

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
    DateOnly? toDate) =>
{
    var data = await financeService.GetPaymentsAsync(new PagedQuery { Search = search, Page = 1, PageSize = 5000 }, status, fromDate, toDate);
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
    DateOnly? toDate) =>
{
    var data = await financeService.GetPaymentsAsync(new PagedQuery { Search = search, Page = 1, PageSize = 5000 }, status, fromDate, toDate);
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
    IAcademicService academicService,
    IExportService exportService,
    int? sectionId,
    DateOnly? date) =>
{
    var rows = await academicService.GetAttendanceAsync(sectionId, date);
    var bytes = exportService.ExportAttendanceToExcel(rows);
    return Results.File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        $"HTI_Attendance_{DateTime.Now:yyyyMMdd}.xlsx");
}).RequireAuthorization(AppPolicies.AcademicStaffAccess);

app.MapGet("/api/export/attendance/pdf", async (
    IAcademicService academicService,
    IExportService exportService,
    IAdminGovernanceService adminService,
    IWebHostEnvironment env,
    int? sectionId,
    DateOnly? date) =>
{
    var rows = await academicService.GetAttendanceAsync(sectionId, date);
    var logo = await ResolveLogoPathAsync(adminService, env);
    var bytes = exportService.GenerateAttendancePdf(rows, "المعهد التكنولوجي العالي ببني سويف", logo);
    return Results.File(bytes, "application/pdf", $"HTI_Attendance_{DateTime.Now:yyyyMMdd}.pdf");
}).RequireAuthorization(AppPolicies.AcademicStaffAccess);

app.MapStaticAssets();
app.MapHub<NotificationHub>("/hubs/notifications");
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
