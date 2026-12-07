# UI and functional enhancement report

## Implemented

- Removed the language switch from the header and force Arabic direction/language preference on load while retaining the existing internal localization code.
- Renamed the administrative navigation and page title to **الأمين العام**.
- Made Student Affairs, Academic Affairs, and Financial Affairs summary cards navigate to or filter the relevant existing lists/tabs.
- Added exam-list search across course code/name, exam type, section, and exam date.
- Added an authorized, exam-specific Excel grade template and a preview/confirmation workflow. Preview validates the selected exam ID, student code, duplicate codes in the workbook, numeric/ranged marks, department/year compatibility, section enrollment, and pre-existing grades. Existing grades are skipped by default and can only be replaced after explicitly enabling the update option. Saves use a database transaction and record an audit event.
- Reused the existing responsive table wrappers and shared design system.

## Existing functionality confirmed by code inspection

- Student and administrative employee create/edit forms already exist.
- Student and faculty portals already exist. The student portal fetches the student by the authenticated account's linked user ID.
- Excel support already exists for student import and exports; the new grade import reuses the installed ClosedXML package.
- Existing EF model includes a unique `(ExamId, StudentId)` constraint for grade rows.

## Phase 1 baseline (superseded where covered by Phase 2 below)

- No new database migration was created. The current model has no general expense entity, no exam-name field independent of its course/type, and no grade-import history entity. Therefore the requested expenses module, free-form exam name persistence, and durable import history are not implemented.
- The new grade import presents an in-session preview but does not persist a preview/import batch history. It revalidates records at commit and writes grades transactionally.
- Student Excel import remains the existing direct import flow; a preview/confirm workflow and import history for it are not included.
- This repository has no automated test project using a test framework. `dotnet test` exits successfully but discovers no tests. SQL Server was unavailable, so no database-backed or browser end-to-end test was possible.
- A full language sweep of every legacy English enum value/message, account lifecycle/password reset, faculty-specific record scoping, generic file recovery/backup, and department/stage/date financial filters remains outstanding.

## Verification

