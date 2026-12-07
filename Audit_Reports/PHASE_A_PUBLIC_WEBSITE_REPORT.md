# Phase A – Public Institute Website Report

**Project:** `D:\hti`  
**Date:** 2026-12-08  
**Status:** Implemented in code; database migration and browser verification remain pending.

## Pages and Routes Created

The site uses a separate public layout and a responsive Arabic RTL navigation. The internal dashboard remains available at `/dashboard` and retains its existing authorization requirement.

| Route | Page |
|---|---|
| `/` | Public homepage with institute identity, editable hero/about text, departments, approved faculty, latest announcements, and contact entry point |
| `/about` | Institute overview, history, vision, mission, objectives, and values |
| `/departments` | Active academic departments and descriptions from institute records |
| `/faculty` | Public profiles explicitly approved for publication |
| `/news` | Published announcements for the general audience |
| `/news/{id:int}` | Published announcement details |
| `/contact` | Verified contact information when configured and a validated contact form |
| `/Account/Login` | Existing login experience |
| `/dashboard` | Existing protected internal home dashboard |

Every public navigation destination above has a route. The public site does not display internal dashboard navigation. News is published through the existing `/public-relations` management module; department names and descriptions continue to use `/academic-affairs`.

## Components, Entities, and Content Management

- Added `PublicLayout.razor` and `public-site.css` for the separate public experience, mobile menu, RTL styling, responsive sections, cards, forms, and footer.
- Added public home, about, departments, faculty, news listing/details, and contact Razor pages.
- Reused `Department` records for department names/descriptions, existing `PublicAnnouncement` records for published news, and existing `SystemSetting` records for editable institutional content. Public announcement queries are limited to published items whose target audience is `All`.
- Added `PublicFacultyProfile` with a publication approval flag. Only explicitly published profiles are returned publicly. The public model includes name, academic title, specialization, biography, and department; employee phone, email, salary, identity, and account data are not queried for the public listing.
- Added `PublicContactMessage` to retain submitted contact requests for administrator follow-up. The admin-only inbox shows the most recent 200 messages and allows marking them handled.
- Added `/admin/public-content`, protected by `SuperAdminOnly`. It edits allowlisted public-site settings, manages approved faculty profiles, and reviews contact messages. Existing role-protected modules manage department descriptions and announcements rather than duplicating those workflows.
- Public facts that were not available in the project (history, vision, mission, contact address/phone/email/hours) are blank or clearly marked as not configured. They are not invented. The generic homepage introduction is editable.
- Added `PublicSiteValidationRules` for contact fields and a strict allowlist of editable setting keys.

## Database Migration

Added migration `20261207224416_AddPublicWebsiteContent` to create `Public_Faculty_Profiles` and `Public_Contact_Messages`, their indexes, and a nullable department foreign key with `SET NULL` behavior. Existing records and tables are not modified by the forward migration.

The SQL was generated and reviewed at `Audit_Reports/PUBLIC_WEBSITE_MIGRATION.sql`. The script creates the two tables and indexes; it contains no destructive operation in its forward path. The migration has **not** been applied because the configured SQL Server was unavailable. Apply it only to the verified target database after a verified backup. The migration's `Down` method drops these newly created tables, so do not use rollback against a database that contains messages or faculty profiles.

## Authorization and Privacy

- `/admin/public-content` has server-side `SuperAdminOnly` route authorization.
- Public pages use projection DTOs and database filters; unpublished faculty and non-general-audience or unpublished announcements are excluded.
- The contact form validates name, email, subject, and message length in both the UI model and server-side service before storage. The database-backed submission could not be exercised without a reachable database.
- Contact messages contain personal data. Only the super administrator UI displays them in this feature. A retention/deletion policy and anti-spam/rate-limit controls are not implemented yet.
- News and user-entered descriptions are rendered as encoded Razor text; they are not rendered as raw HTML.

## Files Changed or Added

