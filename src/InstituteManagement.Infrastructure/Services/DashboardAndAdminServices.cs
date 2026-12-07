using InstituteManagement.Application.DTOs;
using InstituteManagement.Application.Interfaces;
using InstituteManagement.Domain.Entities;
using InstituteManagement.Infrastructure.Identity;
using InstituteManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InstituteManagement.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly IDbContextFactory<InstituteDbContext> _dbFactory;

    public DashboardService(IDbContextFactory<InstituteDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<DashboardOverviewDto> GetOverviewAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var studentsQuery = db.Students.AsNoTracking().Where(s => !s.IsDeleted);

        var dto = new DashboardOverviewDto
        {
            TotalStudents = await studentsQuery.CountAsync(ct),
            ActiveStudents = await studentsQuery.CountAsync(s => s.Status == "Active", ct),
            GraduatedStudents = await studentsQuery.CountAsync(s => s.Status == "Graduated", ct),
            SuspendedStudents = await studentsQuery.CountAsync(s => s.Status == "Suspended", ct),
            TotalAcademicStaff = await db.AcademicStaff.AsNoTracking().CountAsync(a => !a.IsDeleted, ct),
            TotalDepartments = await db.Departments.AsNoTracking().CountAsync(d => !d.IsDeleted, ct),
            TotalCourses = await db.Courses.AsNoTracking().CountAsync(c => !c.IsDeleted, ct),
            TotalRooms = await db.Rooms.AsNoTracking().CountAsync(ct),
            TotalLaboratories = await db.Laboratories.AsNoTracking().CountAsync(ct),
            TotalLibraries = await db.Libraries.AsNoTracking().CountAsync(ct),
            AvailableBookCopies = await db.BookCopies.AsNoTracking().CountAsync(c => c.CopyStatus == "Available", ct),
            TotalFinancialCollections = await db.StudentPayments.AsNoTracking()
                .Where(p => p.PaymentStatus == "Paid")
                .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m,
            TotalPendingPayments = await db.StudentFees.AsNoTracking()
                .Where(f => f.FeeStatus == "Pending" || f.FeeStatus == "Partial")
                .SumAsync(f => (decimal?)(f.TotalAmount - f.PaidAmount), ct) ?? 0m,
            TotalRefundedPayments = await db.StudentPayments.AsNoTracking()
                .Where(p => p.PaymentStatus == "Refunded")
                .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m,
            OpenSupportTickets = await db.SupportTickets.AsNoTracking()
                .CountAsync(t => t.Status == "Open" || t.Status == "InProgress", ct),
            OpenSecurityIncidents = await db.SecurityIncidents.AsNoTracking()
                .CountAsync(i => i.ResolutionStatus == "Open", ct)
        };

        dto.StudentsByDepartment = await db.Departments.AsNoTracking()
            .Where(d => !d.IsDeleted)
            .Select(d => new DepartmentCountDto
            {
                DeptId = d.DeptId,
                DeptName = d.DeptName,
                StudentCount = d.Students.Count(s => !s.IsDeleted)
            })
            .OrderByDescending(x => x.StudentCount)
            .ToListAsync(ct);

        var yearGroups = await studentsQuery
            .GroupBy(s => s.AcademicYear)
            .Select(g => new { Year = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        dto.StudentsByAcademicYear = yearGroups
            .OrderBy(y => y.Year ?? 0)
            .Select(y => new YearCountDto
            {
                YearLabel = y.Year.HasValue ? $"الفرقة {y.Year}" : "غير محدد",
                Count = y.Count
            })
            .ToList();

        var sixMonthsAgo = DateOnly.FromDateTime(DateTime.Today.AddMonths(-5));
        var payments = await db.StudentPayments.AsNoTracking()
            .Where(p => p.PaymentStatus == "Paid" && p.PaymentDate >= sixMonthsAgo)
            .Select(p => new { p.PaymentDate, p.Amount })
            .ToListAsync(ct);

        dto.MonthlyCollections = payments
            .GroupBy(p => new { p.PaymentDate.Year, p.PaymentDate.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new MonthlyCollectionDto
            {
                MonthLabel = $"{g.Key.Year}-{g.Key.Month:00}",
                Amount = g.Sum(x => x.Amount)
            })
            .ToList();

        dto.RecentActivities = await db.AuditLogs.AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Take(8)
            .Select(a => new AuditLogDto
            {
                AuditId = a.AuditId,
                UserName = a.UserName,
                Action = a.Action,
                EntityName = a.EntityName,
                EntityId = a.EntityId,
                Details = a.Details,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync(ct);

        dto.RecentNotifications = await db.SystemNotifications.AsNoTracking()
            .OrderByDescending(n => n.CreatedAt)
            .Take(6)
            .Select(n => new NotificationDto
            {
                NotificationId = n.NotificationId,
                Title = n.Title,
                Message = n.Message,
                NotificationType = n.NotificationType,
                TargetRole = n.TargetRole,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync(ct);

        return dto;
    }
}

public class AdminGovernanceService : IAdminGovernanceService
{
    private readonly IDbContextFactory<InstituteDbContext> _dbFactory;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly INotificationBroadcaster? _broadcaster;

    public AdminGovernanceService(
        IDbContextFactory<InstituteDbContext> dbFactory,
        UserManager<ApplicationUser> userManager,
        INotificationBroadcaster? broadcaster = null)
    {
        _dbFactory = dbFactory;
        _userManager = userManager;
        _broadcaster = broadcaster;
    }

    public async Task<List<UserAccountDto>> GetUsersAsync(CancellationToken ct = default)
    {
        var users = await _userManager.Users.OrderBy(u => u.FullName).ToListAsync(ct);
        var list = new List<UserAccountDto>();
        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            list.Add(new UserAccountDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                DepartmentScope = u.DepartmentScope,
                IsActive = u.IsActive,
                Roles = roles.ToList()
            });
        }
        return list;
    }

    public async Task<(bool Succeeded, string? Error)> CreateUserAsync(
        CreateUserAccountDto dto,
        string? actorUserId = null,
        string? actorName = null,
        CancellationToken ct = default)
    {
        var existing = await _userManager.FindByEmailAsync(dto.Email);
        if (existing is not null)
            return (false, "البريد الإلكتروني مسجل بالفعل / Email already exists.");

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            DepartmentScope = dto.DepartmentScope,
            IsActive = true,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return (false, string.Join(" | ", result.Errors.Select(e => e.Description)));

        if (!string.IsNullOrWhiteSpace(dto.Role))
            await _userManager.AddToRoleAsync(user, dto.Role);

        await LogAuditAsync(actorUserId, actorName, "Create", "ApplicationUser", user.Id,
            $"Created user {dto.Email} with role {dto.Role}", ct);

        return (true, null);
    }

    public async Task ToggleUserStatusAsync(string userId, bool isActive, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return;
        user.IsActive = isActive;
        await _userManager.UpdateAsync(user);
        await LogAuditAsync(null, "System", "Update", "ApplicationUser", userId,
            $"Set active status = {isActive}", ct);
    }

    public async Task UpdateUserRoleAsync(string userId, string newRole, string? departmentScope, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return;

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Count > 0)
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

        await _userManager.AddToRoleAsync(user, newRole);
        user.DepartmentScope = departmentScope;
        await _userManager.UpdateAsync(user);

        await LogAuditAsync(null, "System", "UpdateRole", "ApplicationUser", userId,
            $"Updated role to {newRole}, scope={departmentScope}", ct);
    }

    public async Task<(bool Succeeded, string? Error)> ResetPasswordAsync(string userId, string newPassword, string? actorUserId = null, string? actorName = null, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return (false, "المستخدم غير موجود.");
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var res = await _userManager.ResetPasswordAsync(user, token, newPassword);
        if (!res.Succeeded)
            return (false, string.Join("، ", res.Errors.Select(e => e.Description)));

        await LogAuditAsync(actorUserId, actorName ?? "System", "ResetPassword", "ApplicationUser", userId,
            $"Password reset for {user.UserName}", ct);
        return (true, null);
    }

    public async Task<(bool Succeeded, string? Error)> DeleteUserAsync(string userId, string? actorUserId = null, string? actorName = null, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return (false, "المستخدم غير موجود.");
        var res = await _userManager.DeleteAsync(user);
        if (!res.Succeeded)
            return (false, string.Join("، ", res.Errors.Select(e => e.Description)));

        await LogAuditAsync(actorUserId, actorName ?? "System", "Delete", "ApplicationUser", userId,
            $"Deleted user {user.UserName}", ct);
        return (true, null);
    }

    public async Task<List<AuditLogDto>> GetAuditLogsAsync(int take = 100, string? entityFilter = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var query = db.AuditLogs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(entityFilter))
            query = query.Where(a => a.EntityName == entityFilter || a.Action == entityFilter);

        return await query
            .OrderByDescending(a => a.CreatedAt)
            .Take(take)
            .Select(a => new AuditLogDto
            {
                AuditId = a.AuditId,
                UserName = a.UserName,
                Action = a.Action,
                EntityName = a.EntityName,
                EntityId = a.EntityId,
                Details = a.Details,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync(ct);
    }

    public async Task LogAuditAsync(
        string? userId,
        string? userName,
        string action,
        string entityName,
        string? entityId,
        string? details,
        CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        db.AuditLogs.Add(new AuditLog
        {
            UserId = userId,
            UserName = userName ?? "System",
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Details = details,
            CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<NotificationDto>> GetNotificationsAsync(string? role = null, int take = 30, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var query = db.SystemNotifications.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(n => n.TargetRole == null || n.TargetRole == role);

        return await query
            .OrderByDescending(n => n.CreatedAt)
            .Take(take)
            .Select(n => new NotificationDto
            {
                NotificationId = n.NotificationId,
                Title = n.Title,
                Message = n.Message,
                NotificationType = n.NotificationType,
                TargetRole = n.TargetRole,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync(ct);
    }

    public async Task CreateNotificationAsync(
        string title,
        string message,
        string type = "Info",
        string? targetRole = null,
        CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        db.SystemNotifications.Add(new SystemNotification
        {
            Title = title,
            Message = message,
            NotificationType = type,
            TargetRole = targetRole,
            CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync(ct);
        if (_broadcaster is not null)
        {
            await _broadcaster.BroadcastAsync(title, message, type, targetRole);
        }
    }

    public async Task MarkNotificationReadAsync(int notificationId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var item = await db.SystemNotifications.FindAsync(new object[] { notificationId }, ct);
        if (item is not null)
        {
            item.IsRead = true;
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task<Dictionary<string, string>> GetSettingsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.SystemSettings.AsNoTracking()
            .ToDictionaryAsync(s => s.SettingKey, s => s.SettingValue ?? string.Empty, ct);
    }

    public async Task SaveSettingAsync(string key, string value, string? description = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var setting = await db.SystemSettings.OrderBy(s => s.SettingId).FirstOrDefaultAsync(s => s.SettingKey == key, ct);
        if (setting is null)
        {
            db.SystemSettings.Add(new SystemSetting
            {
                SettingKey = key,
                SettingValue = value,
                Description = description,
                UpdatedAt = DateTime.UtcNow
            });
        }
        else
        {
            setting.SettingValue = value;
            if (description is not null) setting.Description = description;
            setting.UpdatedAt = DateTime.UtcNow;
        }
        await db.SaveChangesAsync(ct);
    }

    public async Task<string?> GetInstituteLogoPathAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var inst = await db.Institutes.AsNoTracking().OrderBy(i => i.InstituteId).FirstOrDefaultAsync(ct);
        return string.IsNullOrWhiteSpace(inst?.LogoPath) ? "/images/hti-logo.jpg" : inst.LogoPath;
    }

    public async Task UpdateInstituteLogoPathAsync(string logoPath, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var inst = await db.Institutes.OrderBy(i => i.InstituteId).FirstOrDefaultAsync(ct);
        if (inst is not null)
        {
            inst.LogoPath = logoPath;
            inst.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
        }
    }
}
