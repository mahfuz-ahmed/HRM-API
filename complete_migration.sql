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
CREATE TABLE [AttendanceStatus] (
    [ID] int NOT NULL IDENTITY,
    [Present] nvarchar(max) NOT NULL,
    [Absent] nvarchar(max) NOT NULL,
    [Leave] nvarchar(max) NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_AttendanceStatus] PRIMARY KEY ([ID])
);

CREATE TABLE [Company] (
    [ID] int NOT NULL IDENTITY,
    [Email] nvarchar(max) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [Phone] int NOT NULL,
    [Web] nvarchar(max) NOT NULL,
    [Fax] int NOT NULL,
    [Logo] nvarchar(max) NOT NULL,
    [EntryUserID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_Company] PRIMARY KEY ([ID])
);

CREATE TABLE [LeaveType] (
    [ID] int NOT NULL IDENTITY,
    [MedicalLeave] nvarchar(max) NOT NULL,
    [CasualLeave] nvarchar(max) NOT NULL,
    [AnnualLeave] nvarchar(max) NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_LeaveType] PRIMARY KEY ([ID])
);

CREATE TABLE [RefreshToken] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Token] nvarchar(max) NOT NULL,
    [Expires] datetime2 NOT NULL,
    [IsUsed] bit NOT NULL,
    [IsRevoked] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [JwtId] nvarchar(max) NULL,
    CONSTRAINT [PK_RefreshToken] PRIMARY KEY ([Id])
);

CREATE TABLE [Status] (
    [Id] int NOT NULL IDENTITY,
    [Approved] nvarchar(max) NOT NULL,
    [Reject] nvarchar(max) NOT NULL,
    [Pending] nvarchar(max) NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_Status] PRIMARY KEY ([Id])
);

CREATE TABLE [Department] (
    [Id] int NOT NULL IDENTITY,
    [CompanyID] int NOT NULL,
    [DepartmentCode] nvarchar(max) NOT NULL,
    [DepartmentName] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_Department] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Department_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]) ON DELETE CASCADE
);

CREATE TABLE [Holidays] (
    [ID] int NOT NULL IDENTITY,
    [CompanyID] int NOT NULL,
    [Title] nvarchar(max) NOT NULL,
    [Date] datetime2 NOT NULL,
    [HolidayName] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_Holidays] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_Holidays_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]) ON DELETE CASCADE
);

CREATE TABLE [Users] (
    [ID] int NOT NULL IDENTITY,
    [CompanyID] int NOT NULL,
    [FullName] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Password] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [IsAdmin] bit NOT NULL,
    [JoinDate] datetime2 NOT NULL,
    [EntryUserID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_Users_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]) ON DELETE CASCADE
);

CREATE TABLE [Designation] (
    [ID] int NOT NULL IDENTITY,
    [CompanyID] int NOT NULL,
    [DepartmentID] int NOT NULL,
    [DesignationName] nvarchar(max) NOT NULL,
    [DesignationCode] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [EntryUserID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_Designation] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_Designation_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]) ON DELETE CASCADE,
    CONSTRAINT [FK_Designation_Department_DepartmentID] FOREIGN KEY ([DepartmentID]) REFERENCES [Department] ([Id])
);

CREATE TABLE [Policies] (
    [ID] int NOT NULL IDENTITY,
    [CompanyID] int NOT NULL,
    [DepartmentID] int NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_Policies] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_Policies_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]) ON DELETE CASCADE,
    CONSTRAINT [FK_Policies_Department_DepartmentID] FOREIGN KEY ([DepartmentID]) REFERENCES [Department] ([Id])
);

CREATE TABLE [BankInformation] (
    [ID] int NOT NULL IDENTITY,
    [UserID] int NOT NULL,
    [CompanyID] int NOT NULL,
    [BankName] nvarchar(max) NOT NULL,
    [BranceName] nvarchar(max) NOT NULL,
    [AccountNumber] int NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_BankInformation] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_BankInformation_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]) ON DELETE CASCADE,
    CONSTRAINT [FK_BankInformation_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([ID])
);

CREATE TABLE [EducationHistory] (
    [ID] int NOT NULL IDENTITY,
    [CompanyID] int NOT NULL,
    [UserID] int NOT NULL,
    [Inistute] nvarchar(max) NOT NULL,
    [Subject] nvarchar(max) NOT NULL,
    [PassingYear] int NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_EducationHistory] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_EducationHistory_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]) ON DELETE CASCADE,
    CONSTRAINT [FK_EducationHistory_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([ID])
);

CREATE TABLE [EmployeeAttendance] (
    [ID] int NOT NULL IDENTITY,
    [CompanyID] int NOT NULL,
    [UserID] int NOT NULL,
    [AttendanceStatusID] int NOT NULL,
    [AttendanceDate] datetime2 NOT NULL,
    [CheckIn] datetime2 NOT NULL,
    [CheckOut] datetime2 NOT NULL,
    [Late] int NOT NULL,
    [Break] int NOT NULL,
    [ProductionHours] int NOT NULL,
    [IsAdmin] bit NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_EmployeeAttendance] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_EmployeeAttendance_AttendanceStatus_AttendanceStatusID] FOREIGN KEY ([AttendanceStatusID]) REFERENCES [AttendanceStatus] ([ID]) ON DELETE CASCADE,
    CONSTRAINT [FK_EmployeeAttendance_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]),
    CONSTRAINT [FK_EmployeeAttendance_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([ID])
);

CREATE TABLE [PaySlip] (
    [ID] int NOT NULL IDENTITY,
    [CompanyID] int NOT NULL,
    [UserID] int NOT NULL,
    [BasicSalary] int NOT NULL,
    [HousingAllowance] int NOT NULL,
    [TransportAllowance] int NOT NULL,
    [OtherAllowances] int NOT NULL,
    [TotalSalary] int NOT NULL,
    [IsActive] bit NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_PaySlip] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_PaySlip_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]) ON DELETE CASCADE,
    CONSTRAINT [FK_PaySlip_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([ID])
);

