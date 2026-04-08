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
CREATE TABLE [AttendanceRecords] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [EmployeeName] nvarchar(max) NOT NULL,
    [Timestamp] datetime2 NOT NULL,
    [CheckInTime] datetime2 NULL,
    [CheckOutTime] datetime2 NULL,
    [BreakStartTime] datetime2 NULL,
    [BreakEndTime] datetime2 NULL,
    [TotalWorkingHours] float NULL,
    [WorkMode] nvarchar(max) NOT NULL,
    [Comments] nvarchar(max) NULL,
    [Latitude] float NOT NULL,
    [Longitude] float NOT NULL,
    [DistanceToOffice] float NOT NULL,
    [IsSuccessful] bit NOT NULL,
    CONSTRAINT [PK_AttendanceRecords] PRIMARY KEY ([Id])
);

CREATE TABLE [TodoTasks] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [Date] datetime2 NOT NULL,
    [TaskDescription] nvarchar(max) NOT NULL,
    [IsCompleted] bit NOT NULL,
    CONSTRAINT [PK_TodoTasks] PRIMARY KEY ([Id])
);

CREATE TABLE [Users] (
    [Id] uniqueidentifier NOT NULL,
    [FullName] nvarchar(max) NOT NULL,
    [Username] nvarchar(max) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Role] nvarchar(max) NOT NULL,
    [SpecificPermissions] nvarchar(max) NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'FullName', N'PasswordHash', N'Role', N'SpecificPermissions', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] ON;
INSERT INTO [Users] ([Id], [FullName], [PasswordHash], [Role], [SpecificPermissions], [Username])
VALUES ('11111111-1111-1111-1111-111111111111', N'Ahmed Amin', N'hashed_123456', N'Admin', NULL, N'ahmed.admin'),
('22222222-2222-2222-2222-222222222222', N'Tarek Metwally', N'hashed_123456', N'Manager', NULL, N'tarek.m'),
('33333333-3333-3333-3333-333333333333', N'Khaled Hamada', N'hashed_123456', N'Manager', NULL, N'khaled.h'),
('44444444-4444-4444-4444-444444444444', N'Ahmed Wael', N'hashed_123456', N'Employee', NULL, N'ahmed.w'),
('55555555-5555-5555-5555-555555555555', N'Mohamed Khaled', N'hashed_123456', N'Employee', NULL, N'mohamed.k'),
('66666666-6666-6666-6666-666666666666', N'Ahmed Fawzy', N'hashed_123456', N'Employee', NULL, N'ahmed.f'),
('77777777-7777-7777-7777-777777777777', N'Youssef Lashin', N'hashed_123456', N'Employee', NULL, N'youssef.l'),
('88888888-8888-8888-8888-888888888888', N'Ahmed Hassan', N'hashed_123456', N'Employee', NULL, N'ahmed.h'),
('99999999-9999-9999-9999-999999999999', N'Farah Ashraf', N'hashed_123456', N'Employee', NULL, N'farah.a'),
('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', N'Shimaa Mohamed', N'hashed_123456', N'Employee', NULL, N'shimaa.m'),
('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', N'Nour Safan', N'hashed_123456', N'Employee', NULL, N'nour.s');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'FullName', N'PasswordHash', N'Role', N'SpecificPermissions', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260317132455_Initial_V2', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [WorkLogs] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [Date] datetime2 NOT NULL,
    [StartTime] time NOT NULL,
    [EndTime] time NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_WorkLogs] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260318123651_AddWorkLogsTable', N'10.0.5');

COMMIT;
GO

