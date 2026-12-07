/* Read-only SQL Server checks. Run against InstituteManagementDB after confirming
   the target server. This script reports identifiers and status only; it never
   selects password hashes or changes data. */
SELECT DB_NAME() AS ActualDatabaseName, @@SERVERNAME AS ActualServerName;

SELECT MigrationId, ProductVersion
FROM dbo.__EFMigrationsHistory
ORDER BY MigrationId;

SELECT name AS TableName
FROM sys.tables
WHERE name LIKE 'AspNet%'
ORDER BY name;

/* Account inventory for addresses declared by DbInitializer. */
SELECT u.Id AS UserId, u.Email, u.UserName, u.EmailConfirmed,
       u.LockoutEnd, u.AccessFailedCount,
       CASE WHEN u.PasswordHash IS NULL THEN 0 ELSE 1 END AS HasPasswordHash,
       u.FullName, u.DepartmentScope, u.IsActive,
       STRING_AGG(r.Name, ', ') AS Roles
FROM dbo.AspNetUsers AS u
LEFT JOIN dbo.AspNetUserRoles AS ur ON ur.UserId = u.Id
LEFT JOIN dbo.AspNetRoles AS r ON r.Id = ur.RoleId
WHERE u.Email IN (
 'admin@hti.edu.eg','dean@hti.edu.eg','studentaffairs@hti.edu.eg',
 'finance@hti.edu.eg','control@hti.edu.eg','academic@hti.edu.eg',
 'pr@hti.edu.eg','marketing@hti.edu.eg','youth@hti.edu.eg'
)
GROUP BY u.Id, u.Email, u.UserName, u.EmailConfirmed, u.LockoutEnd,
         u.AccessFailedCount, u.PasswordHash, u.FullName, u.DepartmentScope, u.IsActive
ORDER BY u.Email;

/* All roles and all duplicate email/username values. */
SELECT r.Name AS RoleName, COUNT(ur.UserId) AS AssignedUsers
FROM dbo.AspNetRoles AS r
LEFT JOIN dbo.AspNetUserRoles AS ur ON ur.RoleId = r.Id
GROUP BY r.Name ORDER BY r.Name;

SELECT NormalizedEmail, COUNT(*) AS DuplicateCount
FROM dbo.AspNetUsers
WHERE NormalizedEmail IS NOT NULL
GROUP BY NormalizedEmail HAVING COUNT(*) > 1;

SELECT NormalizedUserName, COUNT(*) AS DuplicateCount
FROM dbo.AspNetUsers
WHERE NormalizedUserName IS NOT NULL
GROUP BY NormalizedUserName HAVING COUNT(*) > 1;

/* Dangling role links and foreign-key inventory. */
SELECT ur.UserId, ur.RoleId
FROM dbo.AspNetUserRoles AS ur
LEFT JOIN dbo.AspNetUsers AS u ON u.Id = ur.UserId
LEFT JOIN dbo.AspNetRoles AS r ON r.Id = ur.RoleId
WHERE u.Id IS NULL OR r.Id IS NULL;

SELECT fk.name AS ForeignKeyName, OBJECT_SCHEMA_NAME(fk.parent_object_id) AS SchemaName,
       OBJECT_NAME(fk.parent_object_id) AS TableName, fk.is_disabled AS IsDisabled
FROM sys.foreign_keys AS fk
ORDER BY SchemaName, TableName, ForeignKeyName;

/* Identity stores no application authentication-session table by default;
   cookie sessions are client-held and protected by ASP.NET Core Data Protection. */