- `dotnet build .\InstituteManagement.sln --no-restore -m:1 -p:UseAppHost=false -p:OutputPath=D:\hti\_verification_build\`: passed, all five projects, zero warnings and errors.
- `dotnet test .\InstituteManagement.sln --no-build --no-restore -m:1`: exit code 0, no tests discovered or executed.
- `dotnet ef migrations list`: found the two source migrations; database access failed, so applied/pending status could not be determined. The EF tools are older than the runtime.
- No production database connection, writes, migrations, or data changes were performed.


## Phase 2 – implementation update (2026-12-07)

### Implemented

- Added expense categories and institute expenses with unique transaction numbers, positive-amount validation, category/date indexes, responsible/created-by metadata, cancellation that preserves the record, audit logging, summary totals from database rows, category distribution, search/date/category filters, pagination, and Excel export. Added `/financial-expenses`; category management is restricted to SuperAdmin/DepartmentManager in the UI and financial write operations run through the finance service.
- Added a nullable independent `Exam_Name` field to exam records and surfaced it in exam entry, search, filters, and lists while preserving old exam rows and grade foreign keys.
- Added permanent grade import batch and row records. Grade import remains preview-first and revalidates before transactional commit; existing grades are skipped unless overwrite is explicitly selected. Batch history records row-level success, skip, update, and error details. Added `/exam-import-history`, file/exam/uploader/date filtering, batch details, and protected Excel report export.
- Added student Excel preview and explicit confirmation. Preview does not write to the database; it checks required fields, duplicate student codes and National IDs, department, stage/year, and existing records. Confirmed rows are committed transactionally with an audit event and row-level results.
- Limited the AcademicStaff portal’s sections, timetables, supervised training, attendance writes, and attendance exports to the logged-in staff member’s linked assignments. Existing student self-service lookup remains linked to the authenticated student account.
- Kept the responsive shared sidebar fixed on desktop across routes, with the existing mobile slide-in menu/backdrop behavior. Added the expense and import-history pages using responsive table/filter components.
- Production startup no longer applies EF migrations automatically. Automatic migration application is limited to Development and can be disabled with `Database:ApplyMigrationsOnStartup`.

### New data model and migration

- New entities: `ExpenseCategory`, `InstituteExpense`, `GradeImportBatch`, and `GradeImportBatchRow`.
- New migration: `20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory`.
- Generated an idempotent SQL script at `Audit_Reports/PHASE2_MIGRATION.sql`. The Phase 2 `Up` migration adds one nullable column, creates new tables/indexes/constraints, and does not drop existing data. The script was reviewed but not executed. Earlier migrations are also represented in the generated idempotent script; deployment must first compare the production `__EFMigrationsHistory` with the source migrations.

### Verification

- `dotnet build .\InstituteManagement.sln --no-restore -m:1 -p:UseAppHost=false -p:BaseOutputPath=D:\hti\_phase2_tempout\`: passed, all five projects, 0 warnings and 0 errors.
- `dotnet test .\InstituteManagement.sln --no-build --no-restore`: exited successfully, but discovered and ran no tests. The `InstituteManagement.Verification` project is a console integration runner, not a test-framework project.
- `dotnet restore .\InstituteManagement.sln`: could not complete because this host's .NET SDK workload resolver directories are missing. The build used the already restored package assets.
- `dotnet ef migrations list`: listed all three source migrations. SQL Server `.\SQLEXPRESS` could not be reached, so applied/pending migration status remains unknown.
- No database migrations, integration writes, production connection changes, or production backup/restore actions were performed.

### Remaining limitations

- The hosting account/provider settings were not available to verify MonsterASP backup capabilities. No database or application backup job, restore workflow, or backup-success claim was added. Do not issue `BACKUP DATABASE` until the provider confirms support and access.
- Generic file management, private storage, file metadata/version recovery, backup-file handling, and secure authenticated download/delete endpoints remain unimplemented. Existing student document uploads still use the current web-root storage mechanism. Expense attachment metadata exists, but expense attachment upload/download is not wired into the page.
- Income management continues to use the existing student payments model. The Phase 2 work adds expense reporting but does not add a separate revenue transaction entity for non-student institute revenue. Finance reports do not yet include a single cross-ledger net balance/outstanding-payments report; existing payment reports remain available.
- Faculty and student authorization paths were code-reviewed but could not be exercised with direct HTTP requests because SQL Server was unavailable. A complete English-text sweep and device/browser-based responsive checks were not performed; the new pages use the Arabic shared UI patterns.
- No automated unit tests were added. The integration runner requires a reachable SQL Server and contains operations against the configured database, so it was not run against an unavailable instance.

### Manual deployment steps

1. Back up the production database using the hosting provider’s documented mechanism.
2. Inspect production `__EFMigrationsHistory` and compare it with the three source migrations. Do not execute the generated script until migration baseline and schema match are confirmed.
3. Review and apply only the required migration through the hosting-approved SQL deployment process; keep startup migration disabled in production.
4. Deploy the matching application build and verify expense list/export, exam-name search, grade-import history/export, student import preview, and staff/student authorization using production-safe test accounts.
5. Configure and verify provider-supported database and application-file backups separately before enabling any recovery workflow.

### Phase 2 files changed or created

- Application: `src/InstituteManagement.Application/DTOs/FinanceAndExamDtos.cs`, `src/InstituteManagement.Application/DTOs/StudentDtos.cs`, `src/InstituteManagement.Application/Interfaces/IServices.cs`.
- Domain: `src/InstituteManagement.Domain/Entities/AcademicEntities.cs`, `src/InstituteManagement.Domain/Entities/FinanceAndDocsEntities.cs`.
- Infrastructure: `src/InstituteManagement.Infrastructure/Persistence/Configurations/AcademicAndFinanceConfigurations.cs`, `src/InstituteManagement.Infrastructure/Persistence/Configurations/PhaseTwoConfigurations.cs`, `src/InstituteManagement.Infrastructure/Persistence/DbInitializer.cs`, `src/InstituteManagement.Infrastructure/Persistence/InstituteDbContext.cs`, `src/InstituteManagement.Infrastructure/Persistence/Migrations/20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory.cs`, its designer, and `src/InstituteManagement.Infrastructure/Persistence/Migrations/InstituteDbContextModelSnapshot.cs`; `src/InstituteManagement.Infrastructure/Services/ExportAndStorageServices.cs`, `FinanceAndExamServices.cs`, and `StudentAndAcademicServices.cs`.
- Web: `src/InstituteManagement.Web/Components/Layout/MainLayout.razor`, `NavMenu.razor`, `src/InstituteManagement.Web/Components/Pages/Dashboards/AcademicAffairs.razor`, `AcademicStaffPortal.razor`, `AdminOperations.razor`, `ExamsControl.razor`, `FinancialAffairs.razor`, `FinancialExpenses.razor`, `GradeImportHistory.razor`, `StudentAffairs.razor`, `Home.razor`, `src/InstituteManagement.Web/Program.cs`, `wwwroot/css/hti-theme.css`, `wwwroot/js/hti-ui.js`.
- Reports: `Audit_Reports/PHASE2_MIGRATION.sql` and this report.
