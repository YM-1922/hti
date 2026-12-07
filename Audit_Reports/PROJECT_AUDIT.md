# Project audit

## Scope and evidence

Reviewed the solution projects, web startup and login flow, Identity and EF Core registrations, `InstituteDbContext`, migrations, initializer, role/claims setup, route authorization, and the existing verification console. The solution targets .NET 10. The configured database is `InstituteManagementDB` on `.` + `SQLEXPRESS` using Windows authentication and `TrustServerCertificate=True`. No application secrets are included in this report.

## Findings

- The login form posts to `/auth/login`, a server endpoint that issues the Identity cookie. Its Blazor `@onsubmit` handler only set `_submitting = true`. Blazor intercepts event-bound form submission by default; this handler neither submitted the form nor awaited an authentication request. The submit button then became disabled indefinitely. Removed the event handler and its permanent loading state so the browser performs the intended native POST.
- `/auth/login` looks up users by email or username, rejects missing/inactive accounts, verifies passwords with `SignInManager`, and issues the cookie through Identity. It logs successful login audit events and redirects to `/` or a supplied relative return URL. Invalid login returns a generic message. This handler currently returns the same generic message for other Identity sign-in failures.
- The home route requires authentication. Role/department authorization policies are registered, and the custom claims factory adds `FullName` and `DepartmentScope` to standard Identity claims.
- Infrastructure registers one `IDbContextFactory<InstituteDbContext>` and a scoped context from that factory. Identity stores use that context. The application reads `DefaultConnection` from configuration; the verification console independently hardcodes the same connection string, so it can drift.
- Startup runs EF migrations and seeds roles, reference data, and default users. The seed helper ignores failed user/role creation results and does not reconcile roles or active status on existing users.
- Six roles are defined: SuperAdmin, Dean, DepartmentManager, Employee, AcademicStaff, Student. The initializer seeds nine user accounts across four roles; it seeds no Student-role account. The login help lists six but omits three employee accounts.
- Two migrations exist. No schema change was needed for the login fix. EF migration status could not be checked against SQL Server.
- The existing verification console is an integration harness, not an isolated authentication test suite. It initializes/migrates the configured database, writes broad test data, and issues raw cleanup deletes. It was not run because SQL Server was unreachable. Do not run it against valuable data without reviewing its cleanup behavior first.

## Blocked checks

Direct `sqlcmd` connection to `.` + `SQLEXPRESS` failed with an instance/network lookup error. Therefore actual database name, schema, migration state, user/role rows, account statuses, profiles, constraints, and persistence cannot be confirmed. See `FINAL_TEST_REPORT.md`.
