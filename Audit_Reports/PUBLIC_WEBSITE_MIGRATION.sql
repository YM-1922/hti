BEGIN TRANSACTION;
CREATE TABLE [Public_Contact_Messages] (
    [Public_Contact_Message_ID] int NOT NULL IDENTITY,
    [Name] nvarchar(120) NOT NULL,
    [Email] nvarchar(254) NOT NULL,
    [Subject] nvarchar(180) NOT NULL,
    [Message] nvarchar(4000) NOT NULL,
    [Submitted_At] datetime2 NOT NULL,
    [Is_Handled] bit NOT NULL,
    CONSTRAINT [PK_Public_Contact_Messages] PRIMARY KEY ([Public_Contact_Message_ID])
);

CREATE TABLE [Public_Faculty_Profiles] (
    [Public_Faculty_Profile_ID] int NOT NULL IDENTITY,
    [Dept_ID] int NULL,
    [FullName] nvarchar(150) NOT NULL,
    [AcademicTitle] nvarchar(100) NOT NULL,
    [Specialization] nvarchar(180) NULL,
    [Biography] nvarchar(1200) NULL,
    [Is_Published] bit NOT NULL,
    [Display_Order] int NOT NULL,
    [Updated_At] datetime2 NOT NULL,
    CONSTRAINT [PK_Public_Faculty_Profiles] PRIMARY KEY ([Public_Faculty_Profile_ID]),
    CONSTRAINT [FK_Public_Faculty_Profiles_Department_Dept_ID] FOREIGN KEY ([Dept_ID]) REFERENCES [Department] ([Dept_ID]) ON DELETE SET NULL
);

CREATE INDEX [IX_Public_Contact_Messages_Is_Handled_Submitted_At] ON [Public_Contact_Messages] ([Is_Handled], [Submitted_At]);

CREATE INDEX [IX_Public_Faculty_Profiles_Dept_ID] ON [Public_Faculty_Profiles] ([Dept_ID]);

CREATE INDEX [IX_Public_Faculty_Profiles_Is_Published_Display_Order] ON [Public_Faculty_Profiles] ([Is_Published], [Display_Order]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261207224416_AddPublicWebsiteContent', N'10.0.15');

COMMIT;
GO