CREATE TABLE [UserDetails] (
    [Id] int NOT NULL IDENTITY,
    [UserID] int NOT NULL,
    [FirstName] nvarchar(max) NOT NULL,
    [LastName] nvarchar(max) NULL,
    [Gender] nvarchar(max) NULL,
    [BirthDate] datetime2 NOT NULL,
    [NIDNumber] int NOT NULL,
    [DepartmentID] int NOT NULL,
    [DesignationID] int NOT NULL,
    [PresentAddress] nvarchar(max) NULL,
    [PermanentAddress] nvarchar(max) NULL,
    [About] nvarchar(max) NULL,
    [Image] nvarchar(max) NULL,
    [Signature] nvarchar(max) NULL,
    [EntryUserID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_UserDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserDetails_Department_DepartmentID] FOREIGN KEY ([DepartmentID]) REFERENCES [Department] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserDetails_Designation_DesignationID] FOREIGN KEY ([DesignationID]) REFERENCES [Designation] ([ID]),
    CONSTRAINT [FK_UserDetails_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([ID])
);

CREATE INDEX [IX_BankInformation_CompanyID] ON [BankInformation] ([CompanyID]);

CREATE INDEX [IX_BankInformation_UserID] ON [BankInformation] ([UserID]);

CREATE INDEX [IX_Department_CompanyID] ON [Department] ([CompanyID]);

CREATE INDEX [IX_Designation_CompanyID] ON [Designation] ([CompanyID]);

CREATE INDEX [IX_Designation_DepartmentID] ON [Designation] ([DepartmentID]);

CREATE INDEX [IX_EducationHistory_CompanyID] ON [EducationHistory] ([CompanyID]);

CREATE INDEX [IX_EducationHistory_UserID] ON [EducationHistory] ([UserID]);

CREATE INDEX [IX_EmployeeAttendance_AttendanceStatusID] ON [EmployeeAttendance] ([AttendanceStatusID]);

CREATE INDEX [IX_EmployeeAttendance_CompanyID] ON [EmployeeAttendance] ([CompanyID]);

CREATE INDEX [IX_EmployeeAttendance_UserID] ON [EmployeeAttendance] ([UserID]);

CREATE INDEX [IX_Holidays_CompanyID] ON [Holidays] ([CompanyID]);

CREATE INDEX [IX_PaySlip_CompanyID] ON [PaySlip] ([CompanyID]);

CREATE INDEX [IX_PaySlip_UserID] ON [PaySlip] ([UserID]);

CREATE INDEX [IX_Policies_CompanyID] ON [Policies] ([CompanyID]);

CREATE INDEX [IX_Policies_DepartmentID] ON [Policies] ([DepartmentID]);

CREATE INDEX [IX_UserDetails_DepartmentID] ON [UserDetails] ([DepartmentID]);

CREATE INDEX [IX_UserDetails_DesignationID] ON [UserDetails] ([DesignationID]);

CREATE UNIQUE INDEX [IX_UserDetails_UserID] ON [UserDetails] ([UserID]);

CREATE INDEX [IX_Users_CompanyID] ON [Users] ([CompanyID]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250907153936_change user table to users', N'9.0.4');

DECLARE @var sysname;
SELECT @var = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Status]') AND [c].[name] = N'Approved');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Status] DROP CONSTRAINT [' + @var + '];');
ALTER TABLE [Status] DROP COLUMN [Approved];

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Status]') AND [c].[name] = N'Pending');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Status] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [Status] DROP COLUMN [Pending];

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LeaveType]') AND [c].[name] = N'AnnualLeave');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [LeaveType] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [LeaveType] DROP COLUMN [AnnualLeave];

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LeaveType]') AND [c].[name] = N'CasualLeave');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [LeaveType] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [LeaveType] DROP COLUMN [CasualLeave];

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AttendanceStatus]') AND [c].[name] = N'Absent');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [AttendanceStatus] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [AttendanceStatus] DROP COLUMN [Absent];

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AttendanceStatus]') AND [c].[name] = N'Leave');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [AttendanceStatus] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [AttendanceStatus] DROP COLUMN [Leave];

EXEC sp_rename N'[Status].[Reject]', N'Status', 'COLUMN';

EXEC sp_rename N'[LeaveType].[MedicalLeave]', N'Type', 'COLUMN';

EXEC sp_rename N'[AttendanceStatus].[Present]', N'Status', 'COLUMN';

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[UserDetails]') AND [c].[name] = N'NIDNumber');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [UserDetails] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [UserDetails] ALTER COLUMN [NIDNumber] nvarchar(max) NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250914183931_UpdateLeaveAndAttendance', N'9.0.4');

DROP TABLE [EmployeeAttendance];

CREATE TABLE [Leave] (
    [ID] int NOT NULL IDENTITY,
    [CompanyID] int NOT NULL,
    [UserID] int NOT NULL,
    [LeaveTypeID] int NOT NULL,
    [StartDate] date NOT NULL,
    [EndDate] date NOT NULL,
    [Reason] nvarchar(max) NOT NULL,
    [StatusID] int NOT NULL,
    [RemainingAnnualLeave] int NOT NULL,
    [RemainingCasualLeave] int NOT NULL,
    [RemainingMedicalLeave] int NOT NULL,
    [ApprovalID] int NOT NULL,
    [ApprovalDate] datetime2 NOT NULL,
    [ApprovalComments] nvarchar(max) NOT NULL,
    [IsAdmin] bit NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_Leave] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_Leave_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]),
    CONSTRAINT [FK_Leave_LeaveType_LeaveTypeID] FOREIGN KEY ([LeaveTypeID]) REFERENCES [LeaveType] ([ID]),
    CONSTRAINT [FK_Leave_Status_StatusID] FOREIGN KEY ([StatusID]) REFERENCES [Status] ([Id]),
    CONSTRAINT [FK_Leave_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([ID]) ON DELETE CASCADE
);

CREATE TABLE [UserAttendance] (
    [ID] int NOT NULL IDENTITY,
    [CompanyID] int NOT NULL,
    [UserID] int NOT NULL,
    [AttendanceStatusID] int NOT NULL,
    [AttendanceDate] datetime2 NOT NULL,
    [CheckIn] datetime2 NOT NULL,
    [CheckOut] datetime2 NOT NULL,
    [Late] int NOT NULL,
    [Break] int NOT NULL,
    [ProductionHours] int NOT NULL,
    [IsAdmin] bit NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    CONSTRAINT [PK_UserAttendance] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_UserAttendance_AttendanceStatus_AttendanceStatusID] FOREIGN KEY ([AttendanceStatusID]) REFERENCES [AttendanceStatus] ([ID]),
    CONSTRAINT [FK_UserAttendance_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]),
    CONSTRAINT [FK_UserAttendance_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([ID]) ON DELETE CASCADE
);

