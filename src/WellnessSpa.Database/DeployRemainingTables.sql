-- WellnessSpa Database - Remaining Tables Creation Script
-- Run this after DeployAllTables.sql to create the remaining tables

USE [SchedulerDB]
GO

PRINT 'Continuing WellnessSpa Database Schema Deployment...'
PRINT 'Phase 2: Creating remaining tables...'
PRINT ''

-- =============================================
-- Staff Tables
-- =============================================

-- Staff table (depends on Tenants, Users)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Staff' AND xtype='U')
BEGIN
    PRINT 'Creating Staff table...'
    CREATE TABLE [dbo].[Staff]
    (
        [StaffId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [UserId] [int] NULL,
        [FirstName] [nvarchar](100) NOT NULL,
        [LastName] [nvarchar](100) NOT NULL,
        [Email] [nvarchar](255) NOT NULL,
        [Phone] [nvarchar](50) NULL,
        [Position] [nvarchar](255) NULL,
        [Bio] [nvarchar](1000) NULL,
        [ImageUrl] [nvarchar](500) NULL,
        [HireDate] [date] NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Staff] PRIMARY KEY ([StaffId]),
        CONSTRAINT [FK_Staff_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [FK_Staff_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId])
    )
    
    CREATE INDEX [IX_Staff_TenantId] ON [dbo].[Staff] ([TenantId])
    CREATE INDEX [IX_Staff_UserId] ON [dbo].[Staff] ([UserId])
    CREATE INDEX [IX_Staff_Email] ON [dbo].[Staff] ([Email])
    CREATE INDEX [IX_Staff_IsActive] ON [dbo].[Staff] ([IsActive])
    CREATE INDEX [IX_Staff_FirstName_LastName] ON [dbo].[Staff] ([FirstName], [LastName])
    PRINT 'Staff table created successfully'
END
ELSE
    PRINT 'Staff table already exists'

