using InstituteManagement.Domain.Entities;
using InstituteManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InstituteManagement.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider, bool applyMigrations = true)
    {
        using var scope = serviceProvider.CreateScope();
        var dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<InstituteDbContext>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        await using var db = await dbFactory.CreateDbContextAsync();
        if (applyMigrations)
            await db.Database.MigrateAsync();

        // 1. Ensure Roles
        foreach (var role in AppRoles.AllRoles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var phaseTwoMigrationApplied = (await db.Database.GetAppliedMigrationsAsync())
            .Any(migrationId => migrationId.EndsWith("_Phase2ExpensesExamNamesAndGradeImportHistory", StringComparison.Ordinal));
        if (phaseTwoMigrationApplied)
        {
            var defaultExpenseCategories = new[] { "رواتب ومكافآت", "صيانة", "مشتريات", "كهرباء ومياه", "أدوات ومستلزمات", "خدمات إدارية", "مصروفات تشغيلية", "أخرى" };
            var existingCategoryNames = await db.ExpenseCategories.Select(c => c.Name).ToListAsync();
            foreach (var categoryName in defaultExpenseCategories.Where(name => !existingCategoryNames.Contains(name, StringComparer.OrdinalIgnoreCase)))
                db.ExpenseCategories.Add(new ExpenseCategory { Name = categoryName });
            if (db.ChangeTracker.HasChanges()) await db.SaveChangesAsync();
        }

        // 2. Ensure Institute Record & Official Logo
        var institute = await db.Institutes.OrderBy(i => i.InstituteId).FirstOrDefaultAsync();
        if (institute is null)
        {
            institute = new Institute
            {
                InstituteName = "المعهد التكنولوجي العالي ببني سويف",
                InstituteNameEn = "Higher Technological Institute - Beni Suef",
                Address = "بني سويف - مصر",
                Email = "info@hti-bs.edu.eg",
                Phone = "082-0000000",
                Website = "https://hti-bs.edu.eg",
                LogoPath = "/images/hti-logo.jpg"
            };
            db.Institutes.Add(institute);
            await db.SaveChangesAsync();
        }
        else if (string.IsNullOrWhiteSpace(institute.LogoPath))
        {
            institute.LogoPath = "/images/hti-logo.jpg";
            institute.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }

        // 3. Ensure Academic Departments (from Handwritten Document: ميكا، طاقة، برمجة، شبكات)
        if (!await db.Departments.AnyAsync())
        {
            db.Departments.AddRange(
                new Department { InstituteId = institute.InstituteId, DeptCode = "MECH", DeptName = "الميكاترونكس (ميكا)", DeptNameEn = "Mechatronics", Description = "قسم تكنولوجيا الميكاترونكس والأتمتة الصناعية" },
                new Department { InstituteId = institute.InstituteId, DeptCode = "ENER", DeptName = "تكنولوجيا الطاقة (طاقة)", DeptNameEn = "Energy Technology", Description = "قسم تكنولوجيا الطاقة والطاقة المتجددة" },
                new Department { InstituteId = institute.InstituteId, DeptCode = "PROG", DeptName = "البرمجة (برمجة)", DeptNameEn = "Programming", Description = "قسم تكنولوجيا البرمجة وتطوير البرمجيات" },
                new Department { InstituteId = institute.InstituteId, DeptCode = "NETW", DeptName = "الشبكات (شبكات)", DeptNameEn = "Networks", Description = "قسم تكنولوجيا الشبكات وأمن المعلومات" }
            );
            await db.SaveChangesAsync();
        }

        // 4. Ensure Administrations & Leadership (from Handwritten Document + Schema)
        if (!await db.Administrations.AnyAsync())
        {
            var admins = new List<Administration>
            {
                new() { InstituteId = institute.InstituteId, AdministrationCode = "DEAN", AdministrationName = "مكتب عميد المعهد", HeadName = "العميد شامل", Location = "المبنى الإداري - الدور الأول" },
                new() { InstituteId = institute.InstituteId, AdministrationCode = "SEC_GEN", AdministrationName = "الأمين العام والإدارة العامة", HeadName = "أحمد رجائي", Location = "المبنى الإداري" },
                new() { InstituteId = institute.InstituteId, AdministrationCode = "STUDENT_AFFAIRS", AdministrationName = "إدارة شئون الطلبة", HeadName = "أستاذ إبراهيم علي", Location = "الدور الأرضي" },
                new() { InstituteId = institute.InstituteId, AdministrationCode = "FINANCE", AdministrationName = "الشئون المالية", HeadName = "أحمد عثمان", Location = "الدور الأول" },
                new() { InstituteId = institute.InstituteId, AdministrationCode = "CONTROL", AdministrationName = "الكنترول والامتحانات", HeadName = "د. محمد غالب", Location = "مبنى الكنترول" },
                new() { InstituteId = institute.InstituteId, AdministrationCode = "PR", AdministrationName = "العلاقات العامة", HeadName = "ياسر رجائي", Location = "المبنى الإداري" },
                new() { InstituteId = institute.InstituteId, AdministrationCode = "MARKETING", AdministrationName = "التسويق (Marketing)", HeadName = "عبد الفتاح رجائي", Location = "المبنى الإداري" },
                new() { InstituteId = institute.InstituteId, AdministrationCode = "YOUTH_CARE", AdministrationName = "رعاية الشباب", HeadName = "محمد جابر", Location = "مبنى الأنشطة الطلابية" },
                new() { InstituteId = institute.InstituteId, AdministrationCode = "IT", AdministrationName = "إدارة تكنولوجيا المعلومات (IT)", HeadName = "إدارة النظم", Location = "معمل الحاسب المركزي" },
                new() { InstituteId = institute.InstituteId, AdministrationCode = "SECURITY", AdministrationName = "الأمن والسلامة", HeadName = "مشرف الأمن", Location = "البوابة الرئيسية" },
                new() { InstituteId = institute.InstituteId, AdministrationCode = "LIBRARY", AdministrationName = "المكتبة المركزية", HeadName = "أمين المكتبة", Location = "الدور الثاني" }
            };
            db.Administrations.AddRange(admins);
            await db.SaveChangesAsync();

            var secGen = admins.First(a => a.AdministrationCode == "SEC_GEN");
            var finAdmin = admins.First(a => a.AdministrationCode == "FINANCE");
            var itAdmin = admins.First(a => a.AdministrationCode == "IT");

            db.GeneralAdministrations.Add(new GeneralAdministration { AdministrationId = secGen.AdministrationId, DepartmentName = "الإدارة العامة", Location = "المبنى الإداري" });
            db.FinancialAffairs.Add(new FinancialAffairs { AdministrationId = finAdmin.AdministrationId, DepartmentName = "الشئون المالية", Budget = 0m });
            db.ItDepartments.Add(new ItDepartment { AdministrationId = itAdmin.AdministrationId, DepartmentName = "إدارة تكنولوجيا المعلومات" });
            db.AlumniAffairs.Add(new AlumniAffairs { AdministrationId = secGen.AdministrationId, DepartmentName = "شئون الخريجين" });
            db.DepartmentEmployees.Add(new DepartmentEmployee { AdministrationId = secGen.AdministrationId, FullName = "شيماء رجائي", JobTitle = "مسئول إداري - الأمانة العامة", Status = "Active" });
            await db.SaveChangesAsync();
        }

        // 5. Ensure Academic Staff (from Handwritten Document)
        if (!await db.AcademicStaff.AnyAsync())
        {
            var mechDept = await db.Departments.OrderBy(d => d.DeptId).FirstAsync(d => d.DeptCode == "MECH");
            var enerDept = await db.Departments.OrderBy(d => d.DeptId).FirstAsync(d => d.DeptCode == "ENER");
            var controlAdmin = await db.Administrations.OrderBy(a => a.AdministrationId).FirstOrDefaultAsync(a => a.AdministrationCode == "CONTROL");

            db.AcademicStaff.AddRange(
                new AcademicStaff { InstituteId = institute.InstituteId, DeptId = enerDept.DeptId, AdministrationId = controlAdmin?.AdministrationId, Name = "د. محمد غالب", AcademicRank = "رئيس الكنترول / عضو هيئة تدريس", Specialization = "تكنولوجيا الطاقة" },
                new AcademicStaff { InstituteId = institute.InstituteId, DeptId = enerDept.DeptId, Name = "م. شيماء جميل", AcademicRank = "عضو هيئة تدريس", Specialization = "تكنولوجيا الطاقة" },
                new AcademicStaff { InstituteId = institute.InstituteId, DeptId = enerDept.DeptId, Name = "م. سميحة", AcademicRank = "عضو هيئة تدريس", Specialization = "تكنولوجيا الطاقة" },
                new AcademicStaff { InstituteId = institute.InstituteId, DeptId = mechDept.DeptId, Name = "د. محمد أبو عقيل", AcademicRank = "عضو هيئة تدريس", Specialization = "الميكاترونكس" },
                new AcademicStaff { InstituteId = institute.InstituteId, DeptId = mechDept.DeptId, Name = "د. أحمد أبو عقيل", AcademicRank = "عضو هيئة تدريس", Specialization = "الميكاترونكس" },
                new AcademicStaff { InstituteId = institute.InstituteId, DeptId = mechDept.DeptId, Name = "م. رانيا عبد الحميد", AcademicRank = "عضو هيئة تدريس", Specialization = "الميكاترونكس" },
                new AcademicStaff { InstituteId = institute.InstituteId, DeptId = mechDept.DeptId, Name = "م. عصام خلف", AcademicRank = "عضو هيئة تدريس", Specialization = "الميكاترونكس" }
            );
            await db.SaveChangesAsync();
        }

        // 6. Ensure Structural Facilities (Terms, Rooms, Library, Cafeteria, Settings)
        if (!await db.AcademicTerms.AnyAsync())
        {
            db.AcademicTerms.Add(new AcademicTerm
            {
                InstituteId = institute.InstituteId,
                AcademicYearLabel = "2026-2027",
                SemesterName = "First",
                StartDate = new DateOnly(2026, 9, 20),
                EndDate = new DateOnly(2027, 1, 25),
                IsCurrent = true
            });
            await db.SaveChangesAsync();
        }

        if (!await db.Rooms.AnyAsync())
        {
            var r1 = new Room { InstituteId = institute.InstituteId, RoomNumber = "H-101", RoomType = "Hall", Capacity = 180 };
            var r2 = new Room { InstituteId = institute.InstituteId, RoomNumber = "C-201", RoomType = "Classroom", Capacity = 60 };
            var rLab1 = new Room { InstituteId = institute.InstituteId, RoomNumber = "LAB-M1", RoomType = "Lab", Capacity = 35 };
            var rLab2 = new Room { InstituteId = institute.InstituteId, RoomNumber = "LAB-E1", RoomType = "Lab", Capacity = 35 };
            db.Rooms.AddRange(r1, r2, rLab1, rLab2);
            await db.SaveChangesAsync();

            var mechDept = await db.Departments.FirstAsync(d => d.DeptCode == "MECH");
            var enerDept = await db.Departments.FirstAsync(d => d.DeptCode == "ENER");
            db.Laboratories.AddRange(
                new Laboratory { RoomId = rLab1.RoomId, DeptId = mechDept.DeptId, LabName = "معمل الميكاترونكس والروبوتات", LabType = "هندسي" },
                new Laboratory { RoomId = rLab2.RoomId, DeptId = enerDept.DeptId, LabName = "معمل أنظمة الطاقة المتجددة", LabType = "طاقة" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Libraries.AnyAsync())
        {
            db.Libraries.Add(new Library { InstituteId = institute.InstituteId, LibraryName = "المكتبة المركزية للمعهد", Location = "الدور الثاني - المبنى الرئيسي" });
            await db.SaveChangesAsync();
        }

        if (!await db.Cafeterias.AnyAsync())
        {
            db.Cafeterias.Add(new Cafeteria { InstituteId = institute.InstituteId, Name = "الكافتيريا الرئيسية", Location = "الحرم التكنولوجي - الدور الأرضي" });
            await db.SaveChangesAsync();
        }

        if (!await db.SystemSettings.AnyAsync())
        {
            db.SystemSettings.AddRange(
                new SystemSetting { SettingKey = "InstituteName", SettingValue = "المعهد التكنولوجي العالي ببني سويف", Description = "الاسم الرسمي للمعهد" },
                new SystemSetting { SettingKey = "InstituteNameEn", SettingValue = "Higher Technological Institute – Beni Suef", Description = "Official English Name" },
                new SystemSetting { SettingKey = "DefaultLanguage", SettingValue = "ar", Description = "اللغة الافتراضية للنظام" },
                new SystemSetting { SettingKey = "CurrentAcademicYear", SettingValue = "2026-2027", Description = "العام الأكاديمي الحالي" }
            );
            await db.SaveChangesAsync();
        }

        // Test accounts are opt-in and receive their password only from an external development setting.
        var seedAccountPassword = configuration["SeedAccounts:Password"];
        if (!string.IsNullOrWhiteSpace(seedAccountPassword))
        {
            if (seedAccountPassword.Length < 12)
                throw new InvalidOperationException("SeedAccounts:Password must be at least 12 characters.");

            await EnsureUserAsync(userManager, "admin@hti.edu.eg", "مدير النظام الرئيسي", AppRoles.SuperAdmin, "All", seedAccountPassword);
            await EnsureUserAsync(userManager, "dean@hti.edu.eg", "العميد شامل", AppRoles.Dean, "Dean", seedAccountPassword);
            await EnsureUserAsync(userManager, "studentaffairs@hti.edu.eg", "أستاذ إبراهيم علي", AppRoles.DepartmentManager, "StudentAffairs", seedAccountPassword);
            await EnsureUserAsync(userManager, "finance@hti.edu.eg", "أحمد عثمان", AppRoles.DepartmentManager, "FinancialAffairs", seedAccountPassword);
            await EnsureUserAsync(userManager, "control@hti.edu.eg", "د. محمد غالب", AppRoles.DepartmentManager, "ExamsControl", seedAccountPassword);
            await EnsureUserAsync(userManager, "academic@hti.edu.eg", "د. محمد أبو عقيل", AppRoles.AcademicStaff, "AcademicStaff", seedAccountPassword);
            await EnsureUserAsync(userManager, "pr@hti.edu.eg", "ياسر رجائي", AppRoles.Employee, "PublicRelations", seedAccountPassword);
            await EnsureUserAsync(userManager, "marketing@hti.edu.eg", "عبد الفتاح رجائي", AppRoles.Employee, "Marketing", seedAccountPassword);
            await EnsureUserAsync(userManager, "youth@hti.edu.eg", "محمد جابر", AppRoles.Employee, "YouthCare", seedAccountPassword);
        }
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string fullName,
        string role,
        string scope,
        string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                DepartmentScope = scope,
                IsActive = true,
                EmailConfirmed = true
            };
            var res = await userManager.CreateAsync(user, password);
            if (res.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
