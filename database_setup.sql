-- Create SchedulerDB database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'SchedulerDB')
BEGIN
    CREATE DATABASE SchedulerDB;
END
GO

USE SchedulerDB;
GO

-- Create Tenants table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Tenants]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Tenants] (
        [TenantId] INT IDENTITY(1,1) PRIMARY KEY,
        [Domain] NVARCHAR(100) NOT NULL UNIQUE,
        [Name] NVARCHAR(200) NOT NULL,
        [Plan] NVARCHAR(50) NOT NULL DEFAULT 'starter',
        [ContactEmail] NVARCHAR(255) NOT NULL,
        [TimeZone] NVARCHAR(50) NOT NULL DEFAULT 'UTC',
        [Currency] NVARCHAR(10) NOT NULL DEFAULT 'USD',
        [Settings] NVARCHAR(MAX) NOT NULL DEFAULT '{}',
        [IsActive] BIT NOT NULL DEFAULT 1,
        [SubscriptionExpiryDate] DATETIME2 NULL,
        [Status] INT NOT NULL DEFAULT 1,
        [CreatedOn] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] NVARCHAR(100) NOT NULL DEFAULT 'system',
        [ModifiedOn] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] NVARCHAR(100) NOT NULL DEFAULT 'system'
    );
END
GO

-- Create Users table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Users] (
        [UserId] INT IDENTITY(1,1) PRIMARY KEY,
        [TenantId] INT NOT NULL,
        [Email] NVARCHAR(255) NOT NULL,
        [PasswordHash] NVARCHAR(500) NOT NULL,
        [Salt] NVARCHAR(200) NOT NULL,
        [Role] INT NOT NULL DEFAULT 1, -- 1 = TenantAdmin, 2 = Staff, 3 = Client
        [IsActive] BIT NOT NULL DEFAULT 1,
        [EmailConfirmed] BIT NOT NULL DEFAULT 0,
        [LastLoginDate] DATETIME2 NULL,
        [RefreshToken] NVARCHAR(500) NULL,
        [RefreshTokenExpiryTime] DATETIME2 NULL,
        [PasswordResetToken] NVARCHAR(500) NULL,
        [PasswordResetExpiry] DATETIME2 NULL,
        [Status] INT NOT NULL DEFAULT 1,
        [CreatedOn] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] NVARCHAR(100) NOT NULL DEFAULT 'system',
        [ModifiedOn] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] NVARCHAR(100) NOT NULL DEFAULT 'system',
        CONSTRAINT [FK_Users_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants]([TenantId])
    );
END
GO

-- Create indexes for better performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Tenants_Domain')
BEGIN
    CREATE UNIQUE INDEX [IX_Tenants_Domain] ON [dbo].[Tenants]([Domain]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Users_TenantId_Email')
BEGIN
    CREATE UNIQUE INDEX [IX_Users_TenantId_Email] ON [dbo].[Users]([TenantId], [Email]);
END
GO

-- Verify tables were created
SELECT 
    t.TABLE_NAME,
    c.COLUMN_NAME,
    c.DATA_TYPE,
    c.IS_NULLABLE,
    c.COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.TABLES t
JOIN INFORMATION_SCHEMA.COLUMNS c ON t.TABLE_NAME = c.TABLE_NAME
WHERE t.TABLE_TYPE = 'BASE TABLE' AND t.TABLE_NAME IN ('Tenants', 'Users')
ORDER BY t.TABLE_NAME, c.ORDINAL_POSITION;

PRINT 'Database setup completed successfully!';