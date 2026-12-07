using InstituteManagement.Application.DTOs;
using InstituteManagement.Application.Validation;
using InstituteManagement.Domain.Entities;
using InstituteManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InstituteManagement.Web.Services;

public sealed record PublicDepartment(int Id, string Name, string? EnglishName, string? Description);
public sealed record PublicFaculty(int Id, string Name, string Title, string? Specialization, string? Biography, string? Department);
public sealed record PublicNews(int Id, string Title, string Content, string Category, DateOnly? EventDate, DateTime PublishedAt);

public sealed class PublicSiteService(IDbContextFactory<InstituteDbContext> dbFactory)
{
    public static readonly string[] ContentKeys =
    [
        "PublicSite.HeroTitle", "PublicSite.HeroText", "PublicSite.AboutSummary", "PublicSite.History",
        "PublicSite.Vision", "PublicSite.Mission", "PublicSite.Objectives", "PublicSite.Values",
        "PublicSite.ContactAddress", "PublicSite.ContactPhone", "PublicSite.ContactEmail", "PublicSite.ContactHours"
    ];

    public async Task<Dictionary<string, string>> GetContentAsync(CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        return await db.SystemSettings.AsNoTracking()
            .Where(x => ContentKeys.Contains(x.SettingKey))
            .ToDictionaryAsync(x => x.SettingKey, x => x.SettingValue ?? string.Empty, ct);
    }

    public async Task SaveContentAsync(string key, string value, CancellationToken ct = default)
    {
        if (!PublicSiteValidationRules.IsEditableContentKey(key)) throw new ArgumentOutOfRangeException(nameof(key));
        if (value.Length > 4000) throw new ArgumentException("المحتوى أطول من الحد المسموح.", nameof(value));
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var setting = await db.SystemSettings.FirstOrDefaultAsync(x => x.SettingKey == key, ct);
        if (setting is null)
            db.SystemSettings.Add(new SystemSetting { SettingKey = key, SettingValue = value, Description = "محتوى الموقع العام" });
        else
        {
            setting.SettingValue = value;
            setting.Description = "محتوى الموقع العام";
            setting.UpdatedAt = DateTime.UtcNow;
        }
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<PublicDepartment>> GetDepartmentsAsync(CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        return await db.Departments.AsNoTracking().Where(x => !x.IsDeleted)
            .OrderBy(x => x.DeptName)
            .Select(x => new PublicDepartment(x.DeptId, x.DeptName, x.DeptNameEn, x.Description))
            .ToListAsync(ct);
    }

    public async Task<List<PublicFaculty>> GetFacultyAsync(bool publishedOnly = true, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var query = db.PublicFacultyProfiles.AsNoTracking().Include(x => x.Department).AsQueryable();
        if (publishedOnly) query = query.Where(x => x.IsPublished);
        return await query.OrderBy(x => x.DisplayOrder).ThenBy(x => x.FullName)
            .Select(x => new PublicFaculty(x.PublicFacultyProfileId, x.FullName, x.AcademicTitle,
                x.Specialization, x.Biography, x.Department == null ? null : x.Department.DeptName))
            .ToListAsync(ct);
    }

    public async Task<List<PublicNews>> GetPublishedNewsAsync(int take = 30, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        return await db.PublicAnnouncements.AsNoTracking()
            .Where(x => x.IsPublished && x.TargetAudience == "All")
            .OrderByDescending(x => x.CreatedAt).Take(Math.Clamp(take, 1, 100))
            .Select(x => new PublicNews(x.AnnouncementId, x.Title, x.Content, x.Category, x.EventDate, x.CreatedAt))
            .ToListAsync(ct);
    }

    public async Task<PublicNews?> GetPublishedNewsByIdAsync(int id, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        return await db.PublicAnnouncements.AsNoTracking()
            .Where(x => x.AnnouncementId == id && x.IsPublished && x.TargetAudience == "All")
            .Select(x => new PublicNews(x.AnnouncementId, x.Title, x.Content, x.Category, x.EventDate, x.CreatedAt))
            .FirstOrDefaultAsync(ct);
    }

    public async Task SaveFacultyAsync(PublicFacultyProfile profile, CancellationToken ct = default)
    {
        profile.FullName = profile.FullName.Trim();
        profile.AcademicTitle = profile.AcademicTitle.Trim();
        profile.Specialization = NullIfWhiteSpace(profile.Specialization);
        profile.Biography = NullIfWhiteSpace(profile.Biography);
        if (profile.FullName.Length is < 2 or > 150 || profile.AcademicTitle.Length is < 2 or > 100 ||
            (profile.Specialization?.Length > 180) || (profile.Biography?.Length > 1200))
            throw new ArgumentException("راجع بيانات ملف عضو هيئة التدريس وحدود الأحرف.");

        await using var db = await dbFactory.CreateDbContextAsync(ct);
        if (profile.PublicFacultyProfileId == 0)
            db.PublicFacultyProfiles.Add(profile);
        else
        {
            var current = await db.PublicFacultyProfiles.FindAsync([profile.PublicFacultyProfileId], ct)
                ?? throw new InvalidOperationException("ملف عضو هيئة التدريس غير موجود.");
            current.DeptId = profile.DeptId;
            current.FullName = profile.FullName;
            current.AcademicTitle = profile.AcademicTitle;
            current.Specialization = profile.Specialization;
            current.Biography = profile.Biography;
            current.IsPublished = profile.IsPublished;
            current.DisplayOrder = profile.DisplayOrder;
            current.UpdatedAt = DateTime.UtcNow;
        }
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteFacultyAsync(int id, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var item = await db.PublicFacultyProfiles.FindAsync([id], ct);
        if (item is null) return;
        db.PublicFacultyProfiles.Remove(item);
        await db.SaveChangesAsync(ct);
    }

    public async Task SaveContactMessageAsync(string name, string email, string subject, string message, CancellationToken ct = default)
    {
        name = name.Trim(); email = email.Trim(); subject = subject.Trim(); message = message.Trim();
        if (!PublicSiteValidationRules.IsValidContact(name, email, subject, message))
            throw new ArgumentException("تأكد من صحة البيانات وطول الرسالة قبل الإرسال.");

        await using var db = await dbFactory.CreateDbContextAsync(ct);
        db.PublicContactMessages.Add(new PublicContactMessage { Name = name, Email = email, Subject = subject, Message = message });
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<PublicContactMessage>> GetContactMessagesAsync(CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        return await db.PublicContactMessages.AsNoTracking().OrderByDescending(x => x.SubmittedAt).Take(200).ToListAsync(ct);
    }

    public async Task MarkContactHandledAsync(int id, bool handled, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var item = await db.PublicContactMessages.FindAsync([id], ct);
        if (item is null) return;
        item.IsHandled = handled;
        await db.SaveChangesAsync(ct);
    }

    private static string? NullIfWhiteSpace(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
