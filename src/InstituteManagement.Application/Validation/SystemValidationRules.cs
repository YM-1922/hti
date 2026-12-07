namespace InstituteManagement.Application.Validation;

public static class SystemValidationRules
{
    private static readonly HashSet<string> PhotoExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".jpg", ".jpeg", ".png", ".webp" };
    private static readonly HashSet<string> DocumentExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx" };

    public static bool IsAllowedStudentPhoto(string? fileName, long sizeBytes) =>
        sizeBytes is > 0 and <= 5 * 1024 * 1024 && PhotoExtensions.Contains(Path.GetExtension(fileName ?? string.Empty));

    public static bool IsAllowedStudentDocument(string? fileName, long sizeBytes) =>
        sizeBytes is > 0 and <= 10 * 1024 * 1024 && DocumentExtensions.Contains(Path.GetExtension(fileName ?? string.Empty));

    public static bool IsValidPositiveAmount(decimal amount) => amount > 0;

    public static bool AreValidGradeMarks(decimal? practical, decimal? theoretical, decimal maximum) =>
        practical.HasValue && theoretical.HasValue && maximum >= 0 && practical.Value >= 0 &&
        theoretical.Value >= 0 && practical.Value + theoretical.Value <= maximum;
}
