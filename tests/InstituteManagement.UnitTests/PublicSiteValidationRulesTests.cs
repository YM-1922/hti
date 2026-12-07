using InstituteManagement.Application.Validation;
using Xunit;

namespace InstituteManagement.UnitTests;

public class PublicSiteValidationRulesTests
{
    [Theory]
    [InlineData("أحمد محمد", "ahmed@example.org", "استفسار", "أرغب في معرفة المزيد عن الأقسام.", true)]
    [InlineData("أ", "ahmed@example.org", "استفسار", "رسالة مناسبة للطول.", false)]
    [InlineData("أحمد", "not-an-email", "استفسار", "رسالة مناسبة للطول.", false)]
    [InlineData("أحمد", "ahmed@example.org", "س", "رسالة مناسبة للطول.", false)]
    [InlineData("أحمد", "ahmed@example.org", "استفسار", "قصيرة", false)]
    public void ContactForm_ValidatesRequiredFieldsAndLengths(string name, string email, string subject, string message, bool expected) =>
        Assert.Equal(expected, PublicSiteValidationRules.IsValidContact(name, email, subject, message));

    [Theory]
    [InlineData("PublicSite.Vision", true)]
    [InlineData("PublicSite.ContactEmail", true)]
    [InlineData("ConnectionStrings__DefaultConnection", false)]
    [InlineData("ArbitrarySetting", false)]
    public void PublicContentEditor_OnlyAcceptsAllowlistedSettings(string key, bool expected) =>
        Assert.Equal(expected, PublicSiteValidationRules.IsEditableContentKey(key));
}