-- StaffAvailability table (depends on Staff)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='StaffAvailability' AND xtype='U')
BEGIN
    PRINT 'Creating StaffAvailability table...'
    CREATE TABLE [dbo].[StaffAvailability]
    (
        [StaffAvailabilityId] [int] IDENTITY(1,1) NOT NULL,
        [StaffId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [DayOfWeek] [int] NOT NULL, -- 0=Sunday, 1=Monday, etc.
        [StartTime] [time] NOT NULL,
        [EndTime] [time] NOT NULL,
        [IsAvailable] [bit] NOT NULL DEFAULT 1,
        [BreakStartTime] [time] NULL,
        [BreakEndTime] [time] NULL,
        [EffectiveDate] [date] NOT NULL,
        [ExpiryDate] [date] NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_StaffAvailability] PRIMARY KEY ([StaffAvailabilityId]),
        CONSTRAINT [FK_StaffAvailability_Staff] FOREIGN KEY ([StaffId]) REFERENCES [dbo].[Staff] ([StaffId]),
        CONSTRAINT [FK_StaffAvailability_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_StaffAvailability_TenantId] ON [dbo].[StaffAvailability] ([TenantId])
    CREATE INDEX [IX_StaffAvailability_StaffId] ON [dbo].[StaffAvailability] ([StaffId])
    CREATE INDEX [IX_StaffAvailability_DayOfWeek] ON [dbo].[StaffAvailability] ([DayOfWeek])
    CREATE INDEX [IX_StaffAvailability_EffectiveDate] ON [dbo].[StaffAvailability] ([EffectiveDate])
    PRINT 'StaffAvailability table created successfully'
END
ELSE
    PRINT 'StaffAvailability table already exists'

-- StaffServices table (depends on Staff, Services)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='StaffServices' AND xtype='U')
BEGIN
    PRINT 'Creating StaffServices table...'
    CREATE TABLE [dbo].[StaffServices]
    (
        [StaffServiceId] [int] IDENTITY(1,1) NOT NULL,
        [StaffId] [int] NOT NULL,
        [ServiceId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [AssignedDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [RemovedDate] [datetime] NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_StaffServices] PRIMARY KEY ([StaffServiceId]),
        CONSTRAINT [FK_StaffServices_Staff] FOREIGN KEY ([StaffId]) REFERENCES [dbo].[Staff] ([StaffId]),
        CONSTRAINT [FK_StaffServices_Services] FOREIGN KEY ([ServiceId]) REFERENCES [dbo].[Services] ([ServiceId]),
        CONSTRAINT [FK_StaffServices_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [UK_StaffServices_StaffId_ServiceId] UNIQUE ([StaffId], [ServiceId])
    )
    
    CREATE INDEX [IX_StaffServices_TenantId] ON [dbo].[StaffServices] ([TenantId])
    CREATE INDEX [IX_StaffServices_StaffId] ON [dbo].[StaffServices] ([StaffId])
    CREATE INDEX [IX_StaffServices_ServiceId] ON [dbo].[StaffServices] ([ServiceId])
    CREATE INDEX [IX_StaffServices_IsActive] ON [dbo].[StaffServices] ([IsActive])
    PRINT 'StaffServices table created successfully'
END
ELSE
    PRINT 'StaffServices table already exists'

-- =============================================
-- Client Tables
-- =============================================

-- Clients table (depends on Tenants)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Clients' AND xtype='U')
BEGIN
    PRINT 'Creating Clients table...'
    CREATE TABLE [dbo].[Clients]
    (
        [ClientId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [FirstName] [nvarchar](100) NOT NULL,
        [LastName] [nvarchar](100) NOT NULL,
        [Email] [nvarchar](255) NOT NULL,
        [Phone] [nvarchar](50) NOT NULL,
        [VIPStatus] [nvarchar](20) NOT NULL DEFAULT 'Regular', -- Regular, VIP, New
        [LastVisitDate] [datetime] NULL,
        [TotalVisits] [int] NOT NULL DEFAULT 0,
        [TotalSpent] [decimal](18,2) NOT NULL DEFAULT 0,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Clients] PRIMARY KEY ([ClientId]),
        CONSTRAINT [FK_Clients_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [UK_Clients_TenantId_Email] UNIQUE ([TenantId], [Email])
    )
    
    CREATE INDEX [IX_Clients_TenantId] ON [dbo].[Clients] ([TenantId])
    CREATE INDEX [IX_Clients_Email] ON [dbo].[Clients] ([Email])
    CREATE INDEX [IX_Clients_Phone] ON [dbo].[Clients] ([Phone])
    CREATE INDEX [IX_Clients_FirstName_LastName] ON [dbo].[Clients] ([FirstName], [LastName])
    CREATE INDEX [IX_Clients_VIPStatus] ON [dbo].[Clients] ([VIPStatus])
    CREATE INDEX [IX_Clients_LastVisitDate] ON [dbo].[Clients] ([LastVisitDate])
    CREATE INDEX [IX_Clients_IsActive] ON [dbo].[Clients] ([IsActive])
    CREATE INDEX [IX_Clients_Status] ON [dbo].[Clients] ([Status])
    PRINT 'Clients table created successfully'
END
ELSE
    PRINT 'Clients table already exists'

-- ClientProfiles table (depends on Clients)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ClientProfiles' AND xtype='U')
BEGIN
    PRINT 'Creating ClientProfiles table...'
    CREATE TABLE [dbo].[ClientProfiles]
    (
        [ClientProfileId] [int] IDENTITY(1,1) NOT NULL,
        [ClientId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [DateOfBirth] [date] NULL,
        [Gender] [nvarchar](10) NULL,
        [Address] [nvarchar](500) NULL,
        [City] [nvarchar](100) NULL,
        [Country] [nvarchar](100) NULL,
        [EmergencyContactName] [nvarchar](255) NULL,
        [EmergencyContactPhone] [nvarchar](50) NULL,
        [MedicalConditions] [nvarchar](2000) NULL,
        [Allergies] [nvarchar](2000) NULL,
        [Medications] [nvarchar](2000) NULL,
        [Preferences] [nvarchar](2000) NULL,
        [Notes] [nvarchar](2000) NULL,
        [ProfileImageUrl] [nvarchar](500) NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_ClientProfiles] PRIMARY KEY ([ClientProfileId]),
        CONSTRAINT [FK_ClientProfiles_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
        CONSTRAINT [FK_ClientProfiles_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [UK_ClientProfiles_ClientId] UNIQUE ([ClientId])
    )
    
    CREATE INDEX [IX_ClientProfiles_TenantId] ON [dbo].[ClientProfiles] ([TenantId])
    CREATE INDEX [IX_ClientProfiles_ClientId] ON [dbo].[ClientProfiles] ([ClientId])
    CREATE INDEX [IX_ClientProfiles_Status] ON [dbo].[ClientProfiles] ([Status])
    PRINT 'ClientProfiles table created successfully'
END
ELSE
    PRINT 'ClientProfiles table already exists'

PRINT 'Remaining tables deployment completed!'
PRINT 'Run VerifyDeployment.sql to verify all tables exist.'
GO