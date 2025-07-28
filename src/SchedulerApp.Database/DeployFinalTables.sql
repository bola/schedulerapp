-- WellnessSpa Database - Final Tables Creation Script
-- Run this after DeployRemainingTables.sql

USE [SchedulerDB]
GO

PRINT 'Final Phase: Creating Booking, Payment, and Inventory Tables...'
PRINT ''

-- =============================================
-- Booking Tables
-- =============================================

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

-- =============================================
-- Payment Tables
-- =============================================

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

-- =============================================
-- Inventory Tables
-- =============================================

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

-- Insert basic seed data
PRINT ''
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
PRINT 'WellnessSpa Database Deployment Complete!'
PRINT '========================================='
PRINT ''
PRINT 'Connection Details:'
PRINT 'Server: DESKTOP-EIO2JN4\SQLEXPRESS01'
PRINT 'Database: SchedulerDB'
PRINT 'Authentication: Windows Authentication'
PRINT ''
PRINT 'Run VerifyDeployment.sql to verify all tables were created.'
GO