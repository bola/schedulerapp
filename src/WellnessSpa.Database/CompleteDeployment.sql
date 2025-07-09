-- WellnessSpa Database - Complete Deployment Script
-- This script creates ALL 36 tables in the correct dependency order
-- Run this against the SchedulerDB database

USE [SchedulerDB]
GO

PRINT '========================================='
PRINT 'WellnessSpa Complete Database Deployment'
PRINT '========================================='
PRINT 'Database: ' + DB_NAME()
PRINT 'Timestamp: ' + CONVERT(varchar, GETDATE(), 120)
PRINT 'Target: 36 tables total'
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

PRINT 'Phase 1 Complete: Identity tables created (5/36)'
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

-- PaymentMethods table (depends on Tenants)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PaymentMethods' AND xtype='U')
BEGIN
    PRINT 'Creating PaymentMethods table...'
    CREATE TABLE [dbo].[PaymentMethods]
    (
        [PaymentMethodId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [Name] [nvarchar](100) NOT NULL,
        [Description] [nvarchar](500) NULL,
        [MethodType] [nvarchar](50) NOT NULL, -- Cash, Card, BankTransfer, Paystack, etc.
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [ProcessingFee] [decimal](5,2) NOT NULL DEFAULT 0,
        [Configuration] [nvarchar](max) NOT NULL DEFAULT '{}',
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_PaymentMethods] PRIMARY KEY ([PaymentMethodId]),
        CONSTRAINT [FK_PaymentMethods_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_PaymentMethods_TenantId] ON [dbo].[PaymentMethods] ([TenantId])
    CREATE INDEX [IX_PaymentMethods_MethodType] ON [dbo].[PaymentMethods] ([MethodType])
    CREATE INDEX [IX_PaymentMethods_IsActive] ON [dbo].[PaymentMethods] ([IsActive])
    PRINT 'PaymentMethods table created successfully'
END
ELSE
    PRINT 'PaymentMethods table already exists'

-- NotificationTemplates table (depends on Tenants)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='NotificationTemplates' AND xtype='U')
BEGIN
    PRINT 'Creating NotificationTemplates table...'
    CREATE TABLE [dbo].[NotificationTemplates]
    (
        [NotificationTemplateId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [Name] [nvarchar](255) NOT NULL,
        [Type] [nvarchar](50) NOT NULL, -- Email, SMS, Push
        [Subject] [nvarchar](500) NULL,
        [Template] [nvarchar](max) NOT NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [Language] [nvarchar](10) NOT NULL DEFAULT 'en',
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_NotificationTemplates] PRIMARY KEY ([NotificationTemplateId]),
        CONSTRAINT [FK_NotificationTemplates_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_NotificationTemplates_TenantId] ON [dbo].[NotificationTemplates] ([TenantId])
    CREATE INDEX [IX_NotificationTemplates_Type] ON [dbo].[NotificationTemplates] ([Type])
    CREATE INDEX [IX_NotificationTemplates_IsActive] ON [dbo].[NotificationTemplates] ([IsActive])
    PRINT 'NotificationTemplates table created successfully'
END
ELSE
    PRINT 'NotificationTemplates table already exists'

PRINT 'Phase 2 Complete: Business Configuration tables created (9/36)'
PRINT ''

-- =============================================
-- PHASE 3: Service and Resource Tables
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

-- ServiceResources table (depends on Services, Resources)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ServiceResources' AND xtype='U')
BEGIN
    PRINT 'Creating ServiceResources table...'
    CREATE TABLE [dbo].[ServiceResources]
    (
        [ServiceResourceId] [int] IDENTITY(1,1) NOT NULL,
        [ServiceId] [int] NOT NULL,
        [ResourceId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [IsRequired] [bit] NOT NULL DEFAULT 0,
        [SetupTime] [int] NOT NULL DEFAULT 0, -- Minutes before service
        [CleanupTime] [int] NOT NULL DEFAULT 0, -- Minutes after service
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_ServiceResources] PRIMARY KEY ([ServiceResourceId]),
        CONSTRAINT [FK_ServiceResources_Services] FOREIGN KEY ([ServiceId]) REFERENCES [dbo].[Services] ([ServiceId]),
        CONSTRAINT [FK_ServiceResources_Resources] FOREIGN KEY ([ResourceId]) REFERENCES [dbo].[Resources] ([ResourceId]),
        CONSTRAINT [FK_ServiceResources_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [UK_ServiceResources_ServiceId_ResourceId] UNIQUE ([ServiceId], [ResourceId])
    )
    
    CREATE INDEX [IX_ServiceResources_TenantId] ON [dbo].[ServiceResources] ([TenantId])
    CREATE INDEX [IX_ServiceResources_ServiceId] ON [dbo].[ServiceResources] ([ServiceId])
    CREATE INDEX [IX_ServiceResources_ResourceId] ON [dbo].[ServiceResources] ([ResourceId])
    CREATE INDEX [IX_ServiceResources_IsRequired] ON [dbo].[ServiceResources] ([IsRequired])
    PRINT 'ServiceResources table created successfully'
END
ELSE
    PRINT 'ServiceResources table already exists'

-- ResourceAvailability table (depends on Resources)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ResourceAvailability' AND xtype='U')
BEGIN
    PRINT 'Creating ResourceAvailability table...'
    CREATE TABLE [dbo].[ResourceAvailability]
    (
        [ResourceAvailabilityId] [int] IDENTITY(1,1) NOT NULL,
        [ResourceId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [DayOfWeek] [int] NOT NULL, -- 0=Sunday, 1=Monday, etc.
        [StartTime] [time] NOT NULL,
        [EndTime] [time] NOT NULL,
        [IsAvailable] [bit] NOT NULL DEFAULT 1,
        [EffectiveDate] [date] NOT NULL,
        [ExpiryDate] [date] NULL,
        [Notes] [nvarchar](500) NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_ResourceAvailability] PRIMARY KEY ([ResourceAvailabilityId]),
        CONSTRAINT [FK_ResourceAvailability_Resources] FOREIGN KEY ([ResourceId]) REFERENCES [dbo].[Resources] ([ResourceId]),
        CONSTRAINT [FK_ResourceAvailability_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_ResourceAvailability_TenantId] ON [dbo].[ResourceAvailability] ([TenantId])
    CREATE INDEX [IX_ResourceAvailability_ResourceId] ON [dbo].[ResourceAvailability] ([ResourceId])
    CREATE INDEX [IX_ResourceAvailability_DayOfWeek] ON [dbo].[ResourceAvailability] ([DayOfWeek])
    CREATE INDEX [IX_ResourceAvailability_EffectiveDate] ON [dbo].[ResourceAvailability] ([EffectiveDate])
    PRINT 'ResourceAvailability table created successfully'
END
ELSE
    PRINT 'ResourceAvailability table already exists'

PRINT 'Phase 3 Complete: Service and Resource tables created (13/36)'
PRINT ''

-- =============================================
-- PHASE 4: Staff Tables
-- =============================================

PRINT 'Phase 4: Creating Staff Tables...'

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

PRINT 'Phase 4 Complete: Staff tables created (16/36)'
PRINT ''

-- =============================================
-- PHASE 5: Client Tables
-- =============================================

PRINT 'Phase 5: Creating Client Tables...'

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

-- ClientNotes table (depends on Clients)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ClientNotes' AND xtype='U')
BEGIN
    PRINT 'Creating ClientNotes table...'
    CREATE TABLE [dbo].[ClientNotes]
    (
        [ClientNoteId] [int] IDENTITY(1,1) NOT NULL,
        [ClientId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [NoteType] [nvarchar](50) NOT NULL DEFAULT 'General', -- General, Medical, Treatment, etc.
        [Note] [nvarchar](2000) NOT NULL,
        [IsPrivate] [bit] NOT NULL DEFAULT 0,
        [AlertFlag] [bit] NOT NULL DEFAULT 0, -- Important notes that need attention
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_ClientNotes] PRIMARY KEY ([ClientNoteId]),
        CONSTRAINT [FK_ClientNotes_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
        CONSTRAINT [FK_ClientNotes_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_ClientNotes_TenantId] ON [dbo].[ClientNotes] ([TenantId])
    CREATE INDEX [IX_ClientNotes_ClientId] ON [dbo].[ClientNotes] ([ClientId])
    CREATE INDEX [IX_ClientNotes_NoteType] ON [dbo].[ClientNotes] ([NoteType])
    CREATE INDEX [IX_ClientNotes_AlertFlag] ON [dbo].[ClientNotes] ([AlertFlag])
    CREATE INDEX [IX_ClientNotes_CreatedOn] ON [dbo].[ClientNotes] ([CreatedOn])
    PRINT 'ClientNotes table created successfully'
END
ELSE
    PRINT 'ClientNotes table already exists'

-- ClientConsents table (depends on Clients)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ClientConsents' AND xtype='U')
BEGIN
    PRINT 'Creating ClientConsents table...'
    CREATE TABLE [dbo].[ClientConsents]
    (
        [ClientConsentId] [int] IDENTITY(1,1) NOT NULL,
        [ClientId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [ConsentType] [nvarchar](100) NOT NULL, -- Treatment, Photography, Marketing, etc.
        [ConsentText] [nvarchar](max) NOT NULL,
        [IsConsented] [bit] NOT NULL DEFAULT 0,
        [ConsentDate] [datetime] NULL,
        [WithdrawnDate] [datetime] NULL,
        [SignatureUrl] [nvarchar](500) NULL, -- Digital signature image
        [IPAddress] [nvarchar](50) NULL,
        [UserAgent] [nvarchar](1000) NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_ClientConsents] PRIMARY KEY ([ClientConsentId]),
        CONSTRAINT [FK_ClientConsents_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
        CONSTRAINT [FK_ClientConsents_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_ClientConsents_TenantId] ON [dbo].[ClientConsents] ([TenantId])
    CREATE INDEX [IX_ClientConsents_ClientId] ON [dbo].[ClientConsents] ([ClientId])
    CREATE INDEX [IX_ClientConsents_ConsentType] ON [dbo].[ClientConsents] ([ConsentType])
    CREATE INDEX [IX_ClientConsents_IsConsented] ON [dbo].[ClientConsents] ([IsConsented])
    CREATE INDEX [IX_ClientConsents_ConsentDate] ON [dbo].[ClientConsents] ([ConsentDate])
    PRINT 'ClientConsents table created successfully'
END
ELSE
    PRINT 'ClientConsents table already exists'

PRINT 'Phase 5 Complete: Client tables created (20/36)'
PRINT ''

-- =============================================
-- PHASE 6: Package and Payment Tables
-- =============================================

PRINT 'Phase 6: Creating Package and Payment Tables...'

-- Packages table (depends on Tenants)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Packages' AND xtype='U')
BEGIN
    PRINT 'Creating Packages table...'
    CREATE TABLE [dbo].[Packages]
    (
        [PackageId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [Name] [nvarchar](255) NOT NULL,
        [Description] [nvarchar](1000) NULL,
        [ServiceId] [int] NULL, -- If package is for specific service
        [TotalSessions] [int] NOT NULL,
        [PricePerSession] [decimal](18,2) NOT NULL,
        [TotalPrice] [decimal](18,2) NOT NULL,
        [ValidityPeriod] [int] NOT NULL, -- Days
        [DiscountPercentage] [decimal](5,2) NOT NULL DEFAULT 0,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Packages] PRIMARY KEY ([PackageId]),
        CONSTRAINT [FK_Packages_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [FK_Packages_Services] FOREIGN KEY ([ServiceId]) REFERENCES [dbo].[Services] ([ServiceId])
    )
    
    CREATE INDEX [IX_Packages_TenantId] ON [dbo].[Packages] ([TenantId])
    CREATE INDEX [IX_Packages_ServiceId] ON [dbo].[Packages] ([ServiceId])
    CREATE INDEX [IX_Packages_IsActive] ON [dbo].[Packages] ([IsActive])
    CREATE INDEX [IX_Packages_TotalPrice] ON [dbo].[Packages] ([TotalPrice])
    PRINT 'Packages table created successfully'
END
ELSE
    PRINT 'Packages table already exists'

-- ClientPackages table (depends on Clients, Packages)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ClientPackages' AND xtype='U')
BEGIN
    PRINT 'Creating ClientPackages table...'
    CREATE TABLE [dbo].[ClientPackages]
    (
        [ClientPackageId] [int] IDENTITY(1,1) NOT NULL,
        [ClientId] [int] NOT NULL,
        [PackageId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [PurchaseDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ExpiryDate] [datetime] NOT NULL,
        [TotalSessions] [int] NOT NULL,
        [UsedSessions] [int] NOT NULL DEFAULT 0,
        [RemainingCredits] [int] NOT NULL,
        [AmountPaid] [decimal](18,2) NOT NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_ClientPackages] PRIMARY KEY ([ClientPackageId]),
        CONSTRAINT [FK_ClientPackages_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
        CONSTRAINT [FK_ClientPackages_Packages] FOREIGN KEY ([PackageId]) REFERENCES [dbo].[Packages] ([PackageId]),
        CONSTRAINT [FK_ClientPackages_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_ClientPackages_TenantId] ON [dbo].[ClientPackages] ([TenantId])
    CREATE INDEX [IX_ClientPackages_ClientId] ON [dbo].[ClientPackages] ([ClientId])
    CREATE INDEX [IX_ClientPackages_PackageId] ON [dbo].[ClientPackages] ([PackageId])
    CREATE INDEX [IX_ClientPackages_ExpiryDate] ON [dbo].[ClientPackages] ([ExpiryDate])
    CREATE INDEX [IX_ClientPackages_IsActive] ON [dbo].[ClientPackages] ([IsActive])
    PRINT 'ClientPackages table created successfully'
END
ELSE
    PRINT 'ClientPackages table already exists'

-- Bookings table (depends on Tenants, Clients, Services, Staff, Resources)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Bookings' AND xtype='U')
BEGIN
    PRINT 'Creating Bookings table...'
    CREATE TABLE [dbo].[Bookings]
    (
        [BookingId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [ClientId] [int] NOT NULL,
        [ServiceId] [int] NOT NULL,
        [StaffId] [int] NOT NULL,
        [ResourceId] [int] NULL,
        [BookingDate] [date] NOT NULL,
        [StartTime] [time] NOT NULL,
        [EndTime] [time] NOT NULL,
        [BookingStatus] [int] NOT NULL, -- BookingStatus enum
        [ServicePrice] [decimal](18,2) NOT NULL,
        [PaymentMethod] [int] NULL, -- PaymentMethod enum
        [PackageId] [int] NULL,
        [Notes] [nvarchar](1000) NULL,
        [ClientName] [nvarchar](255) NOT NULL,
        [ClientEmail] [nvarchar](255) NOT NULL,
        [ClientPhone] [nvarchar](50) NOT NULL,
        [IsAdvancePayment] [bit] NOT NULL DEFAULT 0,
        [AdvanceAmount] [decimal](18,2) NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Bookings] PRIMARY KEY ([BookingId]),
        CONSTRAINT [FK_Bookings_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [FK_Bookings_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
        CONSTRAINT [FK_Bookings_Services] FOREIGN KEY ([ServiceId]) REFERENCES [dbo].[Services] ([ServiceId]),
        CONSTRAINT [FK_Bookings_Staff] FOREIGN KEY ([StaffId]) REFERENCES [dbo].[Staff] ([StaffId]),
        CONSTRAINT [FK_Bookings_Resources] FOREIGN KEY ([ResourceId]) REFERENCES [dbo].[Resources] ([ResourceId])
    )
    
    CREATE INDEX [IX_Bookings_TenantId] ON [dbo].[Bookings] ([TenantId])
    CREATE INDEX [IX_Bookings_ClientId] ON [dbo].[Bookings] ([ClientId])
    CREATE INDEX [IX_Bookings_ServiceId] ON [dbo].[Bookings] ([ServiceId])
    CREATE INDEX [IX_Bookings_StaffId] ON [dbo].[Bookings] ([StaffId])
    CREATE INDEX [IX_Bookings_ResourceId] ON [dbo].[Bookings] ([ResourceId])
    CREATE INDEX [IX_Bookings_BookingDate] ON [dbo].[Bookings] ([BookingDate])
    CREATE INDEX [IX_Bookings_BookingStatus] ON [dbo].[Bookings] ([BookingStatus])
    CREATE INDEX [IX_Bookings_PaymentMethod] ON [dbo].[Bookings] ([PaymentMethod])
    CREATE INDEX [IX_Bookings_PackageId] ON [dbo].[Bookings] ([PackageId])
    CREATE INDEX [IX_Bookings_Status] ON [dbo].[Bookings] ([Status])
    CREATE INDEX [IX_Bookings_Date_Time] ON [dbo].[Bookings] ([BookingDate], [StartTime], [EndTime])
    CREATE INDEX [IX_Bookings_TenantId_Date] ON [dbo].[Bookings] ([TenantId], [BookingDate])
    PRINT 'Bookings table created successfully'
END
ELSE
    PRINT 'Bookings table already exists'

-- Payments table (depends on Tenants, Clients, Bookings)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Payments' AND xtype='U')
BEGIN
    PRINT 'Creating Payments table...'
    CREATE TABLE [dbo].[Payments]
    (
        [PaymentId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [ClientId] [int] NOT NULL,
        [BookingId] [int] NULL,
        [Amount] [decimal](18,2) NOT NULL,
        [PaymentMethod] [int] NOT NULL, -- PaymentMethod enum
        [PaymentStatus] [int] NOT NULL, -- PaymentStatus enum
        [PaymentDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [Reference] [nvarchar](255) NULL,
        [Description] [nvarchar](500) NULL,
        [ProcessorResponse] [nvarchar](max) NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Payments] PRIMARY KEY ([PaymentId]),
        CONSTRAINT [FK_Payments_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [FK_Payments_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
        CONSTRAINT [FK_Payments_Bookings] FOREIGN KEY ([BookingId]) REFERENCES [dbo].[Bookings] ([BookingId])
    )
    
    CREATE INDEX [IX_Payments_TenantId] ON [dbo].[Payments] ([TenantId])
    CREATE INDEX [IX_Payments_ClientId] ON [dbo].[Payments] ([ClientId])
    CREATE INDEX [IX_Payments_BookingId] ON [dbo].[Payments] ([BookingId])
    CREATE INDEX [IX_Payments_PaymentMethod] ON [dbo].[Payments] ([PaymentMethod])
    CREATE INDEX [IX_Payments_PaymentStatus] ON [dbo].[Payments] ([PaymentStatus])
    CREATE INDEX [IX_Payments_PaymentDate] ON [dbo].[Payments] ([PaymentDate])
    CREATE INDEX [IX_Payments_Reference] ON [dbo].[Payments] ([Reference])
    PRINT 'Payments table created successfully'
END
ELSE
    PRINT 'Payments table already exists'

-- PackageUsage table (depends on ClientPackages, Bookings)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PackageUsage' AND xtype='U')
BEGIN
    PRINT 'Creating PackageUsage table...'
    CREATE TABLE [dbo].[PackageUsage]
    (
        [PackageUsageId] [int] IDENTITY(1,1) NOT NULL,
        [ClientPackageId] [int] NOT NULL,
        [BookingId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [UsageDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [SessionsUsed] [int] NOT NULL DEFAULT 1,
        [Notes] [nvarchar](500) NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_PackageUsage] PRIMARY KEY ([PackageUsageId]),
        CONSTRAINT [FK_PackageUsage_ClientPackages] FOREIGN KEY ([ClientPackageId]) REFERENCES [dbo].[ClientPackages] ([ClientPackageId]),
        CONSTRAINT [FK_PackageUsage_Bookings] FOREIGN KEY ([BookingId]) REFERENCES [dbo].[Bookings] ([BookingId]),
        CONSTRAINT [FK_PackageUsage_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_PackageUsage_TenantId] ON [dbo].[PackageUsage] ([TenantId])
    CREATE INDEX [IX_PackageUsage_ClientPackageId] ON [dbo].[PackageUsage] ([ClientPackageId])
    CREATE INDEX [IX_PackageUsage_BookingId] ON [dbo].[PackageUsage] ([BookingId])
    CREATE INDEX [IX_PackageUsage_UsageDate] ON [dbo].[PackageUsage] ([UsageDate])
    PRINT 'PackageUsage table created successfully'
END
ELSE
    PRINT 'PackageUsage table already exists'

-- Refunds table (depends on Payments)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Refunds' AND xtype='U')
BEGIN
    PRINT 'Creating Refunds table...'
    CREATE TABLE [dbo].[Refunds]
    (
        [RefundId] [int] IDENTITY(1,1) NOT NULL,
        [PaymentId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [Amount] [decimal](18,2) NOT NULL,
        [Reason] [nvarchar](500) NOT NULL,
        [RefundDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [RefundMethod] [nvarchar](100) NOT NULL,
        [ProcessorResponse] [nvarchar](max) NULL,
        [IsProcessed] [bit] NOT NULL DEFAULT 0,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Refunds] PRIMARY KEY ([RefundId]),
        CONSTRAINT [FK_Refunds_Payments] FOREIGN KEY ([PaymentId]) REFERENCES [dbo].[Payments] ([PaymentId]),
        CONSTRAINT [FK_Refunds_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_Refunds_TenantId] ON [dbo].[Refunds] ([TenantId])
    CREATE INDEX [IX_Refunds_PaymentId] ON [dbo].[Refunds] ([PaymentId])
    CREATE INDEX [IX_Refunds_RefundDate] ON [dbo].[Refunds] ([RefundDate])
    CREATE INDEX [IX_Refunds_IsProcessed] ON [dbo].[Refunds] ([IsProcessed])
    PRINT 'Refunds table created successfully'
END
ELSE
    PRINT 'Refunds table already exists'

PRINT 'Phase 6 Complete: Package and Payment tables created (27/36)'
PRINT ''

-- =============================================
-- PHASE 7: Visit and History Tables
-- =============================================

PRINT 'Phase 7: Creating Visit and History Tables...'

-- Visits table (depends on Bookings, Clients, Services, Staff)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Visits' AND xtype='U')
BEGIN
    PRINT 'Creating Visits table...'
    CREATE TABLE [dbo].[Visits]
    (
        [VisitId] [int] IDENTITY(1,1) NOT NULL,
        [BookingId] [int] NOT NULL,
        [ClientId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [VisitDate] [datetime] NOT NULL,
        [CheckInTime] [datetime] NULL,
        [CheckOutTime] [datetime] NULL,
        [VisitStatus] [int] NOT NULL, -- Scheduled, InProgress, Completed, NoShow, Cancelled
        [TotalAmount] [decimal](18,2) NOT NULL,
        [AmountPaid] [decimal](18,2) NOT NULL DEFAULT 0,
        [PaymentStatus] [int] NOT NULL, -- Pending, Paid, PartiallyPaid, Refunded
        [Notes] [nvarchar](1000) NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Visits] PRIMARY KEY ([VisitId]),
        CONSTRAINT [FK_Visits_Bookings] FOREIGN KEY ([BookingId]) REFERENCES [dbo].[Bookings] ([BookingId]),
        CONSTRAINT [FK_Visits_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
        CONSTRAINT [FK_Visits_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_Visits_TenantId] ON [dbo].[Visits] ([TenantId])
    CREATE INDEX [IX_Visits_BookingId] ON [dbo].[Visits] ([BookingId])
    CREATE INDEX [IX_Visits_ClientId] ON [dbo].[Visits] ([ClientId])
    CREATE INDEX [IX_Visits_VisitDate] ON [dbo].[Visits] ([VisitDate])
    CREATE INDEX [IX_Visits_VisitStatus] ON [dbo].[Visits] ([VisitStatus])
    CREATE INDEX [IX_Visits_PaymentStatus] ON [dbo].[Visits] ([PaymentStatus])
    PRINT 'Visits table created successfully'
END
ELSE
    PRINT 'Visits table already exists'

-- VisitServices table (depends on Visits, Services, Staff)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='VisitServices' AND xtype='U')
BEGIN
    PRINT 'Creating VisitServices table...'
    CREATE TABLE [dbo].[VisitServices]
    (
        [VisitServiceId] [int] IDENTITY(1,1) NOT NULL,
        [VisitId] [int] NOT NULL,
        [ServiceId] [int] NOT NULL,
        [StaffId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [StartTime] [datetime] NOT NULL,
        [EndTime] [datetime] NOT NULL,
        [ServicePrice] [decimal](18,2) NOT NULL,
        [ServiceStatus] [int] NOT NULL, -- Scheduled, InProgress, Completed, Cancelled
        [Notes] [nvarchar](1000) NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_VisitServices] PRIMARY KEY ([VisitServiceId]),
        CONSTRAINT [FK_VisitServices_Visits] FOREIGN KEY ([VisitId]) REFERENCES [dbo].[Visits] ([VisitId]),
        CONSTRAINT [FK_VisitServices_Services] FOREIGN KEY ([ServiceId]) REFERENCES [dbo].[Services] ([ServiceId]),
        CONSTRAINT [FK_VisitServices_Staff] FOREIGN KEY ([StaffId]) REFERENCES [dbo].[Staff] ([StaffId]),
        CONSTRAINT [FK_VisitServices_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_VisitServices_TenantId] ON [dbo].[VisitServices] ([TenantId])
    CREATE INDEX [IX_VisitServices_VisitId] ON [dbo].[VisitServices] ([VisitId])
    CREATE INDEX [IX_VisitServices_ServiceId] ON [dbo].[VisitServices] ([ServiceId])
    CREATE INDEX [IX_VisitServices_StaffId] ON [dbo].[VisitServices] ([StaffId])
    CREATE INDEX [IX_VisitServices_StartTime] ON [dbo].[VisitServices] ([StartTime])
    CREATE INDEX [IX_VisitServices_ServiceStatus] ON [dbo].[VisitServices] ([ServiceStatus])
    PRINT 'VisitServices table created successfully'
END
ELSE
    PRINT 'VisitServices table already exists'

-- VisitNotes table (depends on Visits, Staff)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='VisitNotes' AND xtype='U')
BEGIN
    PRINT 'Creating VisitNotes table...'
    CREATE TABLE [dbo].[VisitNotes]
    (
        [VisitNoteId] [int] IDENTITY(1,1) NOT NULL,
        [VisitId] [int] NOT NULL,
        [StaffId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [NoteType] [nvarchar](50) NOT NULL DEFAULT 'General', -- General, Treatment, Observation, etc.
        [Note] [nvarchar](2000) NOT NULL,
        [IsPrivate] [bit] NOT NULL DEFAULT 0,
        [NoteDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_VisitNotes] PRIMARY KEY ([VisitNoteId]),
        CONSTRAINT [FK_VisitNotes_Visits] FOREIGN KEY ([VisitId]) REFERENCES [dbo].[Visits] ([VisitId]),
        CONSTRAINT [FK_VisitNotes_Staff] FOREIGN KEY ([StaffId]) REFERENCES [dbo].[Staff] ([StaffId]),
        CONSTRAINT [FK_VisitNotes_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_VisitNotes_TenantId] ON [dbo].[VisitNotes] ([TenantId])
    CREATE INDEX [IX_VisitNotes_VisitId] ON [dbo].[VisitNotes] ([VisitId])
    CREATE INDEX [IX_VisitNotes_StaffId] ON [dbo].[VisitNotes] ([StaffId])
    CREATE INDEX [IX_VisitNotes_NoteType] ON [dbo].[VisitNotes] ([NoteType])
    CREATE INDEX [IX_VisitNotes_NoteDate] ON [dbo].[VisitNotes] ([NoteDate])
    PRINT 'VisitNotes table created successfully'
END
ELSE
    PRINT 'VisitNotes table already exists'

-- AppointmentHistory table (depends on Bookings, Clients, Staff)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='AppointmentHistory' AND xtype='U')
BEGIN
    PRINT 'Creating AppointmentHistory table...'
    CREATE TABLE [dbo].[AppointmentHistory]
    (
        [AppointmentHistoryId] [int] IDENTITY(1,1) NOT NULL,
        [BookingId] [int] NOT NULL,
        [ClientId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [ActionType] [nvarchar](50) NOT NULL, -- Created, Modified, Cancelled, Completed, NoShow, etc.
        [ActionDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ActionBy] [nvarchar](255) NOT NULL,
        [PreviousValues] [nvarchar](max) NULL, -- JSON of previous values
        [NewValues] [nvarchar](max) NULL, -- JSON of new values
        [Notes] [nvarchar](1000) NULL,
        [IPAddress] [nvarchar](50) NULL,
        [UserAgent] [nvarchar](1000) NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_AppointmentHistory] PRIMARY KEY ([AppointmentHistoryId]),
        CONSTRAINT [FK_AppointmentHistory_Bookings] FOREIGN KEY ([BookingId]) REFERENCES [dbo].[Bookings] ([BookingId]),
        CONSTRAINT [FK_AppointmentHistory_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
        CONSTRAINT [FK_AppointmentHistory_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_AppointmentHistory_TenantId] ON [dbo].[AppointmentHistory] ([TenantId])
    CREATE INDEX [IX_AppointmentHistory_BookingId] ON [dbo].[AppointmentHistory] ([BookingId])
    CREATE INDEX [IX_AppointmentHistory_ClientId] ON [dbo].[AppointmentHistory] ([ClientId])
    CREATE INDEX [IX_AppointmentHistory_ActionType] ON [dbo].[AppointmentHistory] ([ActionType])
    CREATE INDEX [IX_AppointmentHistory_ActionDate] ON [dbo].[AppointmentHistory] ([ActionDate])
    CREATE INDEX [IX_AppointmentHistory_ActionBy] ON [dbo].[AppointmentHistory] ([ActionBy])
    PRINT 'AppointmentHistory table created successfully'
END
ELSE
    PRINT 'AppointmentHistory table already exists'

PRINT 'Phase 7 Complete: Visit and History tables created (31/36)'
PRINT ''

-- =============================================
-- PHASE 8: Inventory Tables
-- =============================================

PRINT 'Phase 8: Creating Inventory Tables...'

-- Suppliers table (depends on Tenants)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Suppliers' AND xtype='U')
BEGIN
    PRINT 'Creating Suppliers table...'
    CREATE TABLE [dbo].[Suppliers]
    (
        [SupplierId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [Name] [nvarchar](255) NOT NULL,
        [ContactPerson] [nvarchar](255) NULL,
        [Email] [nvarchar](255) NULL,
        [Phone] [nvarchar](50) NULL,
        [Address] [nvarchar](500) NULL,
        [City] [nvarchar](100) NULL,
        [Country] [nvarchar](100) NULL,
        [PaymentTerms] [nvarchar](255) NULL,
        [Notes] [nvarchar](1000) NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Suppliers] PRIMARY KEY ([SupplierId]),
        CONSTRAINT [FK_Suppliers_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_Suppliers_TenantId] ON [dbo].[Suppliers] ([TenantId])
    CREATE INDEX [IX_Suppliers_Name] ON [dbo].[Suppliers] ([Name])
    CREATE INDEX [IX_Suppliers_IsActive] ON [dbo].[Suppliers] ([IsActive])
    PRINT 'Suppliers table created successfully'
END
ELSE
    PRINT 'Suppliers table already exists'

-- Products table (depends on Tenants, Suppliers)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Products' AND xtype='U')
BEGIN
    PRINT 'Creating Products table...'
    CREATE TABLE [dbo].[Products]
    (
        [ProductId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [SupplierId] [int] NULL,
        [Name] [nvarchar](255) NOT NULL,
        [Description] [nvarchar](1000) NULL,
        [SKU] [nvarchar](100) NOT NULL,
        [Category] [nvarchar](100) NOT NULL,
        [Brand] [nvarchar](100) NULL,
        [Unit] [nvarchar](50) NOT NULL DEFAULT 'pcs',
        [CostPrice] [decimal](18,2) NOT NULL,
        [SellingPrice] [decimal](18,2) NOT NULL,
        [MinimumStock] [int] NOT NULL DEFAULT 10,
        [ImageUrl] [nvarchar](500) NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Products] PRIMARY KEY ([ProductId]),
        CONSTRAINT [FK_Products_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [FK_Products_Suppliers] FOREIGN KEY ([SupplierId]) REFERENCES [dbo].[Suppliers] ([SupplierId]),
        CONSTRAINT [UK_Products_TenantId_SKU] UNIQUE ([TenantId], [SKU])
    )
    
    CREATE INDEX [IX_Products_TenantId] ON [dbo].[Products] ([TenantId])
    CREATE INDEX [IX_Products_SupplierId] ON [dbo].[Products] ([SupplierId])
    CREATE INDEX [IX_Products_Category] ON [dbo].[Products] ([Category])
    CREATE INDEX [IX_Products_SKU] ON [dbo].[Products] ([SKU])
    CREATE INDEX [IX_Products_IsActive] ON [dbo].[Products] ([IsActive])
    PRINT 'Products table created successfully'
END
ELSE
    PRINT 'Products table already exists'

-- Inventory table (depends on Products)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Inventory' AND xtype='U')
BEGIN
    PRINT 'Creating Inventory table...'
    CREATE TABLE [dbo].[Inventory]
    (
        [InventoryId] [int] IDENTITY(1,1) NOT NULL,
        [ProductId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [CurrentStock] [int] NOT NULL DEFAULT 0,
        [ReservedStock] [int] NOT NULL DEFAULT 0,
        [AvailableStock] [int] NOT NULL DEFAULT 0,
        [ReorderLevel] [int] NOT NULL DEFAULT 10,
        [MaxStock] [int] NULL,
        [LastRestockDate] [datetime] NULL,
        [LastSaleDate] [datetime] NULL,
        [StockValue] [decimal](18,2) NOT NULL DEFAULT 0,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Inventory] PRIMARY KEY ([InventoryId]),
        CONSTRAINT [FK_Inventory_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId]),
        CONSTRAINT [FK_Inventory_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [UK_Inventory_ProductId] UNIQUE ([ProductId])
    )
    
    CREATE INDEX [IX_Inventory_TenantId] ON [dbo].[Inventory] ([TenantId])
    CREATE INDEX [IX_Inventory_ProductId] ON [dbo].[Inventory] ([ProductId])
    CREATE INDEX [IX_Inventory_CurrentStock] ON [dbo].[Inventory] ([CurrentStock])
    CREATE INDEX [IX_Inventory_ReorderLevel] ON [dbo].[Inventory] ([ReorderLevel])
    CREATE INDEX [IX_Inventory_LastRestockDate] ON [dbo].[Inventory] ([LastRestockDate])
    PRINT 'Inventory table created successfully'
END
ELSE
    PRINT 'Inventory table already exists'

-- StockMovements table (depends on Products)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='StockMovements' AND xtype='U')
BEGIN
    PRINT 'Creating StockMovements table...'
    CREATE TABLE [dbo].[StockMovements]
    (
        [StockMovementId] [int] IDENTITY(1,1) NOT NULL,
        [ProductId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [MovementType] [nvarchar](50) NOT NULL, -- StockIn, StockOut, Adjustment, Sale, Return
        [Quantity] [int] NOT NULL,
        [PreviousStock] [int] NOT NULL,
        [NewStock] [int] NOT NULL,
        [UnitCost] [decimal](18,2) NULL,
        [TotalCost] [decimal](18,2) NULL,
        [Reason] [nvarchar](255) NULL,
        [Reference] [nvarchar](255) NULL, -- Invoice number, sale ID, etc.
        [MovementDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_StockMovements] PRIMARY KEY ([StockMovementId]),
        CONSTRAINT [FK_StockMovements_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId]),
        CONSTRAINT [FK_StockMovements_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_StockMovements_TenantId] ON [dbo].[StockMovements] ([TenantId])
    CREATE INDEX [IX_StockMovements_ProductId] ON [dbo].[StockMovements] ([ProductId])
    CREATE INDEX [IX_StockMovements_MovementType] ON [dbo].[StockMovements] ([MovementType])
    CREATE INDEX [IX_StockMovements_MovementDate] ON [dbo].[StockMovements] ([MovementDate])
    CREATE INDEX [IX_StockMovements_Reference] ON [dbo].[StockMovements] ([Reference])
    PRINT 'StockMovements table created successfully'
END
ELSE
    PRINT 'StockMovements table already exists'

PRINT 'Phase 8 Complete: Inventory tables created (35/36)'
PRINT ''

-- =============================================
-- PHASE 9: Sales Tables
-- =============================================

PRINT 'Phase 9: Creating Sales Tables...'

-- QuickSales table (depends on Tenants, Staff)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='QuickSales' AND xtype='U')
BEGIN
    PRINT 'Creating QuickSales table...'
    CREATE TABLE [dbo].[QuickSales]
    (
        [QuickSaleId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [StaffId] [int] NOT NULL,
        [ClientId] [int] NULL, -- Optional for walk-in sales
        [SaleDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [TotalAmount] [decimal](18,2) NOT NULL,
        [PaymentMethod] [int] NOT NULL, -- PaymentMethod enum
        [PaymentStatus] [int] NOT NULL, -- PaymentStatus enum
        [Notes] [nvarchar](1000) NULL,
        [Receipt] [nvarchar](50) NOT NULL, -- Receipt number
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_QuickSales] PRIMARY KEY ([QuickSaleId]),
        CONSTRAINT [FK_QuickSales_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [FK_QuickSales_Staff] FOREIGN KEY ([StaffId]) REFERENCES [dbo].[Staff] ([StaffId]),
        CONSTRAINT [FK_QuickSales_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId])
    )
    
    CREATE INDEX [IX_QuickSales_TenantId] ON [dbo].[QuickSales] ([TenantId])
    CREATE INDEX [IX_QuickSales_StaffId] ON [dbo].[QuickSales] ([StaffId])
    CREATE INDEX [IX_QuickSales_ClientId] ON [dbo].[QuickSales] ([ClientId])
    CREATE INDEX [IX_QuickSales_SaleDate] ON [dbo].[QuickSales] ([SaleDate])
    CREATE INDEX [IX_QuickSales_PaymentMethod] ON [dbo].[QuickSales] ([PaymentMethod])
    CREATE INDEX [IX_QuickSales_PaymentStatus] ON [dbo].[QuickSales] ([PaymentStatus])
    CREATE INDEX [IX_QuickSales_Receipt] ON [dbo].[QuickSales] ([Receipt])
    PRINT 'QuickSales table created successfully'
END
ELSE
    PRINT 'QuickSales table already exists'

-- QuickSaleItems table (depends on QuickSales, Products)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='QuickSaleItems' AND xtype='U')
BEGIN
    PRINT 'Creating QuickSaleItems table...'
    CREATE TABLE [dbo].[QuickSaleItems]
    (
        [QuickSaleItemId] [int] IDENTITY(1,1) NOT NULL,
        [QuickSaleId] [int] NOT NULL,
        [ProductId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [Quantity] [int] NOT NULL,
        [UnitPrice] [decimal](18,2) NOT NULL,
        [TotalPrice] [decimal](18,2) NOT NULL,
        [Discount] [decimal](18,2) NOT NULL DEFAULT 0,
        [Notes] [nvarchar](500) NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_QuickSaleItems] PRIMARY KEY ([QuickSaleItemId]),
        CONSTRAINT [FK_QuickSaleItems_QuickSales] FOREIGN KEY ([QuickSaleId]) REFERENCES [dbo].[QuickSales] ([QuickSaleId]),
        CONSTRAINT [FK_QuickSaleItems_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId]),
        CONSTRAINT [FK_QuickSaleItems_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_QuickSaleItems_TenantId] ON [dbo].[QuickSaleItems] ([TenantId])
    CREATE INDEX [IX_QuickSaleItems_QuickSaleId] ON [dbo].[QuickSaleItems] ([QuickSaleId])
    CREATE INDEX [IX_QuickSaleItems_ProductId] ON [dbo].[QuickSaleItems] ([ProductId])
    CREATE INDEX [IX_QuickSaleItems_Quantity] ON [dbo].[QuickSaleItems] ([Quantity])
    CREATE INDEX [IX_QuickSaleItems_TotalPrice] ON [dbo].[QuickSaleItems] ([TotalPrice])
    PRINT 'QuickSaleItems table created successfully'
END
ELSE
    PRINT 'QuickSaleItems table already exists'

PRINT 'Phase 9 Complete: Sales tables created (36/36)'
PRINT ''

-- =============================================
-- FINAL: Insert Basic Seed Data
-- =============================================

PRINT 'Inserting seed data...'

-- Insert default tenant if not exists
IF NOT EXISTS (SELECT * FROM [dbo].[Tenants] WHERE [Domain] = 'localhost')
BEGIN
    INSERT INTO [dbo].[Tenants] ([Name], [Domain], [ContactEmail], [CreatedBy], [ModifiedBy])
    VALUES ('Demo Wellness Spa', 'localhost', 'admin@localhost.com', 'system', 'system')
    PRINT 'Default tenant created'
END

-- Insert default service category
IF NOT EXISTS (SELECT * FROM [dbo].[ServiceCategories] WHERE [Name] = 'Massage Therapy')
BEGIN
    DECLARE @TenantId INT = (SELECT TOP 1 [TenantId] FROM [dbo].[Tenants] WHERE [Domain] = 'localhost')
    
    INSERT INTO [dbo].[ServiceCategories] ([TenantId], [Name], [Description], [CreatedBy], [ModifiedBy])
    VALUES (@TenantId, 'Massage Therapy', 'Professional massage and bodywork services', 'system', 'system')
    PRINT 'Default service category created'
END

-- Insert default service
IF NOT EXISTS (SELECT * FROM [dbo].[Services] WHERE [Name] = 'Deep Tissue Massage')
BEGIN
    DECLARE @TenantId INT = (SELECT TOP 1 [TenantId] FROM [dbo].[Tenants] WHERE [Domain] = 'localhost')
    DECLARE @CategoryId INT = (SELECT TOP 1 [ServiceCategoryId] FROM [dbo].[ServiceCategories] WHERE [Name] = 'Massage Therapy' AND [TenantId] = @TenantId)
    
    INSERT INTO [dbo].[Services] ([TenantId], [ServiceCategoryId], [Name], [Description], [Duration], [Price], [CreatedBy], [ModifiedBy])
    VALUES (@TenantId, @CategoryId, 'Deep Tissue Massage', '60-minute therapeutic deep tissue massage', 60, 100.00, 'system', 'system')
    PRINT 'Default service created'
END

-- Insert default resource
IF NOT EXISTS (SELECT * FROM [dbo].[Resources] WHERE [Name] = 'Massage Room 1')
BEGIN
    DECLARE @TenantId INT = (SELECT TOP 1 [TenantId] FROM [dbo].[Tenants] WHERE [Domain] = 'localhost')
    
    INSERT INTO [dbo].[Resources] ([TenantId], [Name], [ResourceType], [Description], [CreatedBy], [ModifiedBy])
    VALUES (@TenantId, 'Massage Room 1', 'Room', 'Main massage therapy room', 'system', 'system')
    PRINT 'Default resource created'
END

PRINT ''
PRINT '========================================='
PRINT 'WellnessSpa Complete Database Deployment'
PRINT '========================================='
PRINT 'SUCCESS: All 36 tables created!'
PRINT ''
PRINT 'Connection Details:'
PRINT 'Server: DESKTOP-EIO2JN4\SQLEXPRESS01'
PRINT 'Database: SchedulerDB'
PRINT 'Authentication: Windows Authentication'
PRINT ''
PRINT 'Tables Created:'
PRINT '- Identity: 5 tables (Tenants, Users, UserProfiles, UserSessions, UserRoles)'
PRINT '- Business: 4 tables (BusinessSettings, ServiceCategories, PaymentMethods, NotificationTemplates)'
PRINT '- Services: 4 tables (Services, Resources, ServiceResources, ResourceAvailability)'
PRINT '- Staff: 3 tables (Staff, StaffAvailability, StaffServices)'
PRINT '- Clients: 4 tables (Clients, ClientProfiles, ClientNotes, ClientConsents)'
PRINT '- Packages: 7 tables (Packages, ClientPackages, Bookings, Payments, PackageUsage, Refunds)'
PRINT '- Visits: 4 tables (Visits, VisitServices, VisitNotes, AppointmentHistory)'
PRINT '- Inventory: 4 tables (Suppliers, Products, Inventory, StockMovements)'
PRINT '- Sales: 2 tables (QuickSales, QuickSaleItems)'
PRINT ''
PRINT 'Run VerifyDeployment.sql to verify all tables were created correctly.'
PRINT 'Deployment completed at: ' + CONVERT(varchar, GETDATE(), 120)
GO