using InstituteManagement.Application.DTOs;
using InstituteManagement.Application.Interfaces;
using InstituteManagement.Application.Validation;
using InstituteManagement.Domain.Entities;
using InstituteManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InstituteManagement.Infrastructure.Services;

public sealed class ManagedFileService(
    IDbContextFactory<InstituteDbContext> dbFactory,
    IPrivateFileStorageService storage,
    IAdminGovernanceService adminService) : IManagedFileService
{
    private const long MaxFileBytes = 20 * 1024 * 1024;

    public async Task<List<ManagedFileDto>> ListAsync(string userId, bool includeAll, string? search = null, string? category = null, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var query = db.ManagedFiles.AsNoTracking().Where(x => !x.IsDeleted);
        if (!includeAll) query = query.Where(x => x.OwnerUserId == userId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.DisplayName.Contains(term) || x.UploadedByName.Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(x => x.Category == category);
        return await query.OrderByDescending(x => x.CreatedAt).Take(500)
            .Select(x => new ManagedFileDto
            {
                ManagedFileId = x.ManagedFileId,
                DisplayName = x.DisplayName,
                Category = x.Category,
                OwnerUserId = x.OwnerUserId,
                UploadedByName = x.UploadedByName,
                CreatedAt = x.CreatedAt,
                VersionCount = x.Versions.Count,
                LatestVersionNumber = x.Versions.OrderByDescending(v => v.VersionNumber).Select(v => (int?)v.VersionNumber).FirstOrDefault() ?? 0,
                LatestFileName = x.Versions.OrderByDescending(v => v.VersionNumber).Select(v => v.OriginalFileName).FirstOrDefault(),
                LatestContentType = x.Versions.OrderByDescending(v => v.VersionNumber).Select(v => v.ContentType).FirstOrDefault(),
                LatestSizeBytes = x.Versions.OrderByDescending(v => v.VersionNumber).Select(v => (long?)v.SizeBytes).FirstOrDefault() ?? 0
            }).ToListAsync(ct);
    }

    public async Task<Guid> CreateAsync(Stream content, string fileName, string category, string userId, string userName, CancellationToken ct = default)
    {
        if (!PhaseThreeValidationRules.IsManagedFileAllowed(Path.GetFileName(fileName), 1) || !PhaseThreeValidationRules.IsSafeFileCategory(category))
            throw new InvalidOperationException("نوع الملف أو تصنيفه غير مسموح.");
        var storageCategory = $"managed/{category.ToLowerInvariant()}";
        var stored = await storage.SaveAsync(content, Path.GetFileName(fileName), storageCategory, MaxFileBytes, ct);
        var item = new ManagedFile
        {
            ManagedFileId = Guid.NewGuid(),
            DisplayName = Path.GetFileName(fileName),
            Category = category,
            OwnerUserId = userId,
            UploadedByUserId = userId,
            UploadedByName = userName
        };
        item.Versions.Add(CreateVersion(item.ManagedFileId, 1, fileName, userId, stored));
        try
        {
            await using var db = await dbFactory.CreateDbContextAsync(ct);
            db.ManagedFiles.Add(item);
            await db.SaveChangesAsync(ct);
        }
        catch { storage.Delete(stored.StoragePath); throw; }
        await adminService.LogAuditAsync(userId, userName, "Upload", "ManagedFile", item.ManagedFileId.ToString("N"), $"{item.DisplayName}; {stored.SizeBytes} bytes", ct);
        return item.ManagedFileId;
    }

    public async Task AddVersionAsync(Guid id, Stream content, string fileName, string userId, bool isAdmin, CancellationToken ct = default)
    {
        if (!PhaseThreeValidationRules.IsManagedFileAllowed(Path.GetFileName(fileName), 1)) throw new InvalidOperationException("امتداد الملف غير مسموح.");
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var item = await db.ManagedFiles.Include(x => x.Versions).FirstOrDefaultAsync(x => x.ManagedFileId == id && !x.IsDeleted, ct)
            ?? throw new InvalidOperationException("الملف غير موجود.");
        EnsureAccess(item, userId, isAdmin);
        var stored = await storage.SaveAsync(content, Path.GetFileName(fileName), $"managed/{item.Category.ToLowerInvariant()}", MaxFileBytes, ct);
        var next = item.Versions.Count == 0 ? 1 : item.Versions.Max(x => x.VersionNumber) + 1;
        item.Versions.Add(CreateVersion(id, next, fileName, userId, stored));
        try { await db.SaveChangesAsync(ct); }
        catch { storage.Delete(stored.StoragePath); throw; }
        await adminService.LogAuditAsync(userId, null, "CreateVersion", "ManagedFile", id.ToString("N"), $"Version {next}; {stored.SizeBytes} bytes", ct);
    }

    public async Task<List<ManagedFileVersionDto>> GetVersionsAsync(Guid id, string userId, bool isAdmin, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var item = await db.ManagedFiles.AsNoTracking().FirstOrDefaultAsync(x => x.ManagedFileId == id && !x.IsDeleted, ct);
        if (item is null) return new();
        EnsureAccess(item, userId, isAdmin);
        return await db.ManagedFileVersions.AsNoTracking().Where(x => x.ManagedFileId == id)
            .OrderByDescending(x => x.VersionNumber)
            .Select(x => new ManagedFileVersionDto { VersionNumber = x.VersionNumber, OriginalFileName = x.OriginalFileName, ContentType = x.ContentType, SizeBytes = x.SizeBytes, UploadedByUserId = x.UploadedByUserId, UploadedAt = x.UploadedAt })
            .ToListAsync(ct);
    }

    public async Task<ManagedFileDownload?> GetForDownloadAsync(Guid id, string userId, bool isAdmin, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var item = await db.ManagedFiles.AsNoTracking().Include(x => x.Versions)
            .FirstOrDefaultAsync(x => x.ManagedFileId == id && !x.IsDeleted, ct);
        if (item is null) return null;
        EnsureAccess(item, userId, isAdmin);
        var version = item.Versions.OrderByDescending(x => x.VersionNumber).FirstOrDefault();
        if (version is null) return null;
        string path;
        try { path = storage.ResolvePath(version.StoragePath); } catch { return null; }
        if (!File.Exists(path)) return null;
        var inline = version.ContentType is "application/pdf" or "image/png" or "image/jpeg" or "image/webp";
        return new ManagedFileDownload(path, version.OriginalFileName, version.ContentType, inline);
    }

    public async Task SoftDeleteAsync(Guid id, string userId, bool isAdmin, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var item = await db.ManagedFiles.FirstOrDefaultAsync(x => x.ManagedFileId == id && !x.IsDeleted, ct);
        if (item is null) return;
        EnsureAccess(item, userId, isAdmin);
        item.IsDeleted = true;
        await db.SaveChangesAsync(ct);
        await adminService.LogAuditAsync(userId, null, "Archive", "ManagedFile", id.ToString("N"), item.DisplayName, ct);
    }

    private static ManagedFileVersion CreateVersion(Guid fileId, int number, string fileName, string userId, PrivateFileWriteResult stored) => new()
    {
        ManagedFileVersionId = Guid.NewGuid(), ManagedFileId = fileId, VersionNumber = number,
        OriginalFileName = Path.GetFileName(fileName), StoragePath = stored.StoragePath,
        ContentType = stored.ContentType, SizeBytes = stored.SizeBytes, Sha256 = stored.Sha256,
        UploadedByUserId = userId, UploadedAt = DateTime.UtcNow
    };

    private static void EnsureAccess(ManagedFile item, string userId, bool isAdmin)
    {
        if (!isAdmin && !string.Equals(item.OwnerUserId, userId, StringComparison.Ordinal))
            throw new UnauthorizedAccessException("ليس لديك صلاحية الوصول إلى هذا الملف.");
    }
}