CREATE INDEX [IX_Leave_CompanyID] ON [Leave] ([CompanyID]);

CREATE INDEX [IX_Leave_LeaveTypeID] ON [Leave] ([LeaveTypeID]);

CREATE INDEX [IX_Leave_StatusID] ON [Leave] ([StatusID]);

CREATE INDEX [IX_Leave_UserID] ON [Leave] ([UserID]);

CREATE INDEX [IX_UserAttendance_AttendanceStatusID] ON [UserAttendance] ([AttendanceStatusID]);

CREATE INDEX [IX_UserAttendance_CompanyID] ON [UserAttendance] ([CompanyID]);

CREATE INDEX [IX_UserAttendance_UserID] ON [UserAttendance] ([UserID]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250914184626_UpdateAttendance', N'9.0.4');

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[UserAttendance]') AND [c].[name] = N'Break');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [UserAttendance] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [UserAttendance] DROP COLUMN [Break];

DECLARE @var8 sysname;
SELECT @var8 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[UserAttendance]') AND [c].[name] = N'CheckOut');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [UserAttendance] DROP CONSTRAINT [' + @var8 + '];');
ALTER TABLE [UserAttendance] ALTER COLUMN [CheckOut] datetime2 NULL;

DECLARE @var9 sysname;
SELECT @var9 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[UserAttendance]') AND [c].[name] = N'CheckIn');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [UserAttendance] DROP CONSTRAINT [' + @var9 + '];');
ALTER TABLE [UserAttendance] ALTER COLUMN [CheckIn] datetime2 NULL;

CREATE TABLE [AttendanceBreaks] (
    [ID] int NOT NULL IDENTITY,
    [AttendanceID] int NOT NULL,
    [UserAttendanceID] int NULL,
    [BreakStart] datetime2 NOT NULL,
    [BreakEnd] datetime2 NOT NULL,
    [BreakMinutes] int NOT NULL,
    CONSTRAINT [PK_AttendanceBreaks] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_AttendanceBreaks_UserAttendance_UserAttendanceID] FOREIGN KEY ([UserAttendanceID]) REFERENCES [UserAttendance] ([ID])
);

CREATE INDEX [IX_AttendanceBreaks_UserAttendanceID] ON [AttendanceBreaks] ([UserAttendanceID]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251022190714_added AttendanceBreaks', N'9.0.4');

CREATE TABLE [AttendanceDtos] (
    [Id] int NOT NULL,
    [CompanyId] int NOT NULL,
    [UserId] int NOT NULL,
    [FullName] nvarchar(max) NOT NULL,
    [DepartmentName] nvarchar(max) NOT NULL,
    [AttendanceDate] datetime2 NULL,
    [CheckIn] datetime2 NULL,
    [CheckOut] datetime2 NULL,
    [BreakMinutes] int NOT NULL,
    [TotalMinutes] int NULL,
    [ProductionMinutes] int NULL,
    [LateMinutes] int NOT NULL,
    [OverTimeMinutes] int NOT NULL,
    [Status] nvarchar(max) NOT NULL
);

CREATE TABLE [AttendanceSummaryDtos] (
    [TotalPresent] int NOT NULL,
    [TotalAbsent] int NOT NULL,
    [TotalLate] int NOT NULL,
    [TotalLeave] int NOT NULL
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260130055508_hrmportal', N'9.0.4');

ALTER TABLE [UserAttendance] ADD [TenantId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE [Leave] ADD [TenantId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

CREATE TABLE [Plans] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [MonthlyPrice] decimal(18,2) NOT NULL,
    [YearlyPrice] decimal(18,2) NOT NULL,
    [MaxEmployees] int NOT NULL,
    [Features] nvarchar(max) NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Plans] PRIMARY KEY ([Id])
);

CREATE TABLE [Subscriptions] (
    [Id] int NOT NULL IDENTITY,
    [StripeSubscriptionId] nvarchar(max) NOT NULL,
    [StripeCustomerId] nvarchar(max) NOT NULL,
    [PlanId] int NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Subscriptions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Subscriptions_Plans_PlanId] FOREIGN KEY ([PlanId]) REFERENCES [Plans] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Tenants] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Subdomain] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [PlanId] int NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Tenants] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Tenants_Plans_PlanId] FOREIGN KEY ([PlanId]) REFERENCES [Plans] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Subscriptions_PlanId] ON [Subscriptions] ([PlanId]);

CREATE INDEX [IX_Tenants_PlanId] ON [Tenants] ([PlanId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260328045725_InitialSaaS', N'9.0.4');

ALTER TABLE [Users] ADD [TenantId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

CREATE TABLE [JobPostings] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [DepartmentId] int NOT NULL,
    [DesignationId] int NOT NULL,
    [Vacancies] int NOT NULL,
    [ApplicationDeadline] datetime2 NOT NULL,
    [Status] int NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_JobPostings] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_JobPostings_Department_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Department] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_JobPostings_Designation_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [Designation] ([ID]) ON DELETE CASCADE
);

CREATE TABLE [Candidates] (
    [Id] int NOT NULL IDENTITY,
    [JobPostingId] int NOT NULL,
    [FirstName] nvarchar(max) NOT NULL,
    [LastName] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NULL,
    [ResumeFilePath] nvarchar(max) NULL,
    [CoverLetterFilePath] nvarchar(max) NULL,
    [Status] int NOT NULL,
    [ExpectedSalary] decimal(18,2) NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Candidates] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Candidates_JobPostings_JobPostingId] FOREIGN KEY ([JobPostingId]) REFERENCES [JobPostings] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Interviews] (
    [Id] int NOT NULL IDENTITY,
    [CandidateId] int NOT NULL,
    [InterviewerId] int NOT NULL,
    [ScheduledDate] datetime2 NOT NULL,
    [DurationMinutes] int NOT NULL,
    [MeetingLink] nvarchar(max) NULL,
    [Location] nvarchar(max) NULL,
    [Status] int NOT NULL,
    [Feedback] nvarchar(max) NULL,
    [RatingScore] int NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Interviews] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Interviews_Candidates_CandidateId] FOREIGN KEY ([CandidateId]) REFERENCES [Candidates] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Interviews_Users_InterviewerId] FOREIGN KEY ([InterviewerId]) REFERENCES [Users] ([ID]) ON DELETE CASCADE
);

