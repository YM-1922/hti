using InstituteManagement.Application.Interfaces;
using InstituteManagement.Infrastructure.Identity;
using InstituteManagement.Infrastructure.Persistence;
using InstituteManagement.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InstituteManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureLayer(
        this IServiceCollection services,
        IConfiguration configuration,
        string webRootPath)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=.\\SQLEXPRESS;Database=InstituteManagementDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";

        services.AddDbContextFactory<InstituteDbContext>(options =>
            options.UseSqlServer(connectionString, b =>
                b.MigrationsAssembly(typeof(InstituteDbContext).Assembly.FullName)));

        services.AddScoped(sp =>
            sp.GetRequiredService<IDbContextFactory<InstituteDbContext>>().CreateDbContext());

        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 6;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedAccount = false;
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        })
        .AddEntityFrameworkStores<InstituteDbContext>()
        .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.AccessDeniedPath = "/Account/AccessDenied";
            options.SlidingExpiration = true;
            options.ExpireTimeSpan = TimeSpan.FromHours(12);
        });

        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IAdminGovernanceService, AdminGovernanceService>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IAcademicService, AcademicService>();
        services.AddScoped<IFinanceService, FinanceService>();
        services.AddScoped<IExamControlService, ExamControlService>();
        services.AddScoped<ILibraryService, LibraryService>();
        services.AddScoped<ILaboratoryService, LaboratoryService>();
        services.AddScoped<ISecurityService, SecurityService>();
        services.AddScoped<ICampusOperationsService, CampusOperationsService>();
        services.AddSingleton<IExportService, ExportService>();
        services.AddSingleton<IFileStorageService>(new FileStorageService(webRootPath));
        services.AddScoped<IManagedFileService, ManagedFileService>();

        return services;
    }
}
