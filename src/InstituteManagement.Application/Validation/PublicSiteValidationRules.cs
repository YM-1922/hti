using System.ComponentModel.DataAnnotations;

namespace InstituteManagement.Application.Validation;

public static class PublicSiteValidationRules
{
    private static readonly EmailAddressAttribute EmailValidator = new();

    public static bool IsValidContact(string? name, string? email, string? subject, string? message)
    {
        var cleanEmail = email?.Trim();
        return !string.IsNullOrWhiteSpace(name) && name.Trim().Length is >= 2 and <= 120 &&
               !string.IsNullOrWhiteSpace(cleanEmail) && cleanEmail.Length <= 254 && EmailValidator.IsValid(cleanEmail) &&
               !string.IsNullOrWhiteSpace(subject) && subject.Trim().Length is >= 3 and <= 180 &&
               !string.IsNullOrWhiteSpace(message) && message.Trim().Length is >= 10 and <= 4000;
    }

    public static bool IsEditableContentKey(string? key) => key is
        "PublicSite.HeroTitle" or "PublicSite.HeroText" or "PublicSite.AboutSummary" or "PublicSite.History" or
        "PublicSite.Vision" or "PublicSite.Mission" or "PublicSite.Objectives" or "PublicSite.Values" or
        "PublicSite.ContactAddress" or "PublicSite.ContactPhone" or "PublicSite.ContactEmail" or "PublicSite.ContactHours";
}
