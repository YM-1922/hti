using InstituteManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;

namespace InstituteManagement.Web.Security;

public static class AppPolicies
{
    public const string SuperAdminOnly = "SuperAdminOnly";
    public const string LeadershipAccess = "LeadershipAccess";
    public const string StudentAffairsAccess = "StudentAffairsAccess";
    public const string FinancialAffairsAccess = "FinancialAffairsAccess";
    public const string AcademicAffairsAccess = "AcademicAffairsAccess";
    public const string ExamsControlAccess = "ExamsControlAccess";
    public const string AcademicStaffAccess = "AcademicStaffAccess";
    public const string PublicRelationsAccess = "PublicRelationsAccess";
    public const string MarketingAccess = "MarketingAccess";
    public const string YouthCareAccess = "YouthCareAccess";
    public const string SecurityAccess = "SecurityAccess";
    public const string LibraryAccess = "LibraryAccess";
    public const string LaboratoriesAccess = "LaboratoriesAccess";
    public const string ItDepartmentAccess = "ItDepartmentAccess";
    public const string CafeteriaAccess = "CafeteriaAccess";
    public const string StudentPortalAccess = "StudentPortalAccess";
}

public class DepartmentScopeRequirement : IAuthorizationRequirement
{
    public string[] AllowedScopes { get; }
    public string[] AllowedRoles { get; }

    public DepartmentScopeRequirement(string[] allowedScopes, params string[] allowedRoles)
    {
        AllowedScopes = allowedScopes;
        AllowedRoles = allowedRoles;
    }
}

public class DepartmentScopeHandler : AuthorizationHandler<DepartmentScopeRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        DepartmentScopeRequirement requirement)
    {
        if (context.User.IsInRole(AppRoles.SuperAdmin) || context.User.IsInRole(AppRoles.Dean))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        var roleMatch = requirement.AllowedRoles.Length == 0 ||
                        requirement.AllowedRoles.Any(r => context.User.IsInRole(r));

        if (!roleMatch) return Task.CompletedTask;

        var scopeClaim = context.User.FindFirst("DepartmentScope")?.Value;
        if (requirement.AllowedScopes.Length == 0 ||
            string.Equals(scopeClaim, "All", StringComparison.OrdinalIgnoreCase) ||
            (!string.IsNullOrWhiteSpace(scopeClaim) &&
             requirement.AllowedScopes.Contains(scopeClaim, StringComparer.OrdinalIgnoreCase)))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
