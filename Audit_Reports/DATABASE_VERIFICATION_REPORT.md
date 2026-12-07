# Database verification report

## Result: blocked

Attempted a read-only connection to the configured SQL Server instance `.` + `SQLEXPRESS`, database `InstituteManagementDB`, using Windows authentication. The SQL client reported that the instance could not be located and the login timed out. No SQL query completed and no database data was changed.

Consequently, the actual database name, migrations, tables, accounts, roles, password-hash presence, relationships, duplicates, and orphan records remain unverified. The EF model uses ASP.NET Core Identity tables (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles` and related tables) plus institute domain tables; this is code-level evidence, not a live schema inspection.

`DATABASE_VERIFICATION.sql` contains read-only checks for execution once the instance is available. It intentionally does not return password hashes. Password validity must be verified through `UserManager.CheckPasswordAsync` with real credentials, never by exporting hashes.