CREATE INDEX [IX_Candidates_JobPostingId] ON [Candidates] ([JobPostingId]);

CREATE INDEX [IX_Interviews_CandidateId] ON [Interviews] ([CandidateId]);

CREATE INDEX [IX_Interviews_InterviewerId] ON [Interviews] ([InterviewerId]);

CREATE INDEX [IX_JobPostings_DepartmentId] ON [JobPostings] ([DepartmentId]);

CREATE INDEX [IX_JobPostings_DesignationId] ON [JobPostings] ([DesignationId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260328055524_AddATSModule', N'9.0.4');

CREATE TABLE [Appraisals] (
    [Id] int NOT NULL IDENTITY,
    [EmployeeId] int NOT NULL,
    [ManagerId] int NOT NULL,
    [Title] nvarchar(max) NOT NULL,
    [ReviewPeriodStart] datetime2 NOT NULL,
    [ReviewPeriodEnd] datetime2 NOT NULL,
    [ReviewDate] datetime2 NOT NULL,
    [OverallScore] decimal(18,2) NOT NULL,
    [Comments] nvarchar(max) NULL,
    [Status] int NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Appraisals] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Appraisals_Users_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Users] ([ID]) ON DELETE CASCADE,
    CONSTRAINT [FK_Appraisals_Users_ManagerId] FOREIGN KEY ([ManagerId]) REFERENCES [Users] ([ID]) ON DELETE CASCADE
);

CREATE TABLE [KPIs] (
    [Id] int NOT NULL IDENTITY,
    [DepartmentId] int NOT NULL,
    [Title] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [TargetScore] decimal(18,2) NOT NULL,
    [TargetUnit] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_KPIs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_KPIs_Department_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Department] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Feedback360s] (
    [Id] int NOT NULL IDENTITY,
    [TargetEmployeeId] int NOT NULL,
    [EvaluatorId] int NOT NULL,
    [AppraisalId] int NULL,
    [Strengths] nvarchar(max) NULL,
    [AreasForImprovement] nvarchar(max) NULL,
    [Rating] decimal(18,2) NOT NULL,
    [IsAnonymous] bit NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Feedback360s] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Feedback360s_Appraisals_AppraisalId] FOREIGN KEY ([AppraisalId]) REFERENCES [Appraisals] ([Id]),
    CONSTRAINT [FK_Feedback360s_Users_EvaluatorId] FOREIGN KEY ([EvaluatorId]) REFERENCES [Users] ([ID]) ON DELETE CASCADE,
    CONSTRAINT [FK_Feedback360s_Users_TargetEmployeeId] FOREIGN KEY ([TargetEmployeeId]) REFERENCES [Users] ([ID]) ON DELETE CASCADE
);

CREATE TABLE [Goals] (
    [Id] int NOT NULL IDENTITY,
    [EmployeeId] int NOT NULL,
    [KpiId] int NULL,
    [Title] nvarchar(max) NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NOT NULL,
    [Status] int NOT NULL,
    [CurrentProgress] decimal(18,2) NOT NULL,
    [TargetValue] decimal(18,2) NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Goals] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Goals_KPIs_KpiId] FOREIGN KEY ([KpiId]) REFERENCES [KPIs] ([Id]),
    CONSTRAINT [FK_Goals_Users_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Users] ([ID]) ON DELETE CASCADE
);

CREATE INDEX [IX_Appraisals_EmployeeId] ON [Appraisals] ([EmployeeId]);

CREATE INDEX [IX_Appraisals_ManagerId] ON [Appraisals] ([ManagerId]);

CREATE INDEX [IX_Feedback360s_AppraisalId] ON [Feedback360s] ([AppraisalId]);

CREATE INDEX [IX_Feedback360s_EvaluatorId] ON [Feedback360s] ([EvaluatorId]);

CREATE INDEX [IX_Feedback360s_TargetEmployeeId] ON [Feedback360s] ([TargetEmployeeId]);

CREATE INDEX [IX_Goals_EmployeeId] ON [Goals] ([EmployeeId]);

CREATE INDEX [IX_Goals_KpiId] ON [Goals] ([KpiId]);

CREATE INDEX [IX_KPIs_DepartmentId] ON [KPIs] ([DepartmentId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260328060249_AddPerformanceModule', N'9.0.4');

CREATE TABLE [LeaveBalances] (
    [Id] int NOT NULL IDENTITY,
    [EmployeeId] int NOT NULL,
    [LeaveTypeId] int NOT NULL,
    [Year] int NOT NULL,
    [TotalAllocated] decimal(18,2) NOT NULL,
    [TotalUsed] decimal(18,2) NOT NULL,
    [CarriedForward] decimal(18,2) NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_LeaveBalances] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_LeaveBalances_LeaveType_LeaveTypeId] FOREIGN KEY ([LeaveTypeId]) REFERENCES [LeaveType] ([ID]) ON DELETE CASCADE,
    CONSTRAINT [FK_LeaveBalances_Users_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Users] ([ID]) ON DELETE CASCADE
);

CREATE TABLE [LeaveEncashments] (
    [Id] int NOT NULL IDENTITY,
    [EmployeeId] int NOT NULL,
    [LeaveTypeId] int NOT NULL,
    [LeaveDaysToEncash] decimal(18,2) NOT NULL,
    [EncashmentAmount] decimal(18,2) NOT NULL,
    [Status] int NOT NULL,
    [RequestedDate] datetime2 NOT NULL,
    [ApprovedDate] datetime2 NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_LeaveEncashments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_LeaveEncashments_LeaveType_LeaveTypeId] FOREIGN KEY ([LeaveTypeId]) REFERENCES [LeaveType] ([ID]) ON DELETE CASCADE,
    CONSTRAINT [FK_LeaveEncashments_Users_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Users] ([ID]) ON DELETE CASCADE
);

