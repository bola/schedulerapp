-- WellnessSpa Database Manual Deployment Script
-- Run this script against your SQL Server instance to create the database schema

USE [SchedulerDB]
GO

-- Create database if not exists (run this against master database first)
-- IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'SchedulerDB')
-- BEGIN
--     CREATE DATABASE [SchedulerDB]
-- END
-- GO

-- Switch to the target database
-- USE [SchedulerDB]
-- GO

-- =============================================
-- Identity Tables
-- =============================================

-- Tenants table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Tenants' AND xtype='U')
BEGIN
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
END
GO

-- Users table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[Users]
    (
        [UserId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [Email] [nvarchar](255) NOT NULL,
        [PasswordHash] [nvarchar](500) NOT NULL,
        [FirstName] [nvarchar](100) NOT NULL,
        [LastName] [nvarchar](100) NOT NULL,
        [Phone] [nvarchar](50) NULL,
        [UserRole] [int] NOT NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [LastLoginDate] [datetime] NULL,
        [EmailVerified] [bit] NOT NULL DEFAULT 0,
        [EmailVerificationToken] [nvarchar](255) NULL,
        [PasswordResetToken] [nvarchar](255) NULL,
        [PasswordResetExpiry] [datetime] NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Users] PRIMARY KEY ([UserId]),
        CONSTRAINT [FK_Users_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [UK_Users_Email] UNIQUE ([Email])
    )
    
    CREATE INDEX [IX_Users_TenantId] ON [dbo].[Users] ([TenantId])
    CREATE INDEX [IX_Users_Email] ON [dbo].[Users] ([Email])
    CREATE INDEX [IX_Users_UserRole] ON [dbo].[Users] ([UserRole])
    CREATE INDEX [IX_Users_IsActive] ON [dbo].[Users] ([IsActive])
    CREATE INDEX [IX_Users_Status] ON [dbo].[Users] ([Status])
END
GO

-- =============================================
-- Business Configuration Tables
-- =============================================

-- ServiceCategories table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ServiceCategories' AND xtype='U')
BEGIN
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
END
GO

-- Services table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Services' AND xtype='U')
BEGIN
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
END
GO

-- Resources table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Resources' AND xtype='U')
BEGIN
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
END
GO

-- =============================================
-- Staff Tables
-- =============================================

-- Staff table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Staff' AND xtype='U')
BEGIN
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
END
GO

-- =============================================
-- Client Tables
-- =============================================

-- Clients table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Clients' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[Clients]
    (
        [ClientId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [FirstName] [nvarchar](100) NOT NULL,
        [LastName] [nvarchar](100) NOT NULL,
        [Email] [nvarchar](255) NOT NULL,
        [Phone] [nvarchar](50) NOT NULL,
        [DateOfBirth] [date] NULL,
        [Gender] [nvarchar](10) NULL,
        [Address] [nvarchar](500) NULL,
        [City] [nvarchar](100) NULL,
        [Country] [nvarchar](100) NULL,
        [EmergencyContact] [nvarchar](255) NULL,
        [EmergencyPhone] [nvarchar](50) NULL,
        [ClientType] [nvarchar](50) NOT NULL DEFAULT 'Regular', -- Regular, VIP, New
        [Source] [nvarchar](100) NULL, -- How they found us
        [Notes] [nvarchar](2000) NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Clients] PRIMARY KEY ([ClientId]),
        CONSTRAINT [FK_Clients_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_Clients_TenantId] ON [dbo].[Clients] ([TenantId])
    CREATE INDEX [IX_Clients_Email] ON [dbo].[Clients] ([Email])
    CREATE INDEX [IX_Clients_Phone] ON [dbo].[Clients] ([Phone])
    CREATE INDEX [IX_Clients_ClientType] ON [dbo].[Clients] ([ClientType])
    CREATE INDEX [IX_Clients_Status] ON [dbo].[Clients] ([Status])
END
GO

-- =============================================
-- Booking Tables
-- =============================================

-- Bookings table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Bookings' AND xtype='U')
BEGIN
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
    CREATE INDEX [IX_Bookings_TenantId_Date] ON [dbo].[Bookings] ([TenantId], [BookingDate])
END
GO

-- =============================================
-- Payment Tables
-- =============================================

-- Payments table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Payments' AND xtype='U')
BEGIN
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
END
GO

-- =============================================
-- Seed Data
-- =============================================

-- Insert default tenant
IF NOT EXISTS (SELECT * FROM [dbo].[Tenants] WHERE [Domain] = 'localhost')
BEGIN
    INSERT INTO [dbo].[Tenants] ([Name], [Domain], [ContactEmail], [CreatedBy], [ModifiedBy])
    VALUES ('Demo Wellness Spa', 'localhost', 'admin@localhost.com', 'system', 'system')
END
GO

-- Insert default service category
IF NOT EXISTS (SELECT * FROM [dbo].[ServiceCategories] WHERE [Name] = 'Massage Therapy')
BEGIN
    DECLARE @TenantId INT = (SELECT TOP 1 [TenantId] FROM [dbo].[Tenants] WHERE [Domain] = 'localhost')
    
    INSERT INTO [dbo].[ServiceCategories] ([TenantId], [Name], [Description], [CreatedBy], [ModifiedBy])
    VALUES (@TenantId, 'Massage Therapy', 'Professional massage and bodywork services', 'system', 'system')
END
GO

-- Insert default service
IF NOT EXISTS (SELECT * FROM [dbo].[Services] WHERE [Name] = 'Deep Tissue Massage')
BEGIN
    DECLARE @TenantId INT = (SELECT TOP 1 [TenantId] FROM [dbo].[Tenants] WHERE [Domain] = 'localhost')
    DECLARE @CategoryId INT = (SELECT TOP 1 [ServiceCategoryId] FROM [dbo].[ServiceCategories] WHERE [Name] = 'Massage Therapy' AND [TenantId] = @TenantId)
    
    INSERT INTO [dbo].[Services] ([TenantId], [ServiceCategoryId], [Name], [Description], [Duration], [Price], [CreatedBy], [ModifiedBy])
    VALUES (@TenantId, @CategoryId, 'Deep Tissue Massage', '60-minute therapeutic deep tissue massage', 60, 100.00, 'system', 'system')
END
GO

-- Insert default resource
IF NOT EXISTS (SELECT * FROM [dbo].[Resources] WHERE [Name] = 'Massage Room 1')
BEGIN
    DECLARE @TenantId INT = (SELECT TOP 1 [TenantId] FROM [dbo].[Tenants] WHERE [Domain] = 'localhost')
    
    INSERT INTO [dbo].[Resources] ([TenantId], [Name], [ResourceType], [Description], [CreatedBy], [ModifiedBy])
    VALUES (@TenantId, 'Massage Room 1', 'Room', 'Main massage therapy room', 'system', 'system')
END
GO

PRINT 'Database deployment completed successfully!'
PRINT 'You can now connect to the database using:'
PRINT 'Server: DESKTOP-EIO2JN4\SQLEXPRESS01'
PRINT 'Database: SchedulerDB'
PRINT 'Authentication: Windows Authentication'
GO