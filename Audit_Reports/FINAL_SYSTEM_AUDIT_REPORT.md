# Final System Audit Report

**Project:** Institute Management System (`D:\hti`)  
**Audit date:** 2026-12-07  
**Stack:** .NET 10, Razor Components, EF Core 10, SQL Server, ASP.NET Core Identity  
**Recommendation:** **Not ready for production**

## A. Executive Summary

At the time of the initial audit, the solution restored from locally cached NuGet packages, built cleanly, published for IIS, and had 23 passing unit tests. Follow-on Phase A work has now added the public site and raised the unit test count to 32; see `PHASE_A_PUBLIC_WEBSITE_REPORT.md`. Local HTTP smoke checks confirmed the public routes and the existing login/authorization checks. Several security and reliability defects were fixed during these audits.

Production readiness is blocked by a database credential that was previously committed and remains in Git history; it must be rotated. The live database and migration state could not be reached, so no live schema, identity, data, or workflow validation is claimed. Browser layout testing, role-by-role integration tests, backup/recovery verification, application of the new public-site migration, and several incomplete modules remain outstanding. No production database was modified.

## B. Feature Completion Matrix

| Area | Status | Evidence / remaining work |
|---|---|---|
| Authentication and login | Implemented and partially tested | Native form flow, antiforgery, lockout and local redirect checks fixed; no real account or password reset workflow tested. |
| Server authorization | Implemented but not fully tested | Route policies exist for listed staff/departments; no isolated multi-role integration suite or live accounts available. |
| Student profile and uploads | Partially implemented | Type/size validation and protected photo/document endpoints added; no isolated upload/download integration tests; deletion cleanup and file lifecycle need work. |
| Financial affairs and expenses | Partially implemented | Expense page, category/amount validations and migration added; no live ledger reconciliation, duplicate transaction test, full income/net ledger, or date/category/student report verification. |
| Exams, grades and import history | Partially implemented | Independent exam-name/import-history support and grade range checks added; no Excel end-to-end, overwrite-confirmation, duplicate import or live data tests. |
| Student and employee management/import/export | Partially implemented | Existing pages/services present; full import preview, partial failure, duplicate and employee workflow coverage not established. |
| Departments, programs, courses, attendance, timetables | Implemented in part / not fully verified | Related entities and screens exist in the codebase, but end-to-end behavior, search/filter/pagination and data correctness were not verified against a database. |
| Reports and exports | Implemented but not fully tested | Report/export routes and services exist; totals and exported contents were not compared with live records. |
| Notifications | Implemented but not fully tested | Read state and service calls exist; failure handling improved; recipient/event correctness and duplicate delivery need integration verification. |
| File management, backup and recovery | Partially implemented / external capability unverified | Student uploads protected; generic file versioning/recovery, complete deletion cleanup, and verified backups are not present. Hosting/database backup capability was not checked in the account. |
| Public institute website | Implemented but not fully verified | Phase A added Arabic-first routes, public content editing, announcement publishing, faculty publication approval, and contact intake. The migration is pending; see `PHASE_A_PUBLIC_WEBSITE_REPORT.md`. |
| Responsive, accessibility and Arabic QA | Not fully tested | Arabic RTL UI/assets/styles exist; desktop/tablet/mobile visual, keyboard, screen-reader and contrast checks were not performed. |
| Production configuration and publish | Implemented, pending host verification | Release publish generated IIS output; no Development settings or inline connection secret in publish; live hosting smoke test not run. |

## C. Pages and Routes Inventory

### Public or system routes

- `/Account/Login`
- `/Account/AccessDenied`
- `/Error`
- `/not-found`
- `/` — public institutional homepage
- `/about`
- `/departments`
- `/faculty`
- `/news`
- `/news/{id:int}`
- `/contact`
- `/dashboard` — authenticated internal dashboard

### Internal dashboards and modules

