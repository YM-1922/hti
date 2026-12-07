using InstituteManagement.Application.Validation;
using InstituteManagement.Web.Security;
using Xunit;

namespace InstituteManagement.UnitTests;

public class SystemValidationRulesTests
{
    [Theory]
    [InlineData("student.JPG", 1024, true)]
    [InlineData("photo.webp", 1024, true)]
    [InlineData("payload.svg", 1024, false)]
    [InlineData("photo.jpg", 0, false)]
    [InlineData("photo.png", 5 * 1024 * 1024 + 1, false)]
    public void StudentPhotoPolicy_EnforcesExtensionAndSize(string name, long size, bool expected) =>
        Assert.Equal(expected, SystemValidationRules.IsAllowedStudentPhoto(name, size));

    [Theory]
    [InlineData("record.PDF", 1024, true)]
    [InlineData("scan.png", 1024, true)]
    [InlineData("payload.exe", 1024, false)]
    [InlineData("report.docx", 10 * 1024 * 1024 + 1, false)]
    public void StudentDocumentPolicy_EnforcesExtensionAndSize(string name, long size, bool expected) =>
        Assert.Equal(expected, SystemValidationRules.IsAllowedStudentDocument(name, size));

    [Theory]
    [InlineData("0", false)]
    [InlineData("-0.01", false)]
    [InlineData("0.01", true)]
    public void FinancialAmountPolicy_RejectsNonPositiveAmounts(string value, bool expected) =>
        Assert.Equal(expected, SystemValidationRules.IsValidPositiveAmount(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture)));

    [Theory]
    [InlineData("20", "30", "50", true)]
    [InlineData("50", "51", "100", false)]
    [InlineData("-1", "0", "100", false)]
    [InlineData("0", "0", "-1", false)]
    public void GradePolicy_ValidatesNonNegativeMarksAndMaximum(string practical, string theoretical, string maximum, bool expected) =>
        Assert.Equal(expected, SystemValidationRules.AreValidGradeMarks(
            decimal.Parse(practical, System.Globalization.CultureInfo.InvariantCulture),
            decimal.Parse(theoretical, System.Globalization.CultureInfo.InvariantCulture),
            decimal.Parse(maximum, System.Globalization.CultureInfo.InvariantCulture)));

    [Theory]
    [InlineData("/student-portal", true)]
    [InlineData("~/student-portal", true)]
    [InlineData("/", true)]
    [InlineData("//example.invalid", false)]
    [InlineData("/\\example.invalid", false)]
    [InlineData("https://example.invalid", false)]
    [InlineData("", false)]
    public void ReturnUrlPolicy_OnlyAllowsLocalDestinations(string? value, bool expected) =>
        Assert.Equal(expected, LocalReturnUrlPolicy.IsLocal(value));
}