- `src/InstituteManagement.Web/Components/Layout/PublicLayout.razor`
- `src/InstituteManagement.Web/Components/Pages/Public/Home.razor`
- `src/InstituteManagement.Web/Components/Pages/Public/About.razor`
- `src/InstituteManagement.Web/Components/Pages/Public/Departments.razor`
- `src/InstituteManagement.Web/Components/Pages/Public/Faculty.razor`
- `src/InstituteManagement.Web/Components/Pages/Public/News.razor`
- `src/InstituteManagement.Web/Components/Pages/Public/NewsDetails.razor`
- `src/InstituteManagement.Web/Components/Pages/Public/Contact.razor`
- `src/InstituteManagement.Web/Components/Pages/Admin/PublicContent.razor`
- `src/InstituteManagement.Web/Services/PublicSiteService.cs`
- `src/InstituteManagement.Web/wwwroot/css/public-site.css`
- `src/InstituteManagement.Web/Components/App.razor`, `_Imports.razor`, `NavMenu.razor`, `RedirectToLogin.razor`, `Home.razor`, login and internal navigation components
- `src/InstituteManagement.Domain/Entities/EnterpriseAdminEntities.cs`
- `src/InstituteManagement.Infrastructure/Persistence/InstituteDbContext.cs`
- `src/InstituteManagement.Infrastructure/Persistence/Configurations/CampusAndEnterpriseConfigurations.cs`
- `src/InstituteManagement.Infrastructure/Persistence/Migrations/20261207224416_AddPublicWebsiteContent.cs` and its designer/snapshot
- `src/InstituteManagement.Application/Validation/PublicSiteValidationRules.cs`
- `tests/InstituteManagement.UnitTests/PublicSiteValidationRulesTests.cs` and unit test project configuration
- `Audit_Reports/PUBLIC_WEBSITE_MIGRATION.sql`

## Verification Results

- `dotnet build .\InstituteManagement.sln --no-restore -m:1 -p:UseAppHost=false -v:minimal` — succeeded with 0 warnings and 0 errors.
- `dotnet test .\InstituteManagement.sln --no-build --no-restore -m:1 -v:minimal` — 32 discovered, 32 passed, 0 failed, 0 skipped.
- Production-mode HTTP smoke using a deliberately unreachable dummy SQL endpoint: `/`, `/about`, `/departments`, `/faculty`, `/news`, `/news/1`, `/contact`, and `/Account/Login` returned HTTP 200. `/dashboard` and `/admin/public-content` redirected anonymously to login (HTTP 302). This verifies route rendering and authorization redirects, not authenticated data workflows.
- The contact form, CMS save/publish operations, and faculty visibility against a real database were not integration-tested. The EF tool reported version 10.0.9 while the runtime is 10.0.15; migration generation worked, but the tooling should be aligned before deployment.
- The public sidebar/navigation styles use a responsive mobile menu and the existing internal sidebar remains separate. Browser automation could not reach the local app, so desktop, tablet, and mobile visual behavior, interactions, and RTL overflow were not visually verified.

## Remaining Limitations

1. Apply the migration to the intended database only after confirming its identity and backup. Then test CMS writes and contact message persistence.
2. Enter and verify official vision, mission, history, objectives, values, and public contact details with institute leadership.
3. Add real faculty profiles only with approval and confirmed names/titles/specializations. Configure staff responsible for publishing news and department descriptions.
4. Establish contact-message retention/deletion rules and add rate limiting or anti-spam protection before opening the form broadly.
5. Add safe faculty/news featured image management if desired; current public profiles and announcements do not expose image fields.
6. Complete browser QA at desktop, tablet, and mobile widths and test keyboard/focus/accessibility behavior.
7. Test authenticated content-management and role isolation with real test accounts against an isolated database.

## Summary

Phase A provides the public-facing Arabic-first website and a separate super-administrator content workflow while preserving the internal dashboard at `/dashboard`. Public pages use existing academic and announcement data where appropriate and expose faculty data only from approved public profiles. Build and unit tests pass. The work is not ready for production until the database migration, official content, anti-spam/retention controls, and browser/integration checks are completed.