- Leadership/administration: `/dean`, `/admin-operations`, `/admin/users`, `/admin/roles`, `/admin/settings`, `/admin/audit-logs`
- Student affairs and portal: `/student-affairs`, `/students/{StudentId:int}`, `/student-portal`
- Academic: `/academic-affairs`, `/academic-staff`
- Finance: `/financial-affairs`, `/financial-expenses`
- Exams and grades: `/exams-control`, `/exam-import-history`
- Reports: `/reports`
- Departments: `/cafeteria`, `/it-department`, `/laboratories`, `/library`, `/public-relations`, `/marketing`, `/security`, `/youth-care`

Registration/password recovery routes were not found. The public pages are now implemented; see the Phase A report for verification limits.

## D. Bugs Discovered

| Severity | Finding | Root cause / scope |
|---|---|---|
| Critical | Production database credential had been committed in application settings and build-output settings. | Removing the value from current source does not remove it from Git history. Rotate it immediately and keep the replacement outside source control. |
| High | Student upload paths under `wwwroot` could be served as static files without checking record ownership. | Static file middleware bypassed record-level authorization. Direct `/uploads/students/**` access is now blocked and secured endpoints enforce ownership/department access. |
| High | Login redirect accepted arbitrary return URLs. | Unvalidated form input could create an external redirect. Local-only validation was added. |
| High | Login/logout forms lacked explicit antiforgery validation; logout endpoint was not explicitly authorized. | HTTP auth endpoints were callable without the intended form token. Tokens and endpoint validation were added. |
| High | Failed password attempts did not activate lockout. | Identity sign-in disabled lockout-on-failure and the account's lockout setting was not enabled. |
| High | Production startup previously coupled initialization/seeding to startup and contained demo credential behavior. | Risk of unsafe seed/migration behavior and known default credentials. Production initialization is skipped; development seeds require an explicitly configured strong password. |
| Medium | Student file type/size and finance/grade value validation were incomplete. | Inputs reached service/storage paths with insufficient centralized checks. Shared validation rules and service/page checks were added. |
| Medium | Data Protection keys used a hosting-incompatible default location on shared hosting. | User-profile/DPAPI persistence is not reliable for this host. A configurable persistent filesystem key ring path was added. |
| Medium | Logo and notification DB lookup failures could break page rendering when SQL was unavailable. | Exceptions escaped component initialization. Both now log and degrade gracefully. |
| High (fixed) | Requested public institutional website was missing at initial audit. | Phase A added the public experience and editable content workflow; migration and verified content setup remain pending. |

## E. Fixes Applied

- Removed inline database connection settings from tracked application and generated settings files. Production startup now requires `ConnectionStrings__DefaultConnection` and reports the key name only.
- Added explicit Identity lockout configuration (five failures, 15-minute lockout), enabled lockout-on-failure, and enabled lockout for existing accounts at login.
- Added a local return URL policy and local-only post-login redirect.
- Added antiforgery tokens to login/logout forms; auth endpoints validate them, and logout requires authorization.
- Removed visible demo/shared password guidance and stopped production startup from creating seed users or applying migrations. Development seed users now require a configured password of at least 12 characters.
- Hardened the verification console so database mutation requires explicit opt-in, a test connection whose database name ends in `_test` or `-test`, and an externally supplied strong test password.
- Blocked static access to student upload paths and added ownership/department-authorized endpoints for student photos and documents with path containment checks and safe content types.
- Added file extension/size validation for student photos and documents, positive-amount rules, and grade score bounds.
- Added persistent/configurable Data Protection key storage and ignored the local development key directory.
- Added graceful fallback behavior for logo and notification lookup failures.
- Added `tests/InstituteManagement.UnitTests`; the current suite contains 32 passing cases, including validation, return URL, and public contact/content-key rules.
- Added the public institute website in Phase A, including editable content, announcement publishing, faculty publication approval, contact intake, and an additive database migration. See the dedicated report.
- Added the forward-only Phase 2 migration for expense/exam/import-history changes and the generated SQL artifact. It was inspected and not applied to any database.
- Excluded `appsettings.Development.json` from publish output.

## F. Security Audit

