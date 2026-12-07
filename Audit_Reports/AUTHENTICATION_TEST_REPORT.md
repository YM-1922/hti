# Authentication test report

## Discovered from seed implementation (not confirmed against database)

The initializer declares these nine accounts, all active on initial creation and each assigned the listed role. The initializer source has one common seed-password literal, but this report omits it. It only assigns these values when creating a new account; existing database records may have different passwords, roles, or status. No seeded user-profile relationship is created by this helper.

| Account | Seed role | User ID / persisted status | Password check / session |
|---|---|---|---|
| admin@hti.edu.eg | SuperAdmin | Not queried | Not run |
| dean@hti.edu.eg | Dean | Not queried | Not run |
| studentaffairs@hti.edu.eg | DepartmentManager | Not queried | Not run |
| finance@hti.edu.eg | DepartmentManager | Not queried | Not run |
| control@hti.edu.eg | DepartmentManager | Not queried | Not run |
| academic@hti.edu.eg | AcademicStaff | Not queried | Not run |
| pr@hti.edu.eg | Employee | Not queried | Not run |
| marketing@hti.edu.eg | Employee | Not queried | Not run |
| youth@hti.edu.eg | Employee | Not queried | Not run |

The six defined roles are SuperAdmin, Dean, DepartmentManager, Employee, AcademicStaff, and Student. Student has no account in the initializer. Actual accounts may exceed or differ from this source list; database discovery is blocked.

## Executed tests

No account authentication tests were executed. The existing verification console checks only the admin seed password (and does so by directly specifying a credential), then tests unrelated application/database operations. It does not test every account, invalid passwords, cookie claims, authorized routes, or logout. It was not run.

**Results: 9 declared accounts; 0 authenticated; 0 database-confirmed.**
