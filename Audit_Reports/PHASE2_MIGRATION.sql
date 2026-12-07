IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [FullName] nvarchar(max) NOT NULL,
        [DepartmentScope] nvarchar(max) NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Audit_Logs] (
        [Audit_ID] bigint NOT NULL IDENTITY,
        [User_Id] nvarchar(450) NULL,
        [User_Name] nvarchar(150) NULL,
        [Action] nvarchar(80) NOT NULL,
        [Entity_Name] nvarchar(100) NOT NULL,
        [Entity_ID] nvarchar(80) NULL,
        [Details] nvarchar(max) NULL,
        [Ip_Address] nvarchar(50) NULL,
        [Created_At] datetime2 NOT NULL,
        CONSTRAINT [PK_Audit_Logs] PRIMARY KEY ([Audit_ID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Institute] (
        [Institute_ID] int NOT NULL IDENTITY,
        [Institute_Name] nvarchar(200) NOT NULL,
        [Institute_Name_En] nvarchar(200) NULL,
        [Address] nvarchar(250) NULL,
        [Phone] nvarchar(30) NULL,
        [Email] nvarchar(120) NULL,
        [Website] nvarchar(200) NULL,
        [Logo_Path] nvarchar(500) NULL,
        [Created_At] datetime2 NOT NULL,
        [Updated_At] datetime2 NOT NULL,
        CONSTRAINT [PK_Institute] PRIMARY KEY ([Institute_ID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Marketing_Campaigns] (
        [Campaign_ID] int NOT NULL IDENTITY,
        [Campaign_Name] nvarchar(200) NOT NULL,
        [Channel] nvarchar(100) NOT NULL,
        [Budget] decimal(12,2) NOT NULL,
        [Leads_Count] int NOT NULL,
        [Start_Date] date NOT NULL,
        [End_Date] date NULL,
        [Status] nvarchar(30) NOT NULL,
        [Notes] nvarchar(500) NULL,
        CONSTRAINT [PK_Marketing_Campaigns] PRIMARY KEY ([Campaign_ID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Public_Announcements] (
        [Announcement_ID] int NOT NULL IDENTITY,
        [Title] nvarchar(200) NOT NULL,
        [Content] nvarchar(max) NOT NULL,
        [Category] nvarchar(80) NOT NULL,
        [Target_Audience] nvarchar(80) NOT NULL,
        [Event_Date] date NULL,
        [Partner_Organization] nvarchar(150) NULL,
        [Is_Published] bit NOT NULL,
        [Created_At] datetime2 NOT NULL,
        CONSTRAINT [PK_Public_Announcements] PRIMARY KEY ([Announcement_ID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Support_Tickets] (
        [Ticket_ID] int NOT NULL IDENTITY,
        [Ticket_Code] nvarchar(30) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Category] nvarchar(80) NOT NULL,
        [Priority] nvarchar(20) NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        [Department_Name] nvarchar(120) NULL,
        [Requester_Name] nvarchar(150) NULL,
        [Description] nvarchar(max) NULL,
        [Created_At] datetime2 NOT NULL,
        [Resolved_At] datetime2 NULL,
        CONSTRAINT [PK_Support_Tickets] PRIMARY KEY ([Ticket_ID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [System_Notifications] (
        [Notification_ID] int NOT NULL IDENTITY,
        [User_Id] nvarchar(450) NULL,
        [Target_Role] nvarchar(80) NULL,
        [Title] nvarchar(200) NOT NULL,
        [Message] nvarchar(500) NOT NULL,
        [Notification_Type] nvarchar(30) NOT NULL,
        [Is_Read] bit NOT NULL,
        [Created_At] datetime2 NOT NULL,
        CONSTRAINT [PK_System_Notifications] PRIMARY KEY ([Notification_ID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [System_Settings] (
        [Setting_ID] int NOT NULL IDENTITY,
        [Setting_Key] nvarchar(100) NOT NULL,
        [SettingValue] nvarchar(max) NULL,
        [Description] nvarchar(250) NULL,
        [Updated_At] datetime2 NOT NULL,
        CONSTRAINT [PK_System_Settings] PRIMARY KEY ([Setting_ID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Youth_Activities] (
        [Activity_ID] int NOT NULL IDENTITY,
        [Activity_Name] nvarchar(200) NOT NULL,
        [Activity_Type] nvarchar(80) NOT NULL,
        [Activity_Date] date NOT NULL,
        [Location] nvarchar(150) NULL,
        [Supervisor_Name] nvarchar(150) NULL,
        [Max_Participants] int NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        CONSTRAINT [PK_Youth_Activities] PRIMARY KEY ([Activity_ID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Academic_Terms] (
        [Term_ID] int NOT NULL IDENTITY,
        [Institute_ID] int NOT NULL,
        [Academic_Year_Label] nvarchar(20) NOT NULL,
        [Semester_Name] nvarchar(20) NOT NULL,
        [Start_Date] date NULL,
        [End_Date] date NULL,
        [Is_Current] bit NOT NULL,
        CONSTRAINT [PK_Academic_Terms] PRIMARY KEY ([Term_ID]),
        CONSTRAINT [FK_Academic_Terms_Institute_Institute_ID] FOREIGN KEY ([Institute_ID]) REFERENCES [Institute] ([Institute_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Administration] (
        [Administration_ID] int NOT NULL IDENTITY,
        [Institute_ID] int NOT NULL,
        [Administration_Name] nvarchar(150) NOT NULL,
        [Administration_Code] nvarchar(50) NULL,
        [Head_Name] nvarchar(150) NULL,
        [Location] nvarchar(150) NULL,
        [Phone] nvarchar(30) NULL,
        [Email] nvarchar(120) NULL,
        [Created_At] datetime2 NOT NULL,
        [Updated_At] datetime2 NOT NULL,
        CONSTRAINT [PK_Administration] PRIMARY KEY ([Administration_ID]),
        CONSTRAINT [FK_Administration_Institute_Institute_ID] FOREIGN KEY ([Institute_ID]) REFERENCES [Institute] ([Institute_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Cafeteria] (
        [Cafeteria_ID] int NOT NULL IDENTITY,
        [Institute_ID] int NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Location] nvarchar(150) NULL,
        [Address] nvarchar(250) NULL,
        [Phone] nvarchar(30) NULL,
        [Email] nvarchar(120) NULL,
        CONSTRAINT [PK_Cafeteria] PRIMARY KEY ([Cafeteria_ID]),
        CONSTRAINT [FK_Cafeteria_Institute_Institute_ID] FOREIGN KEY ([Institute_ID]) REFERENCES [Institute] ([Institute_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Cleaning_Staff] (
        [Cleaning_ID] int NOT NULL IDENTITY,
        [Institute_ID] int NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Email] nvarchar(120) NULL,
        [Phone] nvarchar(30) NULL,
        [Salary] decimal(12,2) NOT NULL,
        [Hire_Date] date NULL,
        [Employment_Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Cleaning_Staff] PRIMARY KEY ([Cleaning_ID]),
        CONSTRAINT [CK_CleaningStaff_Salary] CHECK ([Salary] >= 0),
        CONSTRAINT [FK_Cleaning_Staff_Institute_Institute_ID] FOREIGN KEY ([Institute_ID]) REFERENCES [Institute] ([Institute_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Department] (
        [Dept_ID] int NOT NULL IDENTITY,
        [Institute_ID] int NOT NULL,
        [Dept_Code] nvarchar(30) NULL,
        [Dept_Name] nvarchar(150) NOT NULL,
        [Dept_Name_En] nvarchar(150) NULL,
        [Description] nvarchar(max) NULL,
        [Is_Deleted] bit NOT NULL,
        [Created_At] datetime2 NOT NULL,
        [Updated_At] datetime2 NOT NULL,
        CONSTRAINT [PK_Department] PRIMARY KEY ([Dept_ID]),
        CONSTRAINT [FK_Department_Institute_Institute_ID] FOREIGN KEY ([Institute_ID]) REFERENCES [Institute] ([Institute_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Library] (
        [Library_ID] int NOT NULL IDENTITY,
        [Institute_ID] int NOT NULL,
        [Library_Name] nvarchar(150) NOT NULL,
        [Location] nvarchar(150) NULL,
        CONSTRAINT [PK_Library] PRIMARY KEY ([Library_ID]),
        CONSTRAINT [FK_Library_Institute_Institute_ID] FOREIGN KEY ([Institute_ID]) REFERENCES [Institute] ([Institute_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Room] (
        [Room_ID] int NOT NULL IDENTITY,
        [Institute_ID] int NOT NULL,
        [Room_Number] nvarchar(30) NOT NULL,
        [Room_Type] nvarchar(20) NOT NULL,
        [Capacity] int NOT NULL,
        CONSTRAINT [PK_Room] PRIMARY KEY ([Room_ID]),
        CONSTRAINT [CK_Room_Capacity] CHECK ([Capacity] >= 0),
        CONSTRAINT [FK_Room_Institute_Institute_ID] FOREIGN KEY ([Institute_ID]) REFERENCES [Institute] ([Institute_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Security_Staff] (
        [Security_ID] int NOT NULL IDENTITY,
        [Institute_ID] int NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Email] nvarchar(120) NULL,
        [Phone] nvarchar(30) NULL,
        [Salary] decimal(12,2) NOT NULL,
        [Hire_Date] date NULL,
        [Shift] nvarchar(50) NULL,
        [Assigned_Gate] nvarchar(100) NULL,
        [Employment_Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Security_Staff] PRIMARY KEY ([Security_ID]),
        CONSTRAINT [CK_SecurityStaff_Salary] CHECK ([Salary] >= 0),
        CONSTRAINT [FK_Security_Staff_Institute_Institute_ID] FOREIGN KEY ([Institute_ID]) REFERENCES [Institute] ([Institute_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Alumni_Affairs] (
        [Alumni_ID] int NOT NULL IDENTITY,
        [Administration_ID] int NOT NULL,
        [Department_Name] nvarchar(150) NOT NULL,
        [Phone] nvarchar(30) NULL,
        [Email] nvarchar(120) NULL,
        CONSTRAINT [PK_Alumni_Affairs] PRIMARY KEY ([Alumni_ID]),
        CONSTRAINT [FK_Alumni_Affairs_Administration_Administration_ID] FOREIGN KEY ([Administration_ID]) REFERENCES [Administration] ([Administration_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Board_Of_Directors] (
        [Board_ID] int NOT NULL IDENTITY,
        [Administration_ID] int NOT NULL,
        [Board_Name] nvarchar(150) NOT NULL,
        [Meeting_Date] date NULL,
        [Description] nvarchar(max) NULL,
        [Created_At] datetime2 NOT NULL,
        CONSTRAINT [PK_Board_Of_Directors] PRIMARY KEY ([Board_ID]),
        CONSTRAINT [FK_Board_Of_Directors_Administration_Administration_ID] FOREIGN KEY ([Administration_ID]) REFERENCES [Administration] ([Administration_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Department_Employees] (
        [Employee_ID] int NOT NULL IDENTITY,
        [Administration_ID] int NOT NULL,
        [Full_Name] nvarchar(150) NOT NULL,
        [Job_Title] nvarchar(120) NOT NULL,
        [Phone] nvarchar(30) NULL,
        [Email] nvarchar(120) NULL,
        [Hire_Date] date NULL,
        [Status] nvarchar(20) NOT NULL,
        [User_Id] nvarchar(450) NULL,
        CONSTRAINT [PK_Department_Employees] PRIMARY KEY ([Employee_ID]),
        CONSTRAINT [FK_Department_Employees_Administration_Administration_ID] FOREIGN KEY ([Administration_ID]) REFERENCES [Administration] ([Administration_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Financial_Affairs] (
        [Financial_ID] int NOT NULL IDENTITY,
        [Administration_ID] int NOT NULL,
        [Department_Name] nvarchar(150) NOT NULL,
        [Budget] decimal(14,2) NOT NULL,
        [Phone] nvarchar(30) NULL,
        [Email] nvarchar(120) NULL,
        CONSTRAINT [PK_Financial_Affairs] PRIMARY KEY ([Financial_ID]),
        CONSTRAINT [CK_Financial_Budget] CHECK ([Budget] >= 0),
        CONSTRAINT [FK_Financial_Affairs_Administration_Administration_ID] FOREIGN KEY ([Administration_ID]) REFERENCES [Administration] ([Administration_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [General_Administration] (
        [General_Admin_ID] int NOT NULL IDENTITY,
        [Administration_ID] int NOT NULL,
        [Department_Name] nvarchar(150) NOT NULL,
        [Location] nvarchar(150) NULL,
        [Phone] nvarchar(30) NULL,
        [Email] nvarchar(120) NULL,
        CONSTRAINT [PK_General_Administration] PRIMARY KEY ([General_Admin_ID]),
        CONSTRAINT [FK_General_Administration_Administration_Administration_ID] FOREIGN KEY ([Administration_ID]) REFERENCES [Administration] ([Administration_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [IT_Department] (
        [IT_ID] int NOT NULL IDENTITY,
        [Administration_ID] int NOT NULL,
        [Department_Name] nvarchar(150) NOT NULL,
        [Phone] nvarchar(30) NULL,
        [Email] nvarchar(120) NULL,
        CONSTRAINT [PK_IT_Department] PRIMARY KEY ([IT_ID]),
        CONSTRAINT [FK_IT_Department_Administration_Administration_ID] FOREIGN KEY ([Administration_ID]) REFERENCES [Administration] ([Administration_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Products] (
        [Product_ID] int NOT NULL IDENTITY,
        [Cafeteria_ID] int NOT NULL,
        [Product_Name] nvarchar(150) NOT NULL,
        [Category] nvarchar(80) NULL,
        [Price] decimal(10,2) NOT NULL,
        [Availability_Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Products] PRIMARY KEY ([Product_ID]),
        CONSTRAINT [CK_Products_Price] CHECK ([Price] >= 0),
        CONSTRAINT [FK_Products_Cafeteria_Cafeteria_ID] FOREIGN KEY ([Cafeteria_ID]) REFERENCES [Cafeteria] ([Cafeteria_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Academic_Staff] (
        [Academic_Staff_ID] int NOT NULL IDENTITY,
        [Institute_ID] int NOT NULL,
        [Dept_ID] int NOT NULL,
        [Administration_ID] int NULL,
        [Name] nvarchar(150) NOT NULL,
        [Email] nvarchar(120) NULL,
        [Phone] nvarchar(30) NULL,
        [Salary] decimal(12,2) NOT NULL,
        [Hire_Date] date NULL,
        [Academic_Rank] nvarchar(100) NULL,
        [Specialization] nvarchar(150) NULL,
        [User_Id] nvarchar(450) NULL,
        [Is_Deleted] bit NOT NULL,
        [Created_At] datetime2 NOT NULL,
        [Updated_At] datetime2 NOT NULL,
        CONSTRAINT [PK_Academic_Staff] PRIMARY KEY ([Academic_Staff_ID]),
        CONSTRAINT [CK_AcademicStaff_Salary] CHECK ([Salary] >= 0),
        CONSTRAINT [FK_Academic_Staff_Administration_Administration_ID] FOREIGN KEY ([Administration_ID]) REFERENCES [Administration] ([Administration_ID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Academic_Staff_Department_Dept_ID] FOREIGN KEY ([Dept_ID]) REFERENCES [Department] ([Dept_ID]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Academic_Staff_Institute_Institute_ID] FOREIGN KEY ([Institute_ID]) REFERENCES [Institute] ([Institute_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Course] (
        [Course_ID] int NOT NULL IDENTITY,
        [Dept_ID] int NOT NULL,
        [Course_Code] nvarchar(30) NOT NULL,
        [Course_Name] nvarchar(150) NOT NULL,
        [Credits] decimal(4,1) NOT NULL,
        [Academic_Year] tinyint NULL,
        [Description] nvarchar(max) NULL,
        [Is_Deleted] bit NOT NULL,
        CONSTRAINT [PK_Course] PRIMARY KEY ([Course_ID]),
        CONSTRAINT [CK_Course_Credits] CHECK ([Credits] >= 0),
        CONSTRAINT [FK_Course_Department_Dept_ID] FOREIGN KEY ([Dept_ID]) REFERENCES [Department] ([Dept_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Student] (
        [Student_ID] int NOT NULL IDENTITY,
        [Dept_ID] int NOT NULL,
        [Student_Code] nvarchar(30) NOT NULL,
        [National_ID] nvarchar(14) NULL,
        [Name] nvarchar(150) NOT NULL,
        [Birth_Date] date NULL,
        [Gender] nvarchar(10) NULL,
        [Phone] nvarchar(30) NULL,
        [Email] nvarchar(120) NULL,
        [Address] nvarchar(300) NULL,
        [Admission_Date] date NOT NULL,
        [Academic_Year] tinyint NULL,
        [Study_Stage] nvarchar(20) NULL,
        [Status] nvarchar(20) NOT NULL,
        [Profile_Picture_Path] nvarchar(500) NULL,
        [User_Id] nvarchar(450) NULL,
        [Is_Deleted] bit NOT NULL,
        [Created_At] datetime2 NOT NULL,
        [Updated_At] datetime2 NOT NULL,
        CONSTRAINT [PK_Student] PRIMARY KEY ([Student_ID]),
        CONSTRAINT [CK_Student_Academic_Year] CHECK ([Academic_Year] IS NULL OR ([Academic_Year] BETWEEN 1 AND 4)),
        CONSTRAINT [CK_Student_Status] CHECK ([Status] IN ('Active','Graduated','Suspended','Withdrawn')),
        CONSTRAINT [FK_Student_Department_Dept_ID] FOREIGN KEY ([Dept_ID]) REFERENCES [Department] ([Dept_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Book] (
        [Book_ID] int NOT NULL IDENTITY,
        [Library_ID] int NOT NULL,
        [ISBN] nvarchar(30) NULL,
        [Title] nvarchar(200) NOT NULL,
        [Author] nvarchar(150) NULL,
        [Publisher] nvarchar(150) NULL,
        [Publication_Year] smallint NULL,
        [Category] nvarchar(100) NULL,
        [Is_Deleted] bit NOT NULL,
        CONSTRAINT [PK_Book] PRIMARY KEY ([Book_ID]),
        CONSTRAINT [FK_Book_Library_Library_ID] FOREIGN KEY ([Library_ID]) REFERENCES [Library] ([Library_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Laboratory] (
        [Lab_ID] int NOT NULL IDENTITY,
        [Room_ID] int NOT NULL,
        [Dept_ID] int NULL,
        [Lab_Name] nvarchar(150) NOT NULL,
        [Lab_Type] nvarchar(100) NULL,
        CONSTRAINT [PK_Laboratory] PRIMARY KEY ([Lab_ID]),
        CONSTRAINT [FK_Laboratory_Department_Dept_ID] FOREIGN KEY ([Dept_ID]) REFERENCES [Department] ([Dept_ID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Laboratory_Room_Room_ID] FOREIGN KEY ([Room_ID]) REFERENCES [Room] ([Room_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Security_Incidents] (
        [Incident_ID] int NOT NULL IDENTITY,
        [Security_ID] int NULL,
        [Title] nvarchar(200) NOT NULL,
        [Severity] nvarchar(20) NOT NULL,
        [Location] nvarchar(150) NULL,
        [Incident_Date] datetime2 NOT NULL,
        [Description] nvarchar(max) NULL,
        [Resolution_Status] nvarchar(30) NOT NULL,
        CONSTRAINT [PK_Security_Incidents] PRIMARY KEY ([Incident_ID]),
        CONSTRAINT [FK_Security_Incidents_Security_Staff_Security_ID] FOREIGN KEY ([Security_ID]) REFERENCES [Security_Staff] ([Security_ID]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Visitor_Logs] (
        [Visitor_ID] int NOT NULL IDENTITY,
        [Visitor_Name] nvarchar(150) NOT NULL,
        [National_ID] nvarchar(20) NULL,
        [Phone] nvarchar(30) NULL,
        [Purpose] nvarchar(200) NOT NULL,
        [Visited_Department] nvarchar(120) NULL,
        [Check_In] datetime2 NOT NULL,
        [Check_Out] datetime2 NULL,
        [Recorded_By_Security_ID] int NULL,
        CONSTRAINT [PK_Visitor_Logs] PRIMARY KEY ([Visitor_ID]),
        CONSTRAINT [FK_Visitor_Logs_Security_Staff_Recorded_By_Security_ID] FOREIGN KEY ([Recorded_By_Security_ID]) REFERENCES [Security_Staff] ([Security_ID]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [IT_Assets] (
        [Asset_ID] int NOT NULL IDENTITY,
        [IT_ID] int NULL,
        [Asset_Name] nvarchar(150) NOT NULL,
        [Asset_Type] nvarchar(80) NOT NULL,
        [Serial_Number] nvarchar(80) NULL,
        [Assigned_Location] nvarchar(150) NULL,
        [Status] nvarchar(30) NOT NULL,
        [Purchase_Date] date NULL,
        CONSTRAINT [PK_IT_Assets] PRIMARY KEY ([Asset_ID]),
        CONSTRAINT [FK_IT_Assets_IT_Department_IT_ID] FOREIGN KEY ([IT_ID]) REFERENCES [IT_Department] ([IT_ID]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Exam_Committees] (
        [Committee_ID] int NOT NULL IDENTITY,
        [Term_ID] int NOT NULL,
        [Committee_Name] nvarchar(150) NOT NULL,
        [Head_Staff_ID] int NULL,
        [Location] nvarchar(150) NULL,
        [Notes] nvarchar(300) NULL,
        CONSTRAINT [PK_Exam_Committees] PRIMARY KEY ([Committee_ID]),
        CONSTRAINT [FK_Exam_Committees_Academic_Staff_Head_Staff_ID] FOREIGN KEY ([Head_Staff_ID]) REFERENCES [Academic_Staff] ([Academic_Staff_ID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Exam_Committees_Academic_Terms_Term_ID] FOREIGN KEY ([Term_ID]) REFERENCES [Academic_Terms] ([Term_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Course_Section] (
        [Section_ID] int NOT NULL IDENTITY,
        [Course_ID] int NOT NULL,
        [Term_ID] int NOT NULL,
        [Academic_Staff_ID] int NOT NULL,
        [Room_ID] int NULL,
        [Section_Number] nvarchar(20) NOT NULL,
        [Start_Date] date NULL,
        [End_Date] date NULL,
        [Duration] int NULL,
        [Degree] nvarchar(50) NULL,
        CONSTRAINT [PK_Course_Section] PRIMARY KEY ([Section_ID]),
        CONSTRAINT [FK_Course_Section_Academic_Staff_Academic_Staff_ID] FOREIGN KEY ([Academic_Staff_ID]) REFERENCES [Academic_Staff] ([Academic_Staff_ID]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Course_Section_Academic_Terms_Term_ID] FOREIGN KEY ([Term_ID]) REFERENCES [Academic_Terms] ([Term_ID]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Course_Section_Course_Course_ID] FOREIGN KEY ([Course_ID]) REFERENCES [Course] ([Course_ID]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Course_Section_Room_Room_ID] FOREIGN KEY ([Room_ID]) REFERENCES [Room] ([Room_ID]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Activity_Registrations] (
        [Registration_ID] int NOT NULL IDENTITY,
        [Activity_ID] int NOT NULL,
        [Student_ID] int NOT NULL,
        [Registration_Date] date NOT NULL,
        [Attendance_Status] nvarchar(30) NOT NULL,
        [Award_Or_Notes] nvarchar(200) NULL,
        CONSTRAINT [PK_Activity_Registrations] PRIMARY KEY ([Registration_ID]),
        CONSTRAINT [FK_Activity_Registrations_Student_Student_ID] FOREIGN KEY ([Student_ID]) REFERENCES [Student] ([Student_ID]) ON DELETE CASCADE,
        CONSTRAINT [FK_Activity_Registrations_Youth_Activities_Activity_ID] FOREIGN KEY ([Activity_ID]) REFERENCES [Youth_Activities] ([Activity_ID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Student_Disciplinary_Records] (
        [Record_ID] int NOT NULL IDENTITY,
        [Student_ID] int NOT NULL,
        [Incident_Date] date NOT NULL,
        [Violation_Type] nvarchar(100) NOT NULL,
        [Penalty] nvarchar(200) NULL,
        [Notes] nvarchar(500) NULL,
        CONSTRAINT [PK_Student_Disciplinary_Records] PRIMARY KEY ([Record_ID]),
        CONSTRAINT [FK_Student_Disciplinary_Records_Student_Student_ID] FOREIGN KEY ([Student_ID]) REFERENCES [Student] ([Student_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Student_Documents] (
        [Document_ID] int NOT NULL IDENTITY,
        [Student_ID] int NOT NULL,
        [Document_Type] nvarchar(100) NOT NULL,
        [File_Name] nvarchar(250) NULL,
        [File_Path] nvarchar(500) NULL,
        [Upload_Date] date NOT NULL,
        [Document_Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Student_Documents] PRIMARY KEY ([Document_ID]),
        CONSTRAINT [FK_Student_Documents_Student_Student_ID] FOREIGN KEY ([Student_ID]) REFERENCES [Student] ([Student_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Student_Fees] (
        [Fee_ID] int NOT NULL IDENTITY,
        [Student_ID] int NOT NULL,
        [Term_ID] int NULL,
        [Fee_Title] nvarchar(150) NOT NULL,
        [Total_Amount] decimal(12,2) NOT NULL,
        [Paid_Amount] decimal(12,2) NOT NULL,
        [Due_Date] date NULL,
        [Fee_Status] nvarchar(20) NOT NULL,
        [Created_At] datetime2 NOT NULL,
        CONSTRAINT [PK_Student_Fees] PRIMARY KEY ([Fee_ID]),
        CONSTRAINT [CK_StudentFees_Amounts] CHECK ([Total_Amount] > 0 AND [Paid_Amount] >= 0),
        CONSTRAINT [FK_Student_Fees_Academic_Terms_Term_ID] FOREIGN KEY ([Term_ID]) REFERENCES [Academic_Terms] ([Term_ID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Student_Fees_Student_Student_ID] FOREIGN KEY ([Student_ID]) REFERENCES [Student] ([Student_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Student_Guardians] (
        [Guardian_ID] int NOT NULL IDENTITY,
        [Student_ID] int NOT NULL,
        [Full_Name] nvarchar(150) NOT NULL,
        [Relationship] nvarchar(50) NOT NULL,
        [Phone] nvarchar(30) NOT NULL,
        [National_ID] nvarchar(14) NULL,
        [Occupation] nvarchar(100) NULL,
        [Address] nvarchar(250) NULL,
        CONSTRAINT [PK_Student_Guardians] PRIMARY KEY ([Guardian_ID]),
        CONSTRAINT [FK_Student_Guardians_Student_Student_ID] FOREIGN KEY ([Student_ID]) REFERENCES [Student] ([Student_ID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Student_Transfers] (
        [Transfer_ID] int NOT NULL IDENTITY,
        [Student_ID] int NOT NULL,
        [From_Dept_ID] int NULL,
        [To_Dept_ID] int NULL,
        [External_Institute] nvarchar(200) NULL,
        [Transfer_Type] nvarchar(30) NOT NULL,
        [Transfer_Date] date NOT NULL,
        [Reason] nvarchar(300) NULL,
        [Approval_Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Student_Transfers] PRIMARY KEY ([Transfer_ID]),
        CONSTRAINT [FK_Student_Transfers_Student_Student_ID] FOREIGN KEY ([Student_ID]) REFERENCES [Student] ([Student_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Training] (
        [Training_ID] int NOT NULL IDENTITY,
        [Student_ID] int NOT NULL,
        [Dept_ID] int NOT NULL,
        [Supervisor_ID] int NULL,
        [Training_Name] nvarchar(150) NOT NULL,
        [Training_Provider] nvarchar(150) NULL,
        [Start_Date] date NULL,
        [End_Date] date NULL,
        [Training_Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Training] PRIMARY KEY ([Training_ID]),
        CONSTRAINT [FK_Training_Academic_Staff_Supervisor_ID] FOREIGN KEY ([Supervisor_ID]) REFERENCES [Academic_Staff] ([Academic_Staff_ID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Training_Department_Dept_ID] FOREIGN KEY ([Dept_ID]) REFERENCES [Department] ([Dept_ID]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Training_Student_Student_ID] FOREIGN KEY ([Student_ID]) REFERENCES [Student] ([Student_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Book_Copies] (
        [Copy_ID] int NOT NULL IDENTITY,
        [Book_ID] int NOT NULL,
        [Shelf_Number] nvarchar(30) NULL,
        [Barcode] nvarchar(50) NULL,
        [Copy_Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Book_Copies] PRIMARY KEY ([Copy_ID]),
        CONSTRAINT [FK_Book_Copies_Book_Book_ID] FOREIGN KEY ([Book_ID]) REFERENCES [Book] ([Book_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Equipment] (
        [Equipment_ID] int NOT NULL IDENTITY,
        [Lab_ID] int NOT NULL,
        [Equipment_Name] nvarchar(150) NOT NULL,
        [Equipment_Type] nvarchar(100) NULL,
        [Serial_Number] nvarchar(80) NULL,
        [Equipment_Condition] nvarchar(30) NOT NULL,
        [Purchase_Date] date NULL,
        [Last_Maintenance_Date] date NULL,
        CONSTRAINT [PK_Equipment] PRIMARY KEY ([Equipment_ID]),
        CONSTRAINT [FK_Equipment_Laboratory_Lab_ID] FOREIGN KEY ([Lab_ID]) REFERENCES [Laboratory] ([Lab_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Exam_Results] (
        [Exam_ID] int NOT NULL IDENTITY,
        [Section_ID] int NOT NULL,
        [Committee_ID] int NULL,
        [Exam_Date] date NOT NULL,
        [Max_Mark] decimal(6,2) NOT NULL,
        [Exam_Type] nvarchar(20) NOT NULL,
        [Is_Published] bit NOT NULL,
        [Published_At] datetime2 NULL,
        [Published_By_User_Id] nvarchar(450) NULL,
        CONSTRAINT [PK_Exam_Results] PRIMARY KEY ([Exam_ID]),
        CONSTRAINT [CK_ExamResults_MaxMark] CHECK ([Max_Mark] > 0),
        CONSTRAINT [FK_Exam_Results_Course_Section_Section_ID] FOREIGN KEY ([Section_ID]) REFERENCES [Course_Section] ([Section_ID]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Exam_Results_Exam_Committees_Committee_ID] FOREIGN KEY ([Committee_ID]) REFERENCES [Exam_Committees] ([Committee_ID]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Student_Enrollment] (
        [Enrollment_ID] int NOT NULL IDENTITY,
        [Student_ID] int NOT NULL,
        [Section_ID] int NOT NULL,
        [Enrollment_Date] date NOT NULL,
        [Enrollment_Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Student_Enrollment] PRIMARY KEY ([Enrollment_ID]),
        CONSTRAINT [FK_Student_Enrollment_Course_Section_Section_ID] FOREIGN KEY ([Section_ID]) REFERENCES [Course_Section] ([Section_ID]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Student_Enrollment_Student_Student_ID] FOREIGN KEY ([Student_ID]) REFERENCES [Student] ([Student_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Timetables] (
        [Timetable_ID] int NOT NULL IDENTITY,
        [Section_ID] int NOT NULL,
        [Day_Of_Week] nvarchar(20) NOT NULL,
        [Start_Time] time NOT NULL,
        [End_Time] time NOT NULL,
        [Room_ID] int NULL,
        CONSTRAINT [PK_Timetables] PRIMARY KEY ([Timetable_ID]),
        CONSTRAINT [FK_Timetables_Course_Section_Section_ID] FOREIGN KEY ([Section_ID]) REFERENCES [Course_Section] ([Section_ID]) ON DELETE CASCADE,
        CONSTRAINT [FK_Timetables_Room_Room_ID] FOREIGN KEY ([Room_ID]) REFERENCES [Room] ([Room_ID]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Student_Payments] (
        [Payment_ID] int NOT NULL IDENTITY,
        [Student_ID] int NOT NULL,
        [Financial_ID] int NULL,
        [Fee_ID] int NULL,
        [Payment_Date] date NOT NULL,
        [Amount] decimal(12,2) NOT NULL,
        [Payment_Type] nvarchar(100) NOT NULL,
        [Payment_Method] nvarchar(50) NOT NULL,
        [Payment_Status] nvarchar(20) NOT NULL,
        [Receipt_Number] nvarchar(50) NULL,
        [Notes] nvarchar(255) NULL,
        [Recorded_By_User_Id] nvarchar(450) NULL,
        [Created_At] datetime2 NOT NULL,
        CONSTRAINT [PK_Student_Payments] PRIMARY KEY ([Payment_ID]),
        CONSTRAINT [CK_StudentPayments_Amount] CHECK ([Amount] > 0),
        CONSTRAINT [FK_Student_Payments_Financial_Affairs_Financial_ID] FOREIGN KEY ([Financial_ID]) REFERENCES [Financial_Affairs] ([Financial_ID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Student_Payments_Student_Fees_Fee_ID] FOREIGN KEY ([Fee_ID]) REFERENCES [Student_Fees] ([Fee_ID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Student_Payments_Student_Student_ID] FOREIGN KEY ([Student_ID]) REFERENCES [Student] ([Student_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Student_Borrowings] (
        [Borrow_ID] int NOT NULL IDENTITY,
        [Student_ID] int NOT NULL,
        [Copy_ID] int NOT NULL,
        [Borrow_Date] date NOT NULL,
        [Due_Date] date NOT NULL,
        [Return_Date] date NULL,
        [Borrow_Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Student_Borrowings] PRIMARY KEY ([Borrow_ID]),
        CONSTRAINT [FK_Student_Borrowings_Book_Copies_Copy_ID] FOREIGN KEY ([Copy_ID]) REFERENCES [Book_Copies] ([Copy_ID]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Student_Borrowings_Student_Student_ID] FOREIGN KEY ([Student_ID]) REFERENCES [Student] ([Student_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Maintenance_Requests] (
        [Request_ID] int NOT NULL IDENTITY,
        [Equipment_ID] int NULL,
        [Room_ID] int NULL,
        [Title] nvarchar(200) NOT NULL,
        [Description] nvarchar(max) NULL,
        [Priority] nvarchar(20) NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        [Requested_Date] datetime2 NOT NULL,
        [Resolved_Date] datetime2 NULL,
        CONSTRAINT [PK_Maintenance_Requests] PRIMARY KEY ([Request_ID]),
        CONSTRAINT [FK_Maintenance_Requests_Equipment_Equipment_ID] FOREIGN KEY ([Equipment_ID]) REFERENCES [Equipment] ([Equipment_ID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Maintenance_Requests_Room_Room_ID] FOREIGN KEY ([Room_ID]) REFERENCES [Room] ([Room_ID]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Exam_Schedules] (
        [Schedule_ID] int NOT NULL IDENTITY,
        [Exam_ID] int NOT NULL,
        [Room_ID] int NULL,
        [Exam_Date] date NOT NULL,
        [Start_Time] time NOT NULL,
        [End_Time] time NOT NULL,
        [Invigilator_Name] nvarchar(150) NULL,
        CONSTRAINT [PK_Exam_Schedules] PRIMARY KEY ([Schedule_ID]),
        CONSTRAINT [FK_Exam_Schedules_Exam_Results_Exam_ID] FOREIGN KEY ([Exam_ID]) REFERENCES [Exam_Results] ([Exam_ID]) ON DELETE CASCADE,
        CONSTRAINT [FK_Exam_Schedules_Room_Room_ID] FOREIGN KEY ([Room_ID]) REFERENCES [Room] ([Room_ID]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Student_Results] (
        [Result_ID] int NOT NULL IDENTITY,
        [Exam_ID] int NOT NULL,
        [Student_ID] int NOT NULL,
        [Practical_Mark] decimal(6,2) NOT NULL,
        [Theoretical_Mark] decimal(6,2) NOT NULL,
        [Mark] decimal(6,2) NOT NULL,
        [Grade] nvarchar(10) NULL,
        [Result_Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Student_Results] PRIMARY KEY ([Result_ID]),
        CONSTRAINT [CK_StudentResults_Mark] CHECK ([Mark] >= 0),
        CONSTRAINT [FK_Student_Results_Exam_Results_Exam_ID] FOREIGN KEY ([Exam_ID]) REFERENCES [Exam_Results] ([Exam_ID]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Student_Results_Student_Student_ID] FOREIGN KEY ([Student_ID]) REFERENCES [Student] ([Student_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE TABLE [Attendance] (
        [Attendance_ID] int NOT NULL IDENTITY,
        [Enrollment_ID] int NOT NULL,
        [Attendance_Date] date NOT NULL,
        [Attendance_Status] nvarchar(20) NOT NULL,
        [Notes] nvarchar(255) NULL,
        CONSTRAINT [PK_Attendance] PRIMARY KEY ([Attendance_ID]),
        CONSTRAINT [FK_Attendance_Student_Enrollment_Enrollment_ID] FOREIGN KEY ([Enrollment_ID]) REFERENCES [Student_Enrollment] ([Enrollment_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [idx_staff_department] ON [Academic_Staff] ([Dept_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Academic_Staff_Administration_ID] ON [Academic_Staff] ([Administration_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Academic_Staff_Email] ON [Academic_Staff] ([Email]) WHERE [Email] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Academic_Staff_Institute_ID] ON [Academic_Staff] ([Institute_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Academic_Terms_Institute_ID_Academic_Year_Label_Semester_Name] ON [Academic_Terms] ([Institute_ID], [Academic_Year_Label], [Semester_Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Activity_Registrations_Activity_ID_Student_ID] ON [Activity_Registrations] ([Activity_ID], [Student_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Activity_Registrations_Student_ID] ON [Activity_Registrations] ([Student_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Administration_Institute_ID] ON [Administration] ([Institute_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Alumni_Affairs_Administration_ID] ON [Alumni_Affairs] ([Administration_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Attendance_Enrollment_ID_Attendance_Date] ON [Attendance] ([Enrollment_ID], [Attendance_Date]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Board_Of_Directors_Administration_ID] ON [Board_Of_Directors] ([Administration_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Book_Library_ID_ISBN] ON [Book] ([Library_ID], [ISBN]) WHERE [ISBN] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Book_Copies_Book_ID] ON [Book_Copies] ([Book_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Cafeteria_Institute_ID] ON [Cafeteria] ([Institute_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Cleaning_Staff_Email] ON [Cleaning_Staff] ([Email]) WHERE [Email] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Cleaning_Staff_Institute_ID] ON [Cleaning_Staff] ([Institute_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [idx_course_department] ON [Course] ([Dept_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Course_Course_Code] ON [Course] ([Course_Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [idx_section_term] ON [Course_Section] ([Term_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Course_Section_Academic_Staff_ID] ON [Course_Section] ([Academic_Staff_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Course_Section_Course_ID_Term_ID_Section_Number] ON [Course_Section] ([Course_ID], [Term_ID], [Section_Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Course_Section_Room_ID] ON [Course_Section] ([Room_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Department_Institute_ID_Dept_Name] ON [Department] ([Institute_ID], [Dept_Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Department_Employees_Administration_ID] ON [Department_Employees] ([Administration_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Equipment_Lab_ID] ON [Equipment] ([Lab_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Exam_Committees_Head_Staff_ID] ON [Exam_Committees] ([Head_Staff_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Exam_Committees_Term_ID] ON [Exam_Committees] ([Term_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [idx_exam_section_date] ON [Exam_Results] ([Section_ID], [Exam_Date]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Exam_Results_Committee_ID] ON [Exam_Results] ([Committee_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Exam_Schedules_Exam_ID] ON [Exam_Schedules] ([Exam_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Exam_Schedules_Room_ID] ON [Exam_Schedules] ([Room_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Financial_Affairs_Administration_ID] ON [Financial_Affairs] ([Administration_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_General_Administration_Administration_ID] ON [General_Administration] ([Administration_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IT_Assets_IT_ID] ON [IT_Assets] ([IT_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IT_Department_Administration_ID] ON [IT_Department] ([Administration_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Laboratory_Dept_ID] ON [Laboratory] ([Dept_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Laboratory_Room_ID] ON [Laboratory] ([Room_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Library_Institute_ID_Library_Name] ON [Library] ([Institute_ID], [Library_Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Maintenance_Requests_Equipment_ID] ON [Maintenance_Requests] ([Equipment_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Maintenance_Requests_Room_ID] ON [Maintenance_Requests] ([Room_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Products_Cafeteria_ID] ON [Products] ([Cafeteria_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Room_Institute_ID_Room_Number] ON [Room] ([Institute_ID], [Room_Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Security_Incidents_Security_ID] ON [Security_Incidents] ([Security_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Security_Staff_Email] ON [Security_Staff] ([Email]) WHERE [Email] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Security_Staff_Institute_ID] ON [Security_Staff] ([Institute_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [idx_student_admission_date] ON [Student] ([Admission_Date]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [idx_student_dept_status] ON [Student] ([Dept_ID], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Student_Email] ON [Student] ([Email]) WHERE [Email] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Student_National_ID] ON [Student] ([National_ID]) WHERE [National_ID] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Student_Student_Code] ON [Student] ([Student_Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [idx_borrow_due_status] ON [Student_Borrowings] ([Due_Date], [Borrow_Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Student_Borrowings_Copy_ID] ON [Student_Borrowings] ([Copy_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Student_Borrowings_Student_ID] ON [Student_Borrowings] ([Student_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Student_Disciplinary_Records_Student_ID] ON [Student_Disciplinary_Records] ([Student_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Student_Documents_Student_ID] ON [Student_Documents] ([Student_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [idx_enrollment_section] ON [Student_Enrollment] ([Section_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Student_Enrollment_Student_ID_Section_ID] ON [Student_Enrollment] ([Student_ID], [Section_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Student_Fees_Student_ID] ON [Student_Fees] ([Student_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Student_Fees_Term_ID] ON [Student_Fees] ([Term_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Student_Guardians_Student_ID] ON [Student_Guardians] ([Student_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [idx_payment_date_status] ON [Student_Payments] ([Payment_Date], [Payment_Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Student_Payments_Fee_ID] ON [Student_Payments] ([Fee_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Student_Payments_Financial_ID] ON [Student_Payments] ([Financial_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Student_Payments_Receipt_Number] ON [Student_Payments] ([Receipt_Number]) WHERE [Receipt_Number] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Student_Payments_Student_ID] ON [Student_Payments] ([Student_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Student_Results_Exam_ID_Student_ID] ON [Student_Results] ([Exam_ID], [Student_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Student_Results_Student_ID] ON [Student_Results] ([Student_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Student_Transfers_Student_ID] ON [Student_Transfers] ([Student_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_System_Settings_Setting_Key] ON [System_Settings] ([Setting_Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Timetables_Room_ID] ON [Timetables] ([Room_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Timetables_Section_ID] ON [Timetables] ([Section_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Training_Dept_ID] ON [Training] ([Dept_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Training_Student_ID] ON [Training] ([Student_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Training_Supervisor_ID] ON [Training] ([Supervisor_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Visitor_Logs_Recorded_By_Security_ID] ON [Visitor_Logs] ([Recorded_By_Security_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201132_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261206201132_InitialCreate', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201246_AddDatabaseViewsAndProcedures'
)
BEGIN

    CREATE OR ALTER VIEW dbo.vw_Dashboard_Overview AS
    SELECT
        (SELECT COUNT(*) FROM dbo.Student WHERE Status = N'Active' AND Is_Deleted = 0) AS Active_Students,
        (SELECT COUNT(*) FROM dbo.Department WHERE Is_Deleted = 0) AS Total_Departments,
        (SELECT COUNT(*) FROM dbo.Academic_Staff WHERE Is_Deleted = 0) AS Total_Academic_Staff,
        (SELECT COUNT(*) FROM dbo.Course WHERE Is_Deleted = 0) AS Total_Courses,
        (SELECT COUNT(*) FROM dbo.Library) AS Total_Libraries,
        (SELECT COUNT(*) FROM dbo.Book_Copies WHERE Copy_Status = N'Available') AS Available_Book_Copies,
        (SELECT COUNT(*) FROM dbo.Laboratory) AS Total_Laboratories,
        (SELECT COUNT(*) FROM dbo.Room) AS Total_Rooms;

END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201246_AddDatabaseViewsAndProcedures'
)
BEGIN

    CREATE OR ALTER VIEW dbo.vw_Department_Student_Count AS
    SELECT
        d.Dept_ID,
        d.Dept_Name,
        COUNT(s.Student_ID) AS Student_Count
    FROM dbo.Department d
    LEFT JOIN dbo.Student s ON s.Dept_ID = d.Dept_ID AND s.Is_Deleted = 0
    WHERE d.Is_Deleted = 0
    GROUP BY d.Dept_ID, d.Dept_Name;

END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201246_AddDatabaseViewsAndProcedures'
)
BEGIN

    CREATE OR ALTER VIEW dbo.vw_Student_Payment_Summary AS
    SELECT
        s.Student_ID,
        s.Student_Code,
        s.Name,
        COALESCE(SUM(CASE WHEN p.Payment_Status = N'Paid' THEN p.Amount ELSE 0 END), 0) AS Total_Paid,
        COALESCE(SUM(CASE WHEN p.Payment_Status = N'Pending' THEN p.Amount ELSE 0 END), 0) AS Total_Pending
    FROM dbo.Student s
    LEFT JOIN dbo.Student_Payments p ON p.Student_ID = s.Student_ID
    GROUP BY s.Student_ID, s.Student_Code, s.Name;

END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201246_AddDatabaseViewsAndProcedures'
)
BEGIN

    CREATE OR ALTER VIEW dbo.vw_Overdue_Book_Borrowings AS
    SELECT
        b.Borrow_ID,
        s.Student_Code,
        s.Name AS Student_Name,
        bk.Title AS Book_Title,
        bc.Copy_ID,
        b.Borrow_Date,
        b.Due_Date
    FROM dbo.Student_Borrowings b
    JOIN dbo.Student s ON s.Student_ID = b.Student_ID
    JOIN dbo.Book_Copies bc ON bc.Copy_ID = b.Copy_ID
    JOIN dbo.Book bk ON bk.Book_ID = bc.Book_ID
    WHERE b.Return_Date IS NULL
      AND b.Due_Date < CAST(GETDATE() AS DATE);

END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201246_AddDatabaseViewsAndProcedures'
)
BEGIN

    CREATE OR ALTER PROCEDURE dbo.sp_RecordStudentPayment
        @Student_ID INT,
        @Fee_ID INT = NULL,
        @Amount DECIMAL(12,2),
        @Payment_Type NVARCHAR(100),
        @Payment_Method NVARCHAR(50),
        @Receipt_Number NVARCHAR(50),
        @Notes NVARCHAR(255) = NULL,
        @Recorded_By_User_Id NVARCHAR(450) = NULL
    AS
    BEGIN
        SET NOCOUNT ON;
        SET XACT_ABORT ON;

        IF @Amount <= 0
        BEGIN
            THROW 50001, N'Payment amount must be greater than zero.', 1;
        END

        BEGIN TRANSACTION;

        INSERT INTO dbo.Student_Payments
            (Student_ID, Fee_ID, Payment_Date, Amount, Payment_Type, Payment_Method, Payment_Status, Receipt_Number, Notes, Recorded_By_User_Id, Created_At)
        VALUES
            (@Student_ID, @Fee_ID, CAST(GETDATE() AS DATE), @Amount, @Payment_Type, @Payment_Method, N'Paid', @Receipt_Number, @Notes, @Recorded_By_User_Id, SYSUTCDATETIME());

        DECLARE @NewPaymentId INT = SCOPE_IDENTITY();

        IF @Fee_ID IS NOT NULL
        BEGIN
            UPDATE dbo.Student_Fees
            SET Paid_Amount = Paid_Amount + @Amount,
                Fee_Status = CASE
                    WHEN Paid_Amount + @Amount >= Total_Amount THEN N'Paid'
                    WHEN Paid_Amount + @Amount > 0 THEN N'Partial'
                    ELSE N'Pending'
                END
            WHERE Fee_ID = @Fee_ID AND Student_ID = @Student_ID;
        END

        COMMIT TRANSACTION;
        SELECT @NewPaymentId AS Payment_ID;
    END

END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206201246_AddDatabaseViewsAndProcedures'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261206201246_AddDatabaseViewsAndProcedures', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    ALTER TABLE [Exam_Results] ADD [Exam_Name] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    CREATE TABLE [Expense_Categories] (
        [ExpenseCategoryId] int NOT NULL IDENTITY,
        [Name] nvarchar(120) NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Expense_Categories] PRIMARY KEY ([ExpenseCategoryId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    CREATE TABLE [Grade_Import_Batches] (
        [GradeImportBatchId] int NOT NULL IDENTITY,
        [ExamId] int NOT NULL,
        [FileName] nvarchar(260) NOT NULL,
        [UploadedByUserId] nvarchar(450) NULL,
        [UploadedAt] datetime2 NOT NULL,
        [TotalRows] int NOT NULL,
        [SuccessfulRows] int NOT NULL,
        [FailedRows] int NOT NULL,
        [SkippedRows] int NOT NULL,
        [UpdatedRows] int NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        CONSTRAINT [PK_Grade_Import_Batches] PRIMARY KEY ([GradeImportBatchId]),
        CONSTRAINT [FK_Grade_Import_Batches_Exam_Results_ExamId] FOREIGN KEY ([ExamId]) REFERENCES [Exam_Results] ([Exam_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    CREATE TABLE [Institute_Expenses] (
        [ExpenseId] int NOT NULL IDENTITY,
        [TransactionNumber] nvarchar(40) NOT NULL,
        [Description] nvarchar(300) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [ExpenseCategoryId] int NOT NULL,
        [ExpenseDate] date NOT NULL,
        [PaymentMethod] nvarchar(40) NOT NULL,
        [ResponsibleUserId] nvarchar(450) NULL,
        [Beneficiary] nvarchar(200) NULL,
        [AttachmentPath] nvarchar(500) NULL,
        [Notes] nvarchar(1000) NULL,
        [Status] nvarchar(20) NOT NULL,
        [CreatedByUserId] nvarchar(450) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Institute_Expenses] PRIMARY KEY ([ExpenseId]),
        CONSTRAINT [CK_InstituteExpenses_Amount] CHECK ([Amount] > 0),
        CONSTRAINT [FK_Institute_Expenses_Expense_Categories_ExpenseCategoryId] FOREIGN KEY ([ExpenseCategoryId]) REFERENCES [Expense_Categories] ([ExpenseCategoryId]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    CREATE TABLE [Grade_Import_Batch_Rows] (
        [GradeImportBatchRowId] int NOT NULL IDENTITY,
        [GradeImportBatchId] int NOT NULL,
        [RowNumber] int NOT NULL,
        [StudentCode] nvarchar(30) NOT NULL,
        [StudentId] int NULL,
        [StudentResultId] int NULL,
        [PracticalMark] decimal(9,2) NULL,
        [TheoreticalMark] decimal(9,2) NULL,
        [Status] nvarchar(20) NOT NULL,
        [ErrorDetails] nvarchar(1000) NULL,
        CONSTRAINT [PK_Grade_Import_Batch_Rows] PRIMARY KEY ([GradeImportBatchRowId]),
        CONSTRAINT [FK_Grade_Import_Batch_Rows_Grade_Import_Batches_GradeImportBatchId] FOREIGN KEY ([GradeImportBatchId]) REFERENCES [Grade_Import_Batches] ([GradeImportBatchId]) ON DELETE CASCADE,
        CONSTRAINT [FK_Grade_Import_Batch_Rows_Student_Results_StudentResultId] FOREIGN KEY ([StudentResultId]) REFERENCES [Student_Results] ([Result_ID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Grade_Import_Batch_Rows_Student_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [Student] ([Student_ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Expense_Categories_Name] ON [Expense_Categories] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Grade_Import_Batch_Rows_GradeImportBatchId_RowNumber] ON [Grade_Import_Batch_Rows] ([GradeImportBatchId], [RowNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    CREATE INDEX [IX_Grade_Import_Batch_Rows_StudentId] ON [Grade_Import_Batch_Rows] ([StudentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    CREATE INDEX [IX_Grade_Import_Batch_Rows_StudentResultId] ON [Grade_Import_Batch_Rows] ([StudentResultId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    CREATE INDEX [IX_Grade_Import_Batches_ExamId_UploadedAt] ON [Grade_Import_Batches] ([ExamId], [UploadedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    CREATE INDEX [IX_Institute_Expenses_ExpenseCategoryId] ON [Institute_Expenses] ([ExpenseCategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    CREATE INDEX [IX_Institute_Expenses_ExpenseDate_ExpenseCategoryId] ON [Institute_Expenses] ([ExpenseDate], [ExpenseCategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Institute_Expenses_TransactionNumber] ON [Institute_Expenses] ([TransactionNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Name', N'IsActive') AND [object_id] = OBJECT_ID(N'[Expense_Categories]'))
        SET IDENTITY_INSERT [Expense_Categories] ON;
    EXEC(N'INSERT INTO [Expense_Categories] ([Name], [IsActive])
    VALUES (N''رواتب ومكافآت'', CAST(1 AS bit)),
    (N''صيانة'', CAST(1 AS bit)),
    (N''مشتريات'', CAST(1 AS bit)),
    (N''كهرباء ومياه'', CAST(1 AS bit)),
    (N''أدوات ومستلزمات'', CAST(1 AS bit)),
    (N''خدمات إدارية'', CAST(1 AS bit)),
    (N''مصروفات تشغيلية'', CAST(1 AS bit)),
    (N''أخرى'', CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Name', N'IsActive') AND [object_id] = OBJECT_ID(N'[Expense_Categories]'))
        SET IDENTITY_INSERT [Expense_Categories] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261207214155_Phase2ExpensesExamNamesAndGradeImportHistory', N'10.0.15');
END;

COMMIT;
GO

