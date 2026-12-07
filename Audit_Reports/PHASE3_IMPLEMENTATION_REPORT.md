# Phase 3 – Missing Features Completion Plan and Implementation Report

## Initial Prioritized Checklist

| Priority | Workstream | Initial status | Dependency / effort |
|---|---|---|---|
| 1 | Security and data integrity | Current-source secret removal, auth lockout/CSRF, protected student endpoints already implemented. Production credential still needs rotation by the host owner; database state unavailable. | External account action; cannot safely rotate or inspect without hosting access. |
| 2 | File management and private storage | Missing as a general module; student upload paths still use web-root storage. | New tables + private storage + role/owner-protected routes; high. |
| 3 | Backup and recovery | No application workflow. Provider docs support MSSQL backup/download/restore via control panel; no provider API is documented for an app-driven job. | Document and expose safe operator instructions; do not implement database restore in the app. |
| 4 | Unified finance | Student payments and expense module exist; non-student revenue and consolidated net/outstanding report are missing. | Reuse payment/expense ledgers; add separate non-student revenue ledger and report; medium. |
| 5 | Student/employee imports | Student preview/confirmed import exists. Employee import/history is not implemented. | Inspect employee identity model and require isolated test DB before writes; medium/high. |
| 6 | Academic management | Departments, courses, terms, sections, enrollment, timetables, attendance exist. Explicit Program model/import and full workflow verification are not established. | Reuse existing academic structures; high and DB-dependent. |
| 7 | Exams and grades | Exam naming, import preview/history, overwrite prompt and audit support exist. | Regression review; add only gaps that can be safely verified. |
| 8 | Notifications and account lifecycle | Notifications, Identity account creation, activation, role assignment and admin password reset exist. Email/SMS recovery provider is not configured. | Avoid claiming external delivery; medium. |
| 9 | Reports and administration | Existing reports/exports and user/audit/settings pages exist; unified finance report and safe file/backup operations are missing. | Reuse services and add routes/pages; medium. |
| 10 | Automated verification | Unit test project exists. | Add calculations, validation, storage/authorization tests; no production DB. |

## Implementation Log

### Completed in this workspace

| Area | Delivered | Verification / limitation |
|---|---|---|
| Private file management | Authenticated file library, owner-based access (SuperAdmin can administer), safe content-type checks, 20 MB limit, SHA-256 metadata, version history, archive, audit events, and protected preview/download. New student photos/documents use private storage; existing web-root paths remain resolvable for migration compatibility. | Source and full solution build reviewed. Database-backed authorization and uploads are not integration-tested because no isolated SQL database is available. Legacy upload files still need an operator-managed migration to private storage. |
| Other institute revenue | Separate category and transaction ledger with add/edit/cancel, reference fields, date filters and audit events. | Compiled; live write/read not run. |
| Unified finance report | Date and student scope filters; student collection, other revenue, refunds, expenses, current outstanding student fees, net balance, category lines; CSV export protected by financial-affairs policy. Department/year scoped totals explicitly exclude non-student revenue and expenses because those ledgers do not carry that allocation. | Calculation rules tested. No fiscal data available to compare against production totals. |
| Backup operations | SuperAdmin-only operations page links to provider MSSQL backup/restore and site-backup instructions. It explicitly does not claim to create or verify a backup. | MonsterASP docs describe control-panel workflows; no application backup API or hosting credentials were available. |
| Existing features reused | Student import preview/confirm, expenses, exam names and grade import history, notification center, account lifecycle, academic tables and general exports were already present from earlier phases. | Avoided adding a second import or duplicate academic/notification workflow. Employee import and explicit Program entity remain open items pending model and data-owner confirmation. |
| Automated checks | Added Phase 3 file-category, filename/extension/size and net-balance unit cases. | 45 unit tests passed. Full solution build succeeded. Package vulnerability metadata lookup emitted NU1900 because NuGet network access was unavailable; packages restored from local cache. |

### Database artifacts and rollout

- Added migration `20261207230937_PhaseThreeManagedFilesAndOtherRevenue` for managed file/version metadata and other-revenue categories/transactions.
- Generated reviewable SQL in `Audit_Reports/PHASE3_MIGRATION.sql` from the prior public-content migration to this one.
- No migration was applied and no production database was contacted. Create and verify a provider backup first, confirm the target database, review the SQL, then apply it using the provider-supported process. After deployment, configure a persistent private `FileStorage:RootPath` outside `wwwroot` and a separate persistent Data Protection key path.
- Rotate the historically exposed database credential in the hosting control panel and deploy a new secret through environment configuration; source cleanup does not revoke the old credential.

### Remaining work outside this workspace

- Verify a real database backup and migration on an isolated copy; smoke-test financial totals against approved fixtures.
- Rotate the production credential and configure private persistent file/key paths on the host.
- Confirm employee-import fields and whether programs need a separate entity; implement against an isolated database with explicit data-owner approval.
- Configure and verify email/SMS delivery if required. Current notification persistence is not proof of external delivery.
- Perform authenticated browser QA after deployment, including owner/admin file access, mobile layout, finance workflow and CSV download.
- Confirm MonsterASP plan-level backup coverage in the account. The application does not invoke or restore provider backups.
