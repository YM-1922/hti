using InstituteManagement.Application.Validation;
using Xunit;

namespace InstituteManagement.UnitTests;

public class PhaseThreeValidationRulesTests
{
    [Theory]
    [InlineData("report.pdf", 1024, true)]
    [InlineData("photo.JPG", 2048, true)]
    [InlineData("script.exe", 100, false)]
    [InlineData("../secret.pdf", 100, false)]
    [InlineData("empty.csv", 0, false)]
    [InlineData("large.pdf", 20 * 1024 * 1024 + 1, false)]
    public void Managed_file_rule_rejects_unsafe_name_type_or_size(string name, long size, bool expected) =>
        Assert.Equal(expected, PhaseThreeValidationRules.IsManagedFileAllowed(name, size));

    [Theory]
    [InlineData("General", true)]
    [InlineData("Finance", true)]
    [InlineData("Academic", true)]
    [InlineData("Student", true)]
    [InlineData("../../outside", false)]
    [InlineData("", false)]
    public void File_category_rule_allows_only_known_categories(string category, bool expected) =>
        Assert.Equal(expected, PhaseThreeValidationRules.IsSafeFileCategory(category));

    [Fact]
    public void Net_balance_subtracts_refunds_and_expenses_once() =>
        Assert.Equal(735m, PhaseThreeValidationRules.CalculateNetBalance(1000m, 250m, 100m, 415m));
}
