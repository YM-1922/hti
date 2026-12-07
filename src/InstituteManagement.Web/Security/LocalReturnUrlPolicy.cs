namespace InstituteManagement.Web.Security;

public static class LocalReturnUrlPolicy
{
    public static bool IsLocal(string? returnUrl) =>
        !string.IsNullOrWhiteSpace(returnUrl) &&
        (returnUrl.StartsWith("~/", StringComparison.Ordinal) ||
         (returnUrl[0] == '/' &&
          (returnUrl.Length == 1 || (returnUrl[1] != '/' && returnUrl[1] != '\\'))));
}