- **Authentication:** ASP.NET Core Identity remains the password hashing/authentication mechanism. Login route responded successfully in local production-mode smoke check. Real credentials and account states were not available for verification.
- **Lockout and CSRF:** code fixes applied; unauthenticated login POST without an antiforgery token returned HTTP 400 locally.
- **Redirect safety:** local-only return URL policy has unit tests.
- **Authorization:** internal root redirected to login (HTTP 302); student API also redirected to login (HTTP 302). Department policies and role claims are present in code. Actual cross-role/data-isolation scenarios require accounts and an isolated database and remain unverified.
- **Uploads:** `/uploads/students/1/photo` returned HTTP 404; protected API route redirected anonymous access to login. Authenticated ownership checks were inspected in code, not integration-tested.
- **Secret handling:** no inline password setting was found in current source settings, Debug/Release settings, or publish output. A secret was committed historically; rotate it and treat it as compromised. Do not rely on source removal alone.
- **Data protection:** configure a private, writable, persistent key directory outside `wwwroot` on the host and ensure it survives app restarts.

## G. Database Audit

- EF model and migrations were inspected at source level. The migration list includes InitialCreate, database views/procedures, and Phase 2 expense/exam/import-history changes.
- The Phase 2 migration is additive/forward-only in the reviewed operations; no `DROP`, `DELETE`, or `TRUNCATE` operation was found. Its SQL is in `Audit_Reports/PHASE2_MIGRATION.sql`.
- No migration was applied. The configured local SQL Server instance was unreachable, so applied/pending migration state, schema, constraints, accounts, rows, and data integrity remain unknown.
- The verification console now refuses to mutate a database unless explicit test-only guards are supplied. Do not point it at production.
- Production should run a reviewed migration script only after a verified backup and target database confirmation.

## H. Test Results

| Check | Result |
|---|---|
| Restore | Successful using the local NuGet package cache as the source; external package network access was not needed. |
| Build | `dotnet build .\InstituteManagement.sln --no-restore -m:1 -p:UseAppHost=false -p:BaseOutputPath=D:\hti\_final_audit_build\ -v:minimal` — succeeded, 0 warnings, 0 errors. |
| Unit tests | Latest Phase A run: `dotnet test .\InstituteManagement.sln --no-build --no-restore -m:1 -v:minimal` — 32 discovered, 32 passed, 0 failed, 0 skipped. |
| Release publish | `dotnet publish .\src\InstituteManagement.Web\InstituteManagement.Web.csproj --no-restore -c Release -o D:\hti\_final_audit_publish -p:UseAppHost=false -m:1 -v:minimal` — succeeded. IIS module and in-process hosting config present; development settings and inline connection password absent. |
| HTTP smoke | Local Production-mode app with an unreachable dummy SQL endpoint: login 200; `/` 302 to login; student static upload 404; anonymous student API 302 to login; login POST missing antiforgery token 400. This is a route/security smoke check, not a database-backed workflow test. |
| EF/database checks | Migration source/SQL reviewed. Live database connection unavailable; migration application state and schema checks blocked. |
| Browser workflows | Browser tool could not reach local loopback. UI clicks, responsive rendering, and authenticated flows remain unverified. |

## I. Responsive and Browser QA

Automated browser rendering was unavailable because the browser environment could not reach the local loopback application. HTTP responses were checked directly as listed above. Desktop, tablet, and mobile visual layouts, navigation interactions, RTL overflow, keyboard navigation, focus states, screen-reader names, and contrast remain unverified and need manual/browser QA against a reachable deployment or local browser session.

Code inspection confirms the sidebar uses fixed positioning with full viewport height; on narrow screens it remains fixed and opens as an off-canvas drawer. Its visual behavior across actual device sizes still needs browser verification.

## Phase 3 Update (2026-12-08)

