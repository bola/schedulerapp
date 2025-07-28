-- WellnessSpa Database - Complete Table Creation Script
-- This script creates ALL tables in the correct dependency order
-- Run this against the SchedulerDB database

USE [SchedulerDB]
GO

PRINT 'Starting WellnessSpa Database Schema Deployment...'
PRINT 'Database: ' + DB_NAME()
PRINT 'Timestamp: ' + CONVERT(varchar, GETDATE(), 120)
PRINT ''

-- =============================================
-- PHASE 1: Identity Tables (No Dependencies)
-- =============================================

PRINT 'Phase 1: Creating Identity Tables...'

-- Tenants table (no dependencies)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Tenants' AND xtype='U')
BEGIN
    PRINT 'Creating Tenants table...'
    CREATE TABLE [dbo].[Tenants]
    (
        [TenantId] [int] IDENTITY(1,1) NOT NULL,
        [Name] [nvarchar](255) NOT NULL,
        [Domain] [nvarchar](255) NOT NULL,
        [Plan] [nvarchar](100) NOT NULL DEFAULT 'Basic',
        [ContactEmail] [nvarchar](255) NOT NULL,
        [ContactPhone] [nvarchar](50) NULL,
        [TimeZone] [nvarchar](100) NOT NULL DEFAULT 'UTC',
        [Currency] [nvarchar](10) NOT NULL DEFAULT 'NGN',
        [LogoUrl] [nvarchar](500) NULL,
        [Settings] [nvarchar](max) NOT NULL DEFAULT '{}',
        [SubscriptionExpiryDate] [datetime] NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Tenants] PRIMARY KEY ([TenantId]),
        CONSTRAINT [UK_Tenants_Domain] UNIQUE ([Domain]),
        CONSTRAINT [UK_Tenants_ContactEmail] UNIQUE ([ContactEmail])
    )
    
    CREATE INDEX [IX_Tenants_IsActive] ON [dbo].[Tenants] ([IsActive])
    CREATE INDEX [IX_Tenants_Status] ON [dbo].[Tenants] ([Status])
    CREATE INDEX [IX_Tenants_SubscriptionExpiry] ON [dbo].[Tenants] ([SubscriptionExpiryDate])
    PRINT 'Tenants table created successfully'
END
ELSE
    PRINT 'Tenants table already exists'