CREATE TABLE [LeavePolicies] (
    [Id] int NOT NULL IDENTITY,
    [LeaveTypeId] int NOT NULL,
    [MaxDaysPerYear] decimal(18,2) NOT NULL,
    [IsCarryForwardAllowed] bit NOT NULL,
    [MaxCarryForwardDays] decimal(18,2) NOT NULL,
    [IsEncashmentAllowed] bit NOT NULL,
    [RequiredApprovalLevels] int NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_LeavePolicies] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_LeavePolicies_LeaveType_LeaveTypeId] FOREIGN KEY ([LeaveTypeId]) REFERENCES [LeaveType] ([ID]) ON DELETE CASCADE
);

CREATE INDEX [IX_LeaveBalances_EmployeeId] ON [LeaveBalances] ([EmployeeId]);

CREATE INDEX [IX_LeaveBalances_LeaveTypeId] ON [LeaveBalances] ([LeaveTypeId]);

CREATE INDEX [IX_LeaveEncashments_EmployeeId] ON [LeaveEncashments] ([EmployeeId]);

CREATE INDEX [IX_LeaveEncashments_LeaveTypeId] ON [LeaveEncashments] ([LeaveTypeId]);

CREATE INDEX [IX_LeavePolicies_LeaveTypeId] ON [LeavePolicies] ([LeaveTypeId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260328060440_AddLeaveManagementModule', N'9.0.4');

CREATE TABLE [WorkflowTemplates] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [ModuleName] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_WorkflowTemplates] PRIMARY KEY ([Id])
);

CREATE TABLE [WorkflowInstances] (
    [Id] int NOT NULL IDENTITY,
    [WorkflowTemplateId] int NOT NULL,
    [RequesterId] int NOT NULL,
    [TargetEntityType] nvarchar(max) NOT NULL,
    [TargetEntityId] int NOT NULL,
    [CurrentStepOrder] int NOT NULL,
    [Status] int NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_WorkflowInstances] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WorkflowInstances_WorkflowTemplates_WorkflowTemplateId] FOREIGN KEY ([WorkflowTemplateId]) REFERENCES [WorkflowTemplates] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [WorkflowSteps] (
    [Id] int NOT NULL IDENTITY,
    [WorkflowTemplateId] int NOT NULL,
    [StepOrder] int NOT NULL,
    [ApproverRole] nvarchar(max) NOT NULL,
    [SpecificApproverUserId] int NULL,
    [IsFinalStep] bit NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_WorkflowSteps] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WorkflowSteps_WorkflowTemplates_WorkflowTemplateId] FOREIGN KEY ([WorkflowTemplateId]) REFERENCES [WorkflowTemplates] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [WorkflowActions] (
    [Id] int NOT NULL IDENTITY,
    [WorkflowInstanceId] int NOT NULL,
    [ApproverId] int NOT NULL,
    [StepOrder] int NOT NULL,
    [Decision] int NOT NULL,
    [Comments] nvarchar(max) NULL,
    [ActionDate] datetime2 NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_WorkflowActions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WorkflowActions_WorkflowInstances_WorkflowInstanceId] FOREIGN KEY ([WorkflowInstanceId]) REFERENCES [WorkflowInstances] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_WorkflowActions_WorkflowInstanceId] ON [WorkflowActions] ([WorkflowInstanceId]);

CREATE INDEX [IX_WorkflowInstances_WorkflowTemplateId] ON [WorkflowInstances] ([WorkflowTemplateId]);

CREATE INDEX [IX_WorkflowSteps_WorkflowTemplateId] ON [WorkflowSteps] ([WorkflowTemplateId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260328060635_AddWorkflowModule', N'9.0.4');

ALTER TABLE [Tenants] DROP CONSTRAINT [FK_Tenants_Plans_PlanId];

DECLARE @var10 sysname;
SELECT @var10 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Subscriptions]') AND [c].[name] = N'EntryDate');
IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [Subscriptions] DROP CONSTRAINT [' + @var10 + '];');
ALTER TABLE [Subscriptions] DROP COLUMN [EntryDate];

DECLARE @var11 sysname;
SELECT @var11 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Subscriptions]') AND [c].[name] = N'TenantId');
IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [Subscriptions] DROP CONSTRAINT [' + @var11 + '];');
ALTER TABLE [Subscriptions] DROP COLUMN [TenantId];

DECLARE @var12 sysname;
SELECT @var12 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Subscriptions]') AND [c].[name] = N'UpdateDate');
IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [Subscriptions] DROP CONSTRAINT [' + @var12 + '];');
ALTER TABLE [Subscriptions] DROP COLUMN [UpdateDate];

DECLARE @var13 sysname;
SELECT @var13 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Subscriptions]') AND [c].[name] = N'UpdateUserID');
IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [Subscriptions] DROP CONSTRAINT [' + @var13 + '];');
ALTER TABLE [Subscriptions] DROP COLUMN [UpdateUserID];

DECLARE @var14 sysname;
SELECT @var14 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Plans]') AND [c].[name] = N'EntryDate');
IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [Plans] DROP CONSTRAINT [' + @var14 + '];');
ALTER TABLE [Plans] DROP COLUMN [EntryDate];

DECLARE @var15 sysname;
SELECT @var15 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Plans]') AND [c].[name] = N'EntryUseID');
IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [Plans] DROP CONSTRAINT [' + @var15 + '];');
ALTER TABLE [Plans] DROP COLUMN [EntryUseID];

DECLARE @var16 sysname;
SELECT @var16 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Plans]') AND [c].[name] = N'Features');
IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [Plans] DROP CONSTRAINT [' + @var16 + '];');
ALTER TABLE [Plans] DROP COLUMN [Features];

DECLARE @var17 sysname;
SELECT @var17 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Plans]') AND [c].[name] = N'TenantId');
IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [Plans] DROP CONSTRAINT [' + @var17 + '];');
ALTER TABLE [Plans] DROP COLUMN [TenantId];

DECLARE @var18 sysname;
SELECT @var18 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Plans]') AND [c].[name] = N'UpdateDate');
IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [Plans] DROP CONSTRAINT [' + @var18 + '];');
ALTER TABLE [Plans] DROP COLUMN [UpdateDate];

