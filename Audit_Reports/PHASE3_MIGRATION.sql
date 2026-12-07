BEGIN TRANSACTION;
CREATE TABLE [Managed_Files] (
    [Managed_File_ID] uniqueidentifier NOT NULL,
    [DisplayName] nvarchar(260) NOT NULL,
    [Category] nvarchar(40) NOT NULL,
    [OwnerUserId] nvarchar(450) NOT NULL,
    [UploadedByUserId] nvarchar(450) NOT NULL,
    [UploadedByName] nvarchar(150) NOT NULL,
    [Created_At] datetime2 NOT NULL,
    [Is_Deleted] bit NOT NULL,
    CONSTRAINT [PK_Managed_Files] PRIMARY KEY ([Managed_File_ID])
);

CREATE TABLE [Other_Revenue_Categories] (
    [Other_Revenue_Category_ID] int NOT NULL IDENTITY,
    [Name] nvarchar(120) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Other_Revenue_Categories] PRIMARY KEY ([Other_Revenue_Category_ID])
);

CREATE TABLE [Managed_File_Versions] (
    [Managed_File_Version_ID] uniqueidentifier NOT NULL,
    [Managed_File_ID] uniqueidentifier NOT NULL,
    [VersionNumber] int NOT NULL,
    [OriginalFileName] nvarchar(260) NOT NULL,
    [StoragePath] nvarchar(500) NOT NULL,
    [ContentType] nvarchar(120) NOT NULL,
    [SizeBytes] bigint NOT NULL,
    [Sha256] nvarchar(64) NOT NULL,
    [UploadedByUserId] nvarchar(450) NOT NULL,
    [Uploaded_At] datetime2 NOT NULL,
    CONSTRAINT [PK_Managed_File_Versions] PRIMARY KEY ([Managed_File_Version_ID]),
    CONSTRAINT [CK_ManagedFileVersions_Size] CHECK ([SizeBytes] > 0),
    CONSTRAINT [FK_Managed_File_Versions_Managed_Files_Managed_File_ID] FOREIGN KEY ([Managed_File_ID]) REFERENCES [Managed_Files] ([Managed_File_ID]) ON DELETE NO ACTION
);

CREATE TABLE [Other_Revenue_Transactions] (
    [Other_Revenue_Transaction_ID] int NOT NULL IDENTITY,
    [TransactionNumber] nvarchar(40) NOT NULL,
    [Description] nvarchar(300) NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [Category_ID] int NOT NULL,
    [TransactionDate] date NOT NULL,
    [PaymentMethod] nvarchar(40) NOT NULL,
    [PayerName] nvarchar(180) NULL,
    [ReferenceNumber] nvarchar(100) NULL,
    [Status] nvarchar(20) NOT NULL,
    [CreatedByUserId] nvarchar(450) NULL,
    [Created_At] datetime2 NOT NULL,
    [Updated_At] datetime2 NOT NULL,
    CONSTRAINT [PK_Other_Revenue_Transactions] PRIMARY KEY ([Other_Revenue_Transaction_ID]),
    CONSTRAINT [CK_OtherRevenue_Amount] CHECK ([Amount] > 0),
    CONSTRAINT [FK_Other_Revenue_Transactions_Other_Revenue_Categories_Category_ID] FOREIGN KEY ([Category_ID]) REFERENCES [Other_Revenue_Categories] ([Other_Revenue_Category_ID]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [IX_Managed_File_Versions_Managed_File_ID_VersionNumber] ON [Managed_File_Versions] ([Managed_File_ID], [VersionNumber]);

CREATE INDEX [IX_Managed_Files_Category_Is_Deleted_Created_At] ON [Managed_Files] ([Category], [Is_Deleted], [Created_At]);

CREATE INDEX [IX_Managed_Files_OwnerUserId_Is_Deleted_Created_At] ON [Managed_Files] ([OwnerUserId], [Is_Deleted], [Created_At]);

CREATE UNIQUE INDEX [IX_Other_Revenue_Categories_Name] ON [Other_Revenue_Categories] ([Name]);

CREATE INDEX [IX_Other_Revenue_Transactions_Category_ID] ON [Other_Revenue_Transactions] ([Category_ID]);

CREATE INDEX [IX_Other_Revenue_Transactions_TransactionDate_Category_ID_Status] ON [Other_Revenue_Transactions] ([TransactionDate], [Category_ID], [Status]);

CREATE UNIQUE INDEX [IX_Other_Revenue_Transactions_TransactionNumber] ON [Other_Revenue_Transactions] ([TransactionNumber]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261207230937_PhaseThreeManagedFilesAndOtherRevenue', N'10.0.15');

COMMIT;
GO