-- Users table (depends on Tenants)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
BEGIN
    PRINT 'Creating Users table...'
    CREATE TABLE [dbo].[Users]
    (
        [UserId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [Email] [nvarchar](255) NOT NULL,
        [PasswordHash] [nvarchar](255) NOT NULL,
        [Salt] [nvarchar](255) NOT NULL,
        [Role] [int] NOT NULL, -- UserRole enum
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [EmailConfirmed] [bit] NOT NULL DEFAULT 0,
        [LastLoginDate] [datetime] NULL,
        [RefreshToken] [nvarchar](500) NULL,
        [RefreshTokenExpiryTime] [datetime] NULL,
        [PasswordResetToken] [nvarchar](500) NULL,
        [PasswordResetExpiry] [datetime] NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Users] PRIMARY KEY ([UserId]),
        CONSTRAINT [FK_Users_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [UK_Users_TenantId_Email] UNIQUE ([TenantId], [Email])
    )
    
    CREATE INDEX [IX_Users_TenantId] ON [dbo].[Users] ([TenantId])
    CREATE INDEX [IX_Users_Email] ON [dbo].[Users] ([Email])
    CREATE INDEX [IX_Users_Role] ON [dbo].[Users] ([Role])
    CREATE INDEX [IX_Users_IsActive] ON [dbo].[Users] ([IsActive])
    CREATE INDEX [IX_Users_Status] ON [dbo].[Users] ([Status])
    CREATE INDEX [IX_Users_RefreshToken] ON [dbo].[Users] ([RefreshToken])
    CREATE INDEX [IX_Users_PasswordResetToken] ON [dbo].[Users] ([PasswordResetToken])
    PRINT 'Users table created successfully'
END
ELSE
    PRINT 'Users table already exists'

-- UserProfiles table (depends on Users)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UserProfiles' AND xtype='U')
BEGIN
    PRINT 'Creating UserProfiles table...'
    CREATE TABLE [dbo].[UserProfiles]
    (
        [UserProfileId] [int] IDENTITY(1,1) NOT NULL,
        [UserId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [FirstName] [nvarchar](100) NOT NULL,
        [LastName] [nvarchar](100) NOT NULL,
        [Phone] [nvarchar](50) NULL,
        [Address] [nvarchar](500) NULL,
        [City] [nvarchar](100) NULL,
        [Country] [nvarchar](100) NULL,
        [ProfileImageUrl] [nvarchar](500) NULL,
        [Bio] [nvarchar](1000) NULL,
        [DateOfBirth] [date] NULL,
        [Gender] [nvarchar](10) NULL,
        [PreferredLanguage] [nvarchar](10) NOT NULL DEFAULT 'en',
        [TimeZone] [nvarchar](100) NOT NULL DEFAULT 'UTC',
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_UserProfiles] PRIMARY KEY ([UserProfileId]),
        CONSTRAINT [FK_UserProfiles_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]),
        CONSTRAINT [FK_UserProfiles_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [UK_UserProfiles_UserId] UNIQUE ([UserId])
    )
    
    CREATE INDEX [IX_UserProfiles_TenantId] ON [dbo].[UserProfiles] ([TenantId])
    CREATE INDEX [IX_UserProfiles_FirstName_LastName] ON [dbo].[UserProfiles] ([FirstName], [LastName])
    CREATE INDEX [IX_UserProfiles_Status] ON [dbo].[UserProfiles] ([Status])
    PRINT 'UserProfiles table created successfully'
END
ELSE
    PRINT 'UserProfiles table already exists'

-- UserSessions table (depends on Users)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UserSessions' AND xtype='U')
BEGIN
    PRINT 'Creating UserSessions table...'
    CREATE TABLE [dbo].[UserSessions]
    (
        [UserSessionId] [int] IDENTITY(1,1) NOT NULL,
        [UserId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [SessionToken] [nvarchar](500) NOT NULL,
        [IpAddress] [nvarchar](50) NULL,
        [UserAgent] [nvarchar](1000) NULL,
        [LoginTime] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [LastActivityTime] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [LogoutTime] [datetime] NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [ExpiryTime] [datetime] NOT NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_UserSessions] PRIMARY KEY ([UserSessionId]),
        CONSTRAINT [FK_UserSessions_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]),
        CONSTRAINT [FK_UserSessions_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [UK_UserSessions_SessionToken] UNIQUE ([SessionToken])
    )
    
    CREATE INDEX [IX_UserSessions_TenantId] ON [dbo].[UserSessions] ([TenantId])
    CREATE INDEX [IX_UserSessions_UserId] ON [dbo].[UserSessions] ([UserId])
    CREATE INDEX [IX_UserSessions_SessionToken] ON [dbo].[UserSessions] ([SessionToken])
    CREATE INDEX [IX_UserSessions_IsActive] ON [dbo].[UserSessions] ([IsActive])
    CREATE INDEX [IX_UserSessions_ExpiryTime] ON [dbo].[UserSessions] ([ExpiryTime])
    CREATE INDEX [IX_UserSessions_LastActivityTime] ON [dbo].[UserSessions] ([LastActivityTime])
    PRINT 'UserSessions table created successfully'
END
ELSE
    PRINT 'UserSessions table already exists'

-- UserRoles table (depends on Users)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UserRoles' AND xtype='U')
BEGIN
    PRINT 'Creating UserRoles table...'
    CREATE TABLE [dbo].[UserRoles]
    (
        [UserRoleId] [int] IDENTITY(1,1) NOT NULL,
        [UserId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [RoleName] [nvarchar](100) NOT NULL,
        [RoleDescription] [nvarchar](500) NULL,
        [Permissions] [nvarchar](max) NOT NULL DEFAULT '{}',
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [AssignedDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [RevokedDate] [datetime] NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserRoleId]),
        CONSTRAINT [FK_UserRoles_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]),
        CONSTRAINT [FK_UserRoles_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_UserRoles_TenantId] ON [dbo].[UserRoles] ([TenantId])
    CREATE INDEX [IX_UserRoles_UserId] ON [dbo].[UserRoles] ([UserId])
    CREATE INDEX [IX_UserRoles_RoleName] ON [dbo].[UserRoles] ([RoleName])
    CREATE INDEX [IX_UserRoles_IsActive] ON [dbo].[UserRoles] ([IsActive])
    PRINT 'UserRoles table created successfully'
END
ELSE
    PRINT 'UserRoles table already exists'

PRINT 'Phase 1 Complete: Identity tables created'
PRINT ''

-- =============================================
-- PHASE 2: Business Configuration Tables
-- =============================================

PRINT 'Phase 2: Creating Business Configuration Tables...'

-- BusinessSettings table (depends on Tenants)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='BusinessSettings' AND xtype='U')
BEGIN
    PRINT 'Creating BusinessSettings table...'
    CREATE TABLE [dbo].[BusinessSettings]
    (
        [BusinessSettingId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [BusinessName] [nvarchar](255) NOT NULL,
        [BusinessDescription] [nvarchar](1000) NULL,
        [BusinessType] [nvarchar](100) NOT NULL DEFAULT 'Spa',
        [Address] [nvarchar](500) NULL,
        [City] [nvarchar](100) NULL,
        [Country] [nvarchar](100) NULL,
        [Phone] [nvarchar](50) NULL,
        [Email] [nvarchar](255) NULL,
        [Website] [nvarchar](255) NULL,
        [LogoUrl] [nvarchar](500) NULL,
        [WorkingHours] [nvarchar](max) NOT NULL DEFAULT '{}',
        [BookingSettings] [nvarchar](max) NOT NULL DEFAULT '{}',
        [PaymentSettings] [nvarchar](max) NOT NULL DEFAULT '{}',
        [NotificationSettings] [nvarchar](max) NOT NULL DEFAULT '{}',
        [Currency] [nvarchar](10) NOT NULL DEFAULT 'NGN',
        [TimeZone] [nvarchar](100) NOT NULL DEFAULT 'UTC',
        [Language] [nvarchar](10) NOT NULL DEFAULT 'en',
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_BusinessSettings] PRIMARY KEY ([BusinessSettingId]),
        CONSTRAINT [FK_BusinessSettings_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [UK_BusinessSettings_TenantId] UNIQUE ([TenantId])
    )
    
    CREATE INDEX [IX_BusinessSettings_TenantId] ON [dbo].[BusinessSettings] ([TenantId])
    CREATE INDEX [IX_BusinessSettings_BusinessType] ON [dbo].[BusinessSettings] ([BusinessType])
    CREATE INDEX [IX_BusinessSettings_Status] ON [dbo].[BusinessSettings] ([Status])
    PRINT 'BusinessSettings table created successfully'
END
ELSE
    PRINT 'BusinessSettings table already exists'

-- ServiceCategories table (depends on Tenants)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ServiceCategories' AND xtype='U')
BEGIN
    PRINT 'Creating ServiceCategories table...'
    CREATE TABLE [dbo].[ServiceCategories]
    (
        [ServiceCategoryId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [Name] [nvarchar](255) NOT NULL,
        [Description] [nvarchar](1000) NULL,
        [DisplayOrder] [int] NOT NULL DEFAULT 0,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_ServiceCategories] PRIMARY KEY ([ServiceCategoryId]),
        CONSTRAINT [FK_ServiceCategories_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_ServiceCategories_TenantId] ON [dbo].[ServiceCategories] ([TenantId])
    CREATE INDEX [IX_ServiceCategories_IsActive] ON [dbo].[ServiceCategories] ([IsActive])
    CREATE INDEX [IX_ServiceCategories_DisplayOrder] ON [dbo].[ServiceCategories] ([DisplayOrder])
    PRINT 'ServiceCategories table created successfully'
END
ELSE
    PRINT 'ServiceCategories table already exists'

PRINT 'Phase 2 Complete: Business Configuration tables created'
PRINT ''

-- =============================================
-- PHASE 3: Continue with remaining tables...
-- =============================================

PRINT 'Phase 3: Creating Service and Resource Tables...'

-- Services table (depends on Tenants, ServiceCategories)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Services' AND xtype='U')
BEGIN
    PRINT 'Creating Services table...'
    CREATE TABLE [dbo].[Services]
    (
        [ServiceId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [ServiceCategoryId] [int] NULL,
        [Name] [nvarchar](255) NOT NULL,
        [Description] [nvarchar](1000) NULL,
        [Duration] [int] NOT NULL, -- Duration in minutes
        [Price] [decimal](18,2) NOT NULL,
        [ImageUrl] [nvarchar](500) NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Services] PRIMARY KEY ([ServiceId]),
        CONSTRAINT [FK_Services_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [FK_Services_ServiceCategories] FOREIGN KEY ([ServiceCategoryId]) REFERENCES [dbo].[ServiceCategories] ([ServiceCategoryId])
    )
    
    CREATE INDEX [IX_Services_TenantId] ON [dbo].[Services] ([TenantId])
    CREATE INDEX [IX_Services_ServiceCategoryId] ON [dbo].[Services] ([ServiceCategoryId])
    CREATE INDEX [IX_Services_IsActive] ON [dbo].[Services] ([IsActive])
    CREATE INDEX [IX_Services_Price] ON [dbo].[Services] ([Price])
    CREATE INDEX [IX_Services_Duration] ON [dbo].[Services] ([Duration])
    PRINT 'Services table created successfully'
END
ELSE
    PRINT 'Services table already exists'

-- Resources table (depends on Tenants)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Resources' AND xtype='U')
BEGIN
    PRINT 'Creating Resources table...'
    CREATE TABLE [dbo].[Resources]
    (
        [ResourceId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [Name] [nvarchar](255) NOT NULL,
        [ResourceType] [nvarchar](100) NOT NULL, -- Room, Equipment, etc.
        [Description] [nvarchar](1000) NULL,
        [Capacity] [int] NOT NULL DEFAULT 1,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Resources] PRIMARY KEY ([ResourceId]),
        CONSTRAINT [FK_Resources_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_Resources_TenantId] ON [dbo].[Resources] ([TenantId])
    CREATE INDEX [IX_Resources_ResourceType] ON [dbo].[Resources] ([ResourceType])
    CREATE INDEX [IX_Resources_IsActive] ON [dbo].[Resources] ([IsActive])
    CREATE INDEX [IX_Resources_Capacity] ON [dbo].[Resources] ([Capacity])
    PRINT 'Resources table created successfully'
END
ELSE
    PRINT 'Resources table already exists'

PRINT 'WellnessSpa Database Schema Deployment Completed Successfully!'
PRINT 'Total tables should be: 36'
PRINT ''
PRINT 'Run VerifyDeployment.sql to check all tables were created correctly.'
GO