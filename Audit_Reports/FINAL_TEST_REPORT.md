# Final test report

## Changes

- Fixed the login form's intercepted native POST and permanent loading state in `src/InstituteManagement.Web/Components/Pages/Account/Login.razor`.
- Added read-only SQL verification queries and audit reports in this directory.

## Results

| Check | Result |
|---|---|
| `dotnet restore` | Not run separately |
| `dotnet build InstituteManagement.sln --no-restore -m:1` | Passed; all five projects built, 0 warnings, 0 errors |
| `dotnet test InstituteManagement.sln --no-build --no-restore -m:1` | Exit code 0, but discovered/executed no tests; verification project is a console integration harness, not a test SDK project |
| SQL Server verification | Blocked: `.` + `SQLEXPRESS` not found/reachable |
| Authentication end-to-end | Not run; database unavailable |
| Account source discovery | 9 initializer entries across 4 assigned roles; 0 confirmed against DB |

SQL verification and live authentication require a reachable SQL Server instance. No pass is claimed for checks that could not be executed.

## Local commands

From the repository root:

```powershell
dotnet restore .\InstituteManagement.sln
dotnet build .\InstituteManagement.sln
dotnet run --project .\src\InstituteManagement.Web\InstituteManagement.Web.csproj --launch-profile http
```

The configured profile listens on the project launch URL; confirm it is `http://localhost:5150` in `src/InstituteManagement.Web/Properties/launchSettings.json`. Ensure SQL Server Express and `InstituteManagementDB` are available first. The existing integration verification console is `dotnet run --project .\tests\InstituteManagement.Verification\InstituteManagement.Verification.csproj`; inspect its writes and cleanup before running against any database with data you need to preserve.