- Added private managed-file storage and metadata, version history, archive, ownership checks, protected previews/downloads and audit events. New student photo/document uploads use storage outside `wwwroot`; legacy paths remain readable through a contained compatibility resolver.
- Added a separate institute-revenue ledger and a unified financial report with date/student scope filters, outstanding fees and CSV export. Scoped reports omit non-student revenue and expenses when department/year is selected because those ledgers have no department/year allocation.
- Added a SuperAdmin backup instruction page for provider control-panel operations. It does not trigger, inspect, or restore backups; the host account and provider API were unavailable.
- Added migration `20261207230937_PhaseThreeManagedFilesAndOtherRevenue` and `PHASE3_MIGRATION.sql`. This is a generated artifact only; it was not applied to any database.
- Current verification: `dotnet build InstituteManagement.sln --no-restore -m:1` succeeded (one NU1900 warning because NuGet vulnerability metadata could not be reached); `dotnet test tests/InstituteManagement.UnitTests/InstituteManagement.UnitTests.csproj --no-build --no-restore` passed 45/45. No production DB data or hosting settings were accessed.
- Outstanding production actions: create/verify a host backup, review and apply the SQL against the confirmed database, configure persistent private file/Data Protection paths, rotate the historically exposed credential, verify application flows in a browser, and arrange email/SMS delivery if required.

## J. Deployment Readiness

- Release output targets `net10.0`, includes `AspNetCoreModuleV2` IIS configuration with in-process hosting, and excludes `appsettings.Development.json`.
- MonsterASP documentation lists IIS/ASP.NET Core and current .NET versions. Confirm the selected hosting plan's installed .NET 10 runtime before upload.
- Set `ASPNETCORE_ENVIRONMENT=Production` and `ConnectionStrings__DefaultConnection` in the hosting control panel. The database connection must use the provider's connection string for the selected hosting plan.
- Set `DataProtection__KeysPath` to a writable private path outside `wwwroot`, persist it across app restarts, and check directory permissions.
- Rotate the historically committed SQL credential before any production deployment. Do not deploy the old credential.
- Confirm backup availability and create/verify a backup before applying the reviewed migration. This audit did not create or verify a backup, access the hosting account, or deploy.
- Provide a secure, auditable first-admin provisioning process because production startup no longer creates demo/default users.

MonsterASP references: [supported technologies](https://help.monsterasp.net/getting-started/first-steps/supported-technologies), [environment variables](https://help.monsterasp.net/websites/configuration/environment-variables), [SQL connection strings](https://help.monsterasp.net/databases/mssql/connection-string), [Data Protection keys](https://help.monsterasp.net/websites/configuration/data-protection-keys), [hosting model](https://help.monsterasp.net/websites/configuration/hosting-model).

## K. Remaining Work and Risks

1. Rotate the exposed database credential and ensure the replacement is not committed; historical Git copies remain sensitive.
2. Connect to the intended production/test database read-only first; verify database identity, schema, migration state, indexes/constraints, users/roles, and representative data. Then review backup and forward migration execution with the owner.
3. Populate the public site with institution-verified vision, mission, history and contact details; apply the reviewed website migration after a verified backup.
4. Add authenticated integration tests for role isolation, student ownership, finance transactions, exam imports/overwrites, uploads, notifications, and representative CRUD flows using an isolated test database.
5. Verify the Phase 3 financial ledger, duplicate transaction protections, filtering/report reconciliation, managed-file lifecycle, import-history gaps and provider backup/recovery process on an isolated deployment.
6. Run browser QA at desktop/tablet/mobile sizes with representative authorized accounts; test Arabic RTL, navigation, keyboard access, contrast and accessibility names.
7. Verify the host's .NET 10 runtime, connection settings, private key path permissions, persistent storage and backup policy; smoke-test after deployment.
8. Review currently incomplete module workflows, filters, pagination, loading/error states, and admin provisioning with real test data before release.

## L. Final Recommendation

**Not ready for production.** The latest source builds successfully and all 45 unit tests pass. The historically exposed database credential must be rotated, migrations and host/database state remain unverified, and role-specific workflows, actual backups, and responsive browser QA still need verification. Complete those checks before deployment.
