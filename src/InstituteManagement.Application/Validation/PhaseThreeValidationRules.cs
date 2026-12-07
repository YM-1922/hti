namespace InstituteManagement.Application.Validation;

public static class PhaseThreeValidationRules
{
    private static readonly HashSet<string> ManagedFileExtensions = new(StringComparer.OrdinalIgnoreCase)
    { ".pdf", ".png", ".jpg", ".jpeg", ".webp", ".doc", ".docx", ".xlsx", ".csv" };

    public static bool IsManagedFileAllowed(string? fileName, long sizeBytes, long maxBytes = 20 * 1024 * 1024) =>
        sizeBytes is > 0 && sizeBytes <= maxBytes &&
        !string.IsNullOrWhiteSpace(fileName) && Path.GetFileName(fileName) == fileName &&
        fileName.Length <= 260 && ManagedFileExtensions.Contains(Path.GetExtension(fileName));

    public static bool IsSafeFileCategory(string? category) => category is "General" or "Finance" or "Academic" or "Student";

    public static decimal CalculateNetBalance(decimal studentRevenue, decimal otherRevenue, decimal refunds, decimal expenses) =>
        studentRevenue + otherRevenue - refunds - expenses;
}