DECLARE @var19 sysname;
SELECT @var19 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Plans]') AND [c].[name] = N'UpdateUserID');
IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [Plans] DROP CONSTRAINT [' + @var19 + '];');
ALTER TABLE [Plans] DROP COLUMN [UpdateUserID];

EXEC sp_rename N'[Subscriptions].[IsActive]', N'IsCanceled', 'COLUMN';

EXEC sp_rename N'[Subscriptions].[EntryUseID]', N'CompanyId', 'COLUMN';

EXEC sp_rename N'[Plans].[YearlyPrice]', N'AnnualPrice', 'COLUMN';

DECLARE @var20 sysname;
SELECT @var20 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Subscriptions]') AND [c].[name] = N'StripeSubscriptionId');
IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [Subscriptions] DROP CONSTRAINT [' + @var20 + '];');
ALTER TABLE [Subscriptions] ALTER COLUMN [StripeSubscriptionId] nvarchar(max) NULL;

DECLARE @var21 sysname;
SELECT @var21 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Subscriptions]') AND [c].[name] = N'StripeCustomerId');
IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [Subscriptions] DROP CONSTRAINT [' + @var21 + '];');
ALTER TABLE [Subscriptions] ALTER COLUMN [StripeCustomerId] nvarchar(max) NULL;

ALTER TABLE [Subscriptions] ADD [LastPaymentStatus] nvarchar(max) NULL;

ALTER TABLE [Plans] ADD [IsActive] bit NOT NULL DEFAULT CAST(0 AS bit);

CREATE TABLE [FeatureAccesses] (
    [Id] int NOT NULL IDENTITY,
    [PlanId] int NOT NULL,
    [ModuleName] nvarchar(max) NOT NULL,
    [IsEnabled] bit NOT NULL,
    CONSTRAINT [PK_FeatureAccesses] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FeatureAccesses_Plans_PlanId] FOREIGN KEY ([PlanId]) REFERENCES [Plans] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Plan] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [MonthlyPrice] decimal(18,2) NOT NULL,
    [YearlyPrice] decimal(18,2) NOT NULL,
    [MaxEmployees] int NOT NULL,
    [Features] nvarchar(max) NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Plan] PRIMARY KEY ([Id])
);

CREATE INDEX [IX_Subscriptions_CompanyId] ON [Subscriptions] ([CompanyId]);

CREATE INDEX [IX_FeatureAccesses_PlanId] ON [FeatureAccesses] ([PlanId]);

ALTER TABLE [Subscriptions] ADD CONSTRAINT [FK_Subscriptions_Company_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Company] ([ID]) ON DELETE CASCADE;

ALTER TABLE [Tenants] ADD CONSTRAINT [FK_Tenants_Plan_PlanId] FOREIGN KEY ([PlanId]) REFERENCES [Plan] ([Id]) ON DELETE CASCADE;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260328061123_AddSaaSModule', N'9.0.4');

CREATE TABLE [Branches] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NULL,
    [Phone] nvarchar(max) NULL,
    [CompanyId] int NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Branches] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Branches_Company_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Company] ([ID]) ON DELETE CASCADE
);

CREATE TABLE [EmergencyContacts] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Relationship] nvarchar(max) NOT NULL,
    [PhoneNumber] nvarchar(max) NOT NULL,
    [AlternativePhoneNumber] nvarchar(max) NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_EmergencyContacts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_EmergencyContacts_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([ID]) ON DELETE CASCADE
);

CREATE TABLE [EmployeeDocuments] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [DocumentName] nvarchar(max) NOT NULL,
    [DocumentType] nvarchar(max) NOT NULL,
    [DocumentUrl] nvarchar(max) NOT NULL,
    [UploadDate] datetime2 NOT NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_EmployeeDocuments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_EmployeeDocuments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([ID]) ON DELETE CASCADE
);

CREATE TABLE [WorkHistories] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [CompanyName] nvarchar(max) NOT NULL,
    [Designation] nvarchar(max) NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NULL,
    [Responsibilities] nvarchar(max) NULL,
    [EntryUseID] int NOT NULL,
    [EntryDate] datetime2 NOT NULL,
    [UpdateUserID] int NULL,
    [UpdateDate] datetime2 NULL,
    [TenantId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_WorkHistories] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WorkHistories_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([ID]) ON DELETE CASCADE
);

CREATE INDEX [IX_Branches_CompanyId] ON [Branches] ([CompanyId]);

CREATE INDEX [IX_EmergencyContacts_UserId] ON [EmergencyContacts] ([UserId]);

CREATE INDEX [IX_EmployeeDocuments_UserId] ON [EmployeeDocuments] ([UserId]);

