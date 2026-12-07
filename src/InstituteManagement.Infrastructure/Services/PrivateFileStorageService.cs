using System.Security.Cryptography;
using System.Text;
using InstituteManagement.Application.DTOs;
using InstituteManagement.Application.Interfaces;
using InstituteManagement.Application.Validation;

namespace InstituteManagement.Infrastructure.Services;

public sealed class PrivateFileStorageService : IPrivateFileStorageService
{
    private readonly string _root;
    private static readonly HashSet<string> AllowedCategories = new(StringComparer.OrdinalIgnoreCase)
    {
        "managed/general", "managed/finance", "managed/academic", "managed/student",
        "students/photos", "students/documents"
    };

    public PrivateFileStorageService(string rootPath, string webRootPath)
    {
        _root = Path.GetFullPath(rootPath);
        var webRoot = Path.GetFullPath(webRootPath).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (_root.StartsWith(webRoot, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Private file storage must be outside the web root.");
        Directory.CreateDirectory(_root);
    }

    public async Task<PrivateFileWriteResult> SaveAsync(Stream source, string originalFileName, string category, long maxSizeBytes, CancellationToken ct = default)
    {
        if (!AllowedCategories.Contains(category)) throw new ArgumentOutOfRangeException(nameof(category));
        var safeName = Path.GetFileName(originalFileName);
        var extension = Path.GetExtension(safeName).ToLowerInvariant();
        if (!PhaseThreeValidationRules.IsManagedFileAllowed(safeName, 1, long.MaxValue) || maxSizeBytes <= 0)
            throw new InvalidOperationException("امتداد الملف غير مسموح.");

        var datePath = DateTime.UtcNow.ToString("yyyy/MM");
        var relativePath = $"{category}/{datePath}/{Guid.NewGuid():N}{extension}".Replace('\\', '/');
        var destination = ResolvePath(relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        var temporary = destination + ".uploading";
        long size = 0;
        var header = new byte[16];
        var headerLength = 0;
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        try
        {
            await using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                var buffer = new byte[81920];
                int read;
                while ((read = await source.ReadAsync(buffer.AsMemory(0, buffer.Length), ct)) > 0)
                {
                    size += read;
                    if (size > maxSizeBytes) throw new InvalidOperationException("حجم الملف أكبر من الحد المسموح.");
                    var capture = Math.Min(read, header.Length - headerLength);
                    if (capture > 0) { Buffer.BlockCopy(buffer, 0, header, headerLength, capture); headerLength += capture; }
                    hash.AppendData(buffer, 0, read);
                    await output.WriteAsync(buffer.AsMemory(0, read), ct);
                }
                await output.FlushAsync(ct);
            }

            var contentType = ResolveContentType(extension, header.AsSpan(0, headerLength));
            if (size <= 0 || contentType is null) throw new InvalidOperationException("نوع الملف لا يطابق محتواه أو الملف فارغ.");
            File.Move(temporary, destination);
            return new PrivateFileWriteResult(relativePath, contentType, size, Convert.ToHexString(hash.GetHashAndReset()));
        }
        catch
        {
            if (File.Exists(temporary)) File.Delete(temporary);
            throw;
        }
    }

    public string ResolvePath(string storagePath)
    {
        if (string.IsNullOrWhiteSpace(storagePath) || Path.IsPathRooted(storagePath) || storagePath.Contains(':'))
            throw new InvalidOperationException("مسار الملف غير صالح.");
        var relative = storagePath.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
        if (relative.Split(Path.DirectorySeparatorChar).Any(p => p is ".." or "."))
            throw new InvalidOperationException("مسار الملف غير صالح.");
        var full = Path.GetFullPath(Path.Combine(_root, relative));
        var rootPrefix = _root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!full.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("مسار الملف غير صالح.");
        return full;
    }

    public void Delete(string storagePath)
    {
        var path = ResolvePath(storagePath);
        if (File.Exists(path)) File.Delete(path);
    }

    public bool TryResolveStudentPath(string? storedPath, string expectedFolder, string legacyWebRootPath, out string fullPath)
    {
        fullPath = string.Empty;
        if (string.IsNullOrWhiteSpace(storedPath) || expectedFolder is not ("photos" or "documents")) return false;
        if (storedPath.StartsWith("private:", StringComparison.Ordinal))
        {
            var key = storedPath[8..].Replace('\\', '/');
            if (!key.StartsWith($"students/{expectedFolder}/", StringComparison.OrdinalIgnoreCase)) return false;
            try { fullPath = ResolvePath(key); return File.Exists(fullPath); } catch { return false; }
        }

        var normalized = storedPath.Replace('\\', '/');
        var legacyPrefix = $"/uploads/students/{expectedFolder}/";
        if (!normalized.StartsWith(legacyPrefix, StringComparison.OrdinalIgnoreCase)) return false;
        var relative = normalized.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var legacyRoot = Path.GetFullPath(legacyWebRootPath).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        fullPath = Path.GetFullPath(Path.Combine(legacyWebRootPath, relative));
        return fullPath.StartsWith(legacyRoot, StringComparison.OrdinalIgnoreCase) && File.Exists(fullPath);
    }

    private static string? ResolveContentType(string extension, ReadOnlySpan<byte> header)
    {
        var valid = extension switch
        {
            ".pdf" => header.StartsWith("%PDF-"u8),
            ".png" => header.Length >= 8 && header[..8].SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
            ".jpg" or ".jpeg" => header.Length >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".webp" => header.Length >= 12 && Encoding.ASCII.GetString(header[..4]) == "RIFF" && Encoding.ASCII.GetString(header[8..12]) == "WEBP",
            ".docx" or ".xlsx" => header.Length >= 4 && header[0] == 0x50 && header[1] == 0x4B && header[2] is 0x03 or 0x05 or 0x07,
            ".doc" => header.Length >= 8 && header[0] == 0xD0 && header[1] == 0xCF && header[2] == 0x11 && header[3] == 0xE0 && header[4] == 0xA1 && header[5] == 0xB1 && header[6] == 0x1A && header[7] == 0xE1,
            ".csv" => header.Length > 0 && !header.Contains((byte)0),
            _ => false
        };
        if (!valid) return null;
        return extension switch
        {
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".doc" => "application/msword",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".csv" => "text/csv; charset=utf-8",
            _ => null
        };
    }
}