CREATE INDEX [IX_WorkHistories_UserId] ON [WorkHistories] ([UserId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260328061701_CompleteCoreHR', N'9.0.4');

ALTER TABLE [Appraisals] DROP CONSTRAINT [FK_Appraisals_Users_EmployeeId];

ALTER TABLE [Appraisals] DROP CONSTRAINT [FK_Appraisals_Users_ManagerId];

ALTER TABLE [BankInformation] DROP CONSTRAINT [FK_BankInformation_Company_CompanyID];

ALTER TABLE [BankInformation] DROP CONSTRAINT [FK_BankInformation_Users_UserID];

ALTER TABLE [Branches] DROP CONSTRAINT [FK_Branches_Company_CompanyId];

ALTER TABLE [Candidates] DROP CONSTRAINT [FK_Candidates_JobPostings_JobPostingId];

ALTER TABLE [Department] DROP CONSTRAINT [FK_Department_Company_CompanyID];

ALTER TABLE [Designation] DROP CONSTRAINT [FK_Designation_Company_CompanyID];

ALTER TABLE [Designation] DROP CONSTRAINT [FK_Designation_Department_DepartmentID];

ALTER TABLE [EducationHistory] DROP CONSTRAINT [FK_EducationHistory_Company_CompanyID];

ALTER TABLE [EducationHistory] DROP CONSTRAINT [FK_EducationHistory_Users_UserID];

ALTER TABLE [EmergencyContacts] DROP CONSTRAINT [FK_EmergencyContacts_Users_UserId];

ALTER TABLE [EmployeeDocuments] DROP CONSTRAINT [FK_EmployeeDocuments_Users_UserId];

ALTER TABLE [FeatureAccesses] DROP CONSTRAINT [FK_FeatureAccesses_Plans_PlanId];

ALTER TABLE [Feedback360s] DROP CONSTRAINT [FK_Feedback360s_Users_EvaluatorId];

ALTER TABLE [Feedback360s] DROP CONSTRAINT [FK_Feedback360s_Users_TargetEmployeeId];

ALTER TABLE [Goals] DROP CONSTRAINT [FK_Goals_Users_EmployeeId];

ALTER TABLE [Holidays] DROP CONSTRAINT [FK_Holidays_Company_CompanyID];

ALTER TABLE [Interviews] DROP CONSTRAINT [FK_Interviews_Candidates_CandidateId];

ALTER TABLE [Interviews] DROP CONSTRAINT [FK_Interviews_Users_InterviewerId];

ALTER TABLE [JobPostings] DROP CONSTRAINT [FK_JobPostings_Department_DepartmentId];

ALTER TABLE [JobPostings] DROP CONSTRAINT [FK_JobPostings_Designation_DesignationId];

ALTER TABLE [KPIs] DROP CONSTRAINT [FK_KPIs_Department_DepartmentId];

ALTER TABLE [Leave] DROP CONSTRAINT [FK_Leave_Company_CompanyID];

ALTER TABLE [Leave] DROP CONSTRAINT [FK_Leave_LeaveType_LeaveTypeID];

ALTER TABLE [Leave] DROP CONSTRAINT [FK_Leave_Status_StatusID];

ALTER TABLE [Leave] DROP CONSTRAINT [FK_Leave_Users_UserID];

ALTER TABLE [LeaveBalances] DROP CONSTRAINT [FK_LeaveBalances_LeaveType_LeaveTypeId];

ALTER TABLE [LeaveBalances] DROP CONSTRAINT [FK_LeaveBalances_Users_EmployeeId];

ALTER TABLE [LeaveEncashments] DROP CONSTRAINT [FK_LeaveEncashments_LeaveType_LeaveTypeId];

ALTER TABLE [LeaveEncashments] DROP CONSTRAINT [FK_LeaveEncashments_Users_EmployeeId];

ALTER TABLE [LeavePolicies] DROP CONSTRAINT [FK_LeavePolicies_LeaveType_LeaveTypeId];

ALTER TABLE [PaySlip] DROP CONSTRAINT [FK_PaySlip_Company_CompanyID];

ALTER TABLE [PaySlip] DROP CONSTRAINT [FK_PaySlip_Users_UserID];

ALTER TABLE [Policies] DROP CONSTRAINT [FK_Policies_Company_CompanyID];

ALTER TABLE [Policies] DROP CONSTRAINT [FK_Policies_Department_DepartmentID];

ALTER TABLE [Subscriptions] DROP CONSTRAINT [FK_Subscriptions_Company_CompanyId];

ALTER TABLE [Subscriptions] DROP CONSTRAINT [FK_Subscriptions_Plans_PlanId];

ALTER TABLE [Tenants] DROP CONSTRAINT [FK_Tenants_Plan_PlanId];

ALTER TABLE [UserAttendance] DROP CONSTRAINT [FK_UserAttendance_AttendanceStatus_AttendanceStatusID];

ALTER TABLE [UserAttendance] DROP CONSTRAINT [FK_UserAttendance_Company_CompanyID];

ALTER TABLE [UserAttendance] DROP CONSTRAINT [FK_UserAttendance_Users_UserID];

ALTER TABLE [UserDetails] DROP CONSTRAINT [FK_UserDetails_Department_DepartmentID];

ALTER TABLE [UserDetails] DROP CONSTRAINT [FK_UserDetails_Designation_DesignationID];

ALTER TABLE [UserDetails] DROP CONSTRAINT [FK_UserDetails_Users_UserID];

ALTER TABLE [Users] DROP CONSTRAINT [FK_Users_Company_CompanyID];

ALTER TABLE [WorkflowActions] DROP CONSTRAINT [FK_WorkflowActions_WorkflowInstances_WorkflowInstanceId];

ALTER TABLE [WorkflowInstances] DROP CONSTRAINT [FK_WorkflowInstances_WorkflowTemplates_WorkflowTemplateId];

ALTER TABLE [WorkflowSteps] DROP CONSTRAINT [FK_WorkflowSteps_WorkflowTemplates_WorkflowTemplateId];

ALTER TABLE [WorkHistories] DROP CONSTRAINT [FK_WorkHistories_Users_UserId];

ALTER TABLE [Appraisals] ADD CONSTRAINT [FK_Appraisals_Users_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Users] ([ID]);

ALTER TABLE [Appraisals] ADD CONSTRAINT [FK_Appraisals_Users_ManagerId] FOREIGN KEY ([ManagerId]) REFERENCES [Users] ([ID]);

ALTER TABLE [BankInformation] ADD CONSTRAINT [FK_BankInformation_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]);

ALTER TABLE [BankInformation] ADD CONSTRAINT [FK_BankInformation_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([ID]);

ALTER TABLE [Branches] ADD CONSTRAINT [FK_Branches_Company_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Company] ([ID]);

ALTER TABLE [Candidates] ADD CONSTRAINT [FK_Candidates_JobPostings_JobPostingId] FOREIGN KEY ([JobPostingId]) REFERENCES [JobPostings] ([Id]);

ALTER TABLE [Department] ADD CONSTRAINT [FK_Department_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]);

ALTER TABLE [Designation] ADD CONSTRAINT [FK_Designation_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]);

ALTER TABLE [Designation] ADD CONSTRAINT [FK_Designation_Department_DepartmentID] FOREIGN KEY ([DepartmentID]) REFERENCES [Department] ([Id]);

ALTER TABLE [EducationHistory] ADD CONSTRAINT [FK_EducationHistory_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]);

ALTER TABLE [EducationHistory] ADD CONSTRAINT [FK_EducationHistory_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([ID]);

ALTER TABLE [EmergencyContacts] ADD CONSTRAINT [FK_EmergencyContacts_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([ID]);

ALTER TABLE [EmployeeDocuments] ADD CONSTRAINT [FK_EmployeeDocuments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([ID]);

ALTER TABLE [FeatureAccesses] ADD CONSTRAINT [FK_FeatureAccesses_Plans_PlanId] FOREIGN KEY ([PlanId]) REFERENCES [Plans] ([Id]);

ALTER TABLE [Feedback360s] ADD CONSTRAINT [FK_Feedback360s_Users_EvaluatorId] FOREIGN KEY ([EvaluatorId]) REFERENCES [Users] ([ID]);

ALTER TABLE [Feedback360s] ADD CONSTRAINT [FK_Feedback360s_Users_TargetEmployeeId] FOREIGN KEY ([TargetEmployeeId]) REFERENCES [Users] ([ID]);

ALTER TABLE [Goals] ADD CONSTRAINT [FK_Goals_Users_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Users] ([ID]);

ALTER TABLE [Holidays] ADD CONSTRAINT [FK_Holidays_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]);

ALTER TABLE [Interviews] ADD CONSTRAINT [FK_Interviews_Candidates_CandidateId] FOREIGN KEY ([CandidateId]) REFERENCES [Candidates] ([Id]);

ALTER TABLE [Interviews] ADD CONSTRAINT [FK_Interviews_Users_InterviewerId] FOREIGN KEY ([InterviewerId]) REFERENCES [Users] ([ID]);

ALTER TABLE [JobPostings] ADD CONSTRAINT [FK_JobPostings_Department_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Department] ([Id]);

ALTER TABLE [JobPostings] ADD CONSTRAINT [FK_JobPostings_Designation_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [Designation] ([ID]);

ALTER TABLE [KPIs] ADD CONSTRAINT [FK_KPIs_Department_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Department] ([Id]);

ALTER TABLE [Leave] ADD CONSTRAINT [FK_Leave_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]);

ALTER TABLE [Leave] ADD CONSTRAINT [FK_Leave_LeaveType_LeaveTypeID] FOREIGN KEY ([LeaveTypeID]) REFERENCES [LeaveType] ([ID]);

ALTER TABLE [Leave] ADD CONSTRAINT [FK_Leave_Status_StatusID] FOREIGN KEY ([StatusID]) REFERENCES [Status] ([Id]);

ALTER TABLE [Leave] ADD CONSTRAINT [FK_Leave_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([ID]);

ALTER TABLE [LeaveBalances] ADD CONSTRAINT [FK_LeaveBalances_LeaveType_LeaveTypeId] FOREIGN KEY ([LeaveTypeId]) REFERENCES [LeaveType] ([ID]);

ALTER TABLE [LeaveBalances] ADD CONSTRAINT [FK_LeaveBalances_Users_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Users] ([ID]);

ALTER TABLE [LeaveEncashments] ADD CONSTRAINT [FK_LeaveEncashments_LeaveType_LeaveTypeId] FOREIGN KEY ([LeaveTypeId]) REFERENCES [LeaveType] ([ID]);

ALTER TABLE [LeaveEncashments] ADD CONSTRAINT [FK_LeaveEncashments_Users_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Users] ([ID]);

ALTER TABLE [LeavePolicies] ADD CONSTRAINT [FK_LeavePolicies_LeaveType_LeaveTypeId] FOREIGN KEY ([LeaveTypeId]) REFERENCES [LeaveType] ([ID]);

ALTER TABLE [PaySlip] ADD CONSTRAINT [FK_PaySlip_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]);

ALTER TABLE [PaySlip] ADD CONSTRAINT [FK_PaySlip_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([ID]);

ALTER TABLE [Policies] ADD CONSTRAINT [FK_Policies_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]);

ALTER TABLE [Policies] ADD CONSTRAINT [FK_Policies_Department_DepartmentID] FOREIGN KEY ([DepartmentID]) REFERENCES [Department] ([Id]);

ALTER TABLE [Subscriptions] ADD CONSTRAINT [FK_Subscriptions_Company_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Company] ([ID]);

ALTER TABLE [Subscriptions] ADD CONSTRAINT [FK_Subscriptions_Plans_PlanId] FOREIGN KEY ([PlanId]) REFERENCES [Plans] ([Id]);

ALTER TABLE [Tenants] ADD CONSTRAINT [FK_Tenants_Plan_PlanId] FOREIGN KEY ([PlanId]) REFERENCES [Plan] ([Id]);

ALTER TABLE [UserAttendance] ADD CONSTRAINT [FK_UserAttendance_AttendanceStatus_AttendanceStatusID] FOREIGN KEY ([AttendanceStatusID]) REFERENCES [AttendanceStatus] ([ID]);

ALTER TABLE [UserAttendance] ADD CONSTRAINT [FK_UserAttendance_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]);

ALTER TABLE [UserAttendance] ADD CONSTRAINT [FK_UserAttendance_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([ID]);

ALTER TABLE [UserDetails] ADD CONSTRAINT [FK_UserDetails_Department_DepartmentID] FOREIGN KEY ([DepartmentID]) REFERENCES [Department] ([Id]);

ALTER TABLE [UserDetails] ADD CONSTRAINT [FK_UserDetails_Designation_DesignationID] FOREIGN KEY ([DesignationID]) REFERENCES [Designation] ([ID]);

ALTER TABLE [UserDetails] ADD CONSTRAINT [FK_UserDetails_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([ID]);

ALTER TABLE [Users] ADD CONSTRAINT [FK_Users_Company_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Company] ([ID]);

ALTER TABLE [WorkflowActions] ADD CONSTRAINT [FK_WorkflowActions_WorkflowInstances_WorkflowInstanceId] FOREIGN KEY ([WorkflowInstanceId]) REFERENCES [WorkflowInstances] ([Id]);

ALTER TABLE [WorkflowInstances] ADD CONSTRAINT [FK_WorkflowInstances_WorkflowTemplates_WorkflowTemplateId] FOREIGN KEY ([WorkflowTemplateId]) REFERENCES [WorkflowTemplates] ([Id]);

ALTER TABLE [WorkflowSteps] ADD CONSTRAINT [FK_WorkflowSteps_WorkflowTemplates_WorkflowTemplateId] FOREIGN KEY ([WorkflowTemplateId]) REFERENCES [WorkflowTemplates] ([Id]);

ALTER TABLE [WorkHistories] ADD CONSTRAINT [FK_WorkHistories_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([ID]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260328081712_FinalEnterpriseExpansion', N'9.0.4');

COMMIT;
GO

