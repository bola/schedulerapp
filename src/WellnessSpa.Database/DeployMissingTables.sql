-- WellnessSpa Database - Missing Tables Creation Script
-- This script creates all the missing tables that weren't included in previous scripts

USE [SchedulerDB]
GO

PRINT 'Creating Missing Tables for WellnessSpa Database...'
PRINT ''

-- =============================================
-- Additional Client Tables
-- =============================================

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

-- =============================================
-- Visit Management Tables
-- =============================================

-- Visits table (depends on Bookings, Clients, Services, Staff)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Visits' AND xtype='U')
BEGIN
    PRINT 'Creating Visits table...'
    CREATE TABLE [dbo].[Visits]
    (
        [VisitId] [int] IDENTITY(1,1) NOT NULL,
        [BookingId] [int] NULL, -- Can be null for walk-ins
        [TenantId] [int] NOT NULL,
        [ClientId] [int] NOT NULL,
        [ServiceId] [int] NOT NULL,
        [StaffId] [int] NOT NULL,
        [ResourceId] [int] NULL,
        [VisitDate] [date] NOT NULL,
        [CheckInTime] [datetime] NULL,
        [StartTime] [datetime] NULL,
        [EndTime] [datetime] NULL,
        [VisitStatus] [int] NOT NULL, -- CheckedIn, InProgress, Completed, NoShow
        [ActualDuration] [int] NULL, -- Actual minutes spent
        [ServicePrice] [decimal](18,2) NOT NULL,
        [PaymentStatus] [int] NOT NULL DEFAULT 0, -- Unpaid, Paid, Partial, etc.
        [Notes] [nvarchar](2000) NULL,
        [ClientSatisfaction] [int] NULL, -- 1-5 rating
        [IsWalkIn] [bit] NOT NULL DEFAULT 0,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Visits] PRIMARY KEY ([VisitId]),
        CONSTRAINT [FK_Visits_Bookings] FOREIGN KEY ([BookingId]) REFERENCES [dbo].[Bookings] ([BookingId]),
        CONSTRAINT [FK_Visits_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [FK_Visits_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
        CONSTRAINT [FK_Visits_Services] FOREIGN KEY ([ServiceId]) REFERENCES [dbo].[Services] ([ServiceId]),
        CONSTRAINT [FK_Visits_Staff] FOREIGN KEY ([StaffId]) REFERENCES [dbo].[Staff] ([StaffId]),
        CONSTRAINT [FK_Visits_Resources] FOREIGN KEY ([ResourceId]) REFERENCES [dbo].[Resources] ([ResourceId])
    )
    
    CREATE INDEX [IX_Visits_TenantId] ON [dbo].[Visits] ([TenantId])
    CREATE INDEX [IX_Visits_BookingId] ON [dbo].[Visits] ([BookingId])
    CREATE INDEX [IX_Visits_ClientId] ON [dbo].[Visits] ([ClientId])
    CREATE INDEX [IX_Visits_StaffId] ON [dbo].[Visits] ([StaffId])
    CREATE INDEX [IX_Visits_ServiceId] ON [dbo].[Visits] ([ServiceId])
    CREATE INDEX [IX_Visits_ResourceId] ON [dbo].[Visits] ([ResourceId])
    CREATE INDEX [IX_Visits_VisitDate] ON [dbo].[Visits] ([VisitDate])
    CREATE INDEX [IX_Visits_VisitStatus] ON [dbo].[Visits] ([VisitStatus])
    CREATE INDEX [IX_Visits_PaymentStatus] ON [dbo].[Visits] ([PaymentStatus])
    CREATE INDEX [IX_Visits_IsWalkIn] ON [dbo].[Visits] ([IsWalkIn])
    PRINT 'Visits table created successfully'
END
ELSE
    PRINT 'Visits table already exists'

-- VisitNotes table (depends on Visits)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='VisitNotes' AND xtype='U')
BEGIN
    PRINT 'Creating VisitNotes table...'
    CREATE TABLE [dbo].[VisitNotes]
    (
        [VisitNoteId] [int] IDENTITY(1,1) NOT NULL,
        [VisitId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [NoteType] [nvarchar](50) NOT NULL DEFAULT 'Treatment', -- Treatment, Observation, Issue, etc.
        [Note] [nvarchar](2000) NOT NULL,
        [IsPrivate] [bit] NOT NULL DEFAULT 0,
        [Timestamp] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_VisitNotes] PRIMARY KEY ([VisitNoteId]),
        CONSTRAINT [FK_VisitNotes_Visits] FOREIGN KEY ([VisitId]) REFERENCES [dbo].[Visits] ([VisitId]),
        CONSTRAINT [FK_VisitNotes_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_VisitNotes_TenantId] ON [dbo].[VisitNotes] ([TenantId])
    CREATE INDEX [IX_VisitNotes_VisitId] ON [dbo].[VisitNotes] ([VisitId])
    CREATE INDEX [IX_VisitNotes_NoteType] ON [dbo].[VisitNotes] ([NoteType])
    CREATE INDEX [IX_VisitNotes_Timestamp] ON [dbo].[VisitNotes] ([Timestamp])
    PRINT 'VisitNotes table created successfully'
END
ELSE
    PRINT 'VisitNotes table already exists'

-- VisitServices table (depends on Visits, Services) - for multiple services per visit
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='VisitServices' AND xtype='U')
BEGIN
    PRINT 'Creating VisitServices table...'
    CREATE TABLE [dbo].[VisitServices]
    (
        [VisitServiceId] [int] IDENTITY(1,1) NOT NULL,
        [VisitId] [int] NOT NULL,
        [ServiceId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [ServicePrice] [decimal](18,2) NOT NULL,
        [StartTime] [datetime] NULL,
        [EndTime] [datetime] NULL,
        [Duration] [int] NULL, -- Actual duration in minutes
        [Notes] [nvarchar](1000) NULL,
        [IsCompleted] [bit] NOT NULL DEFAULT 0,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_VisitServices] PRIMARY KEY ([VisitServiceId]),
        CONSTRAINT [FK_VisitServices_Visits] FOREIGN KEY ([VisitId]) REFERENCES [dbo].[Visits] ([VisitId]),
        CONSTRAINT [FK_VisitServices_Services] FOREIGN KEY ([ServiceId]) REFERENCES [dbo].[Services] ([ServiceId]),
        CONSTRAINT [FK_VisitServices_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_VisitServices_TenantId] ON [dbo].[VisitServices] ([TenantId])
    CREATE INDEX [IX_VisitServices_VisitId] ON [dbo].[VisitServices] ([VisitId])
    CREATE INDEX [IX_VisitServices_ServiceId] ON [dbo].[VisitServices] ([ServiceId])
    CREATE INDEX [IX_VisitServices_IsCompleted] ON [dbo].[VisitServices] ([IsCompleted])
    PRINT 'VisitServices table created successfully'
END
ELSE
    PRINT 'VisitServices table already exists'

-- AppointmentHistory table (depends on Bookings) - audit trail for booking changes
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='AppointmentHistory' AND xtype='U')
BEGIN
    PRINT 'Creating AppointmentHistory table...'
    CREATE TABLE [dbo].[AppointmentHistory]
    (
        [AppointmentHistoryId] [int] IDENTITY(1,1) NOT NULL,
        [BookingId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [Action] [nvarchar](50) NOT NULL, -- Created, Modified, Cancelled, Rescheduled, etc.
        [OldValues] [nvarchar](max) NULL, -- JSON of old values
        [NewValues] [nvarchar](max) NULL, -- JSON of new values
        [Reason] [nvarchar](500) NULL,
        [ActionDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ActionBy] [nvarchar](255) NOT NULL,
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
        CONSTRAINT [FK_AppointmentHistory_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_AppointmentHistory_TenantId] ON [dbo].[AppointmentHistory] ([TenantId])
    CREATE INDEX [IX_AppointmentHistory_BookingId] ON [dbo].[AppointmentHistory] ([BookingId])
    CREATE INDEX [IX_AppointmentHistory_Action] ON [dbo].[AppointmentHistory] ([Action])
    CREATE INDEX [IX_AppointmentHistory_ActionDate] ON [dbo].[AppointmentHistory] ([ActionDate])
    CREATE INDEX [IX_AppointmentHistory_ActionBy] ON [dbo].[AppointmentHistory] ([ActionBy])
    PRINT 'AppointmentHistory table created successfully'
END
ELSE
    PRINT 'AppointmentHistory table already exists'

-- =============================================
-- Service Resources and Additional Configuration
-- =============================================

-- ServiceResources table (depends on Services, Resources) - which resources can be used for which services
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ServiceResources' AND xtype='U')
BEGIN
    PRINT 'Creating ServiceResources table...'
    CREATE TABLE [dbo].[ServiceResources]
    (
        [ServiceResourceId] [int] IDENTITY(1,1) NOT NULL,
        [ServiceId] [int] NOT NULL,
        [ResourceId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [SetupTime] [int] NOT NULL DEFAULT 0, -- Setup time in minutes
        [CleanupTime] [int] NOT NULL DEFAULT 0, -- Cleanup time in minutes
        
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
    CREATE INDEX [IX_ServiceResources_IsActive] ON [dbo].[ServiceResources] ([IsActive])
    PRINT 'ServiceResources table created successfully'
END
ELSE
    PRINT 'ServiceResources table already exists'

-- ResourceAvailability table (depends on Resources) - for blocking resource availability
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ResourceAvailability' AND xtype='U')
BEGIN
    PRINT 'Creating ResourceAvailability table...'
    CREATE TABLE [dbo].[ResourceAvailability]
    (
        [ResourceAvailabilityId] [int] IDENTITY(1,1) NOT NULL,
        [ResourceId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [Date] [date] NOT NULL,
        [StartTime] [time] NOT NULL,
        [EndTime] [time] NOT NULL,
        [IsAvailable] [bit] NOT NULL DEFAULT 1, -- False for maintenance, etc.
        [Reason] [nvarchar](500) NULL, -- Maintenance, Repair, etc.
        [BlockType] [nvarchar](50) NOT NULL DEFAULT 'Maintenance', -- Maintenance, Cleaning, Repair
        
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
    CREATE INDEX [IX_ResourceAvailability_Date] ON [dbo].[ResourceAvailability] ([Date])
    CREATE INDEX [IX_ResourceAvailability_IsAvailable] ON [dbo].[ResourceAvailability] ([IsAvailable])
    CREATE INDEX [IX_ResourceAvailability_Date_Time] ON [dbo].[ResourceAvailability] ([Date], [StartTime], [EndTime])
    PRINT 'ResourceAvailability table created successfully'
END
ELSE
    PRINT 'ResourceAvailability table already exists'

-- =============================================
-- Package Management Tables
-- =============================================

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
        [ExpirationDate] [datetime] NOT NULL,
        [TotalSessions] [int] NOT NULL,
        [UsedSessions] [int] NOT NULL DEFAULT 0,
        [RemainingCredits] [int] NOT NULL,
        [TotalPaid] [decimal](18,2) NOT NULL,
        [PaymentId] [int] NULL, -- Link to payment record
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [PackageStatus] [int] NOT NULL DEFAULT 1, -- Active, Expired, Completed, Suspended
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_ClientPackages] PRIMARY KEY ([ClientPackageId]),
        CONSTRAINT [FK_ClientPackages_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
        CONSTRAINT [FK_ClientPackages_Packages] FOREIGN KEY ([PackageId]) REFERENCES [dbo].[Packages] ([PackageId]),
        CONSTRAINT [FK_ClientPackages_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [FK_ClientPackages_Payments] FOREIGN KEY ([PaymentId]) REFERENCES [dbo].[Payments] ([PaymentId])
    )
    
    CREATE INDEX [IX_ClientPackages_TenantId] ON [dbo].[ClientPackages] ([TenantId])
    CREATE INDEX [IX_ClientPackages_ClientId] ON [dbo].[ClientPackages] ([ClientId])
    CREATE INDEX [IX_ClientPackages_PackageId] ON [dbo].[ClientPackages] ([PackageId])
    CREATE INDEX [IX_ClientPackages_PaymentId] ON [dbo].[ClientPackages] ([PaymentId])
    CREATE INDEX [IX_ClientPackages_ExpirationDate] ON [dbo].[ClientPackages] ([ExpirationDate])
    CREATE INDEX [IX_ClientPackages_PackageStatus] ON [dbo].[ClientPackages] ([PackageStatus])
    CREATE INDEX [IX_ClientPackages_IsActive] ON [dbo].[ClientPackages] ([IsActive])
    PRINT 'ClientPackages table created successfully'
END
ELSE
    PRINT 'ClientPackages table already exists'

-- PackageUsage table (depends on ClientPackages, Visits)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PackageUsage' AND xtype='U')
BEGIN
    PRINT 'Creating PackageUsage table...'
    CREATE TABLE [dbo].[PackageUsage]
    (
        [PackageUsageId] [int] IDENTITY(1,1) NOT NULL,
        [ClientPackageId] [int] NOT NULL,
        [VisitId] [int] NULL, -- Link to visit where credit was used
        [BookingId] [int] NULL, -- Link to booking
        [TenantId] [int] NOT NULL,
        [CreditsUsed] [int] NOT NULL DEFAULT 1,
        [ServiceValue] [decimal](18,2) NOT NULL, -- Value of service delivered
        [UsageDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [Notes] [nvarchar](500) NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_PackageUsage] PRIMARY KEY ([PackageUsageId]),
        CONSTRAINT [FK_PackageUsage_ClientPackages] FOREIGN KEY ([ClientPackageId]) REFERENCES [dbo].[ClientPackages] ([ClientPackageId]),
        CONSTRAINT [FK_PackageUsage_Visits] FOREIGN KEY ([VisitId]) REFERENCES [dbo].[Visits] ([VisitId]),
        CONSTRAINT [FK_PackageUsage_Bookings] FOREIGN KEY ([BookingId]) REFERENCES [dbo].[Bookings] ([BookingId]),
        CONSTRAINT [FK_PackageUsage_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId])
    )
    
    CREATE INDEX [IX_PackageUsage_TenantId] ON [dbo].[PackageUsage] ([TenantId])
    CREATE INDEX [IX_PackageUsage_ClientPackageId] ON [dbo].[PackageUsage] ([ClientPackageId])
    CREATE INDEX [IX_PackageUsage_VisitId] ON [dbo].[PackageUsage] ([VisitId])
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
        [RefundAmount] [decimal](18,2) NOT NULL,
        [RefundReason] [nvarchar](500) NOT NULL,
        [RefundMethod] [int] NOT NULL, -- Cash, BankTransfer, CardReversal, etc.
        [RefundStatus] [int] NOT NULL DEFAULT 0, -- Pending, Approved, Processed, Failed
        [RefundDate] [datetime] NULL,
        [ProcessedBy] [nvarchar](255) NULL,
        [ProcessorResponse] [nvarchar](max) NULL,
        [RefundReference] [nvarchar](255) NULL,
        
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
    CREATE INDEX [IX_Refunds_RefundStatus] ON [dbo].[Refunds] ([RefundStatus])
    CREATE INDEX [IX_Refunds_RefundDate] ON [dbo].[Refunds] ([RefundDate])
    CREATE INDEX [IX_Refunds_RefundReference] ON [dbo].[Refunds] ([RefundReference])
    PRINT 'Refunds table created successfully'
END
ELSE
    PRINT 'Refunds table already exists'

-- =============================================
-- Inventory Management Tables
-- =============================================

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
        [ReservedStock] [int] NOT NULL DEFAULT 0, -- Stock reserved for pending orders
        [AvailableStock] [int] NOT NULL DEFAULT 0, -- CurrentStock - ReservedStock
        [ReorderLevel] [int] NOT NULL DEFAULT 10,
        [MaxStockLevel] [int] NOT NULL DEFAULT 1000,
        [LastStockUpdate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [LastStockCheck] [datetime] NULL,
        [Location] [nvarchar](100) NULL, -- Storage location
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_Inventory] PRIMARY KEY ([InventoryId]),
        CONSTRAINT [FK_Inventory_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId]),
        CONSTRAINT [FK_Inventory_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [UK_Inventory_TenantId_ProductId] UNIQUE ([TenantId], [ProductId])
    )
    
    CREATE INDEX [IX_Inventory_TenantId] ON [dbo].[Inventory] ([TenantId])
    CREATE INDEX [IX_Inventory_ProductId] ON [dbo].[Inventory] ([ProductId])
    CREATE INDEX [IX_Inventory_CurrentStock] ON [dbo].[Inventory] ([CurrentStock])
    CREATE INDEX [IX_Inventory_ReorderLevel] ON [dbo].[Inventory] ([ReorderLevel])
    CREATE INDEX [IX_Inventory_LastStockUpdate] ON [dbo].[Inventory] ([LastStockUpdate])
    PRINT 'Inventory table created successfully'
END
ELSE
    PRINT 'Inventory table already exists'

-- StockMovements table (depends on Products, Inventory)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='StockMovements' AND xtype='U')
BEGIN
    PRINT 'Creating StockMovements table...'
    CREATE TABLE [dbo].[StockMovements]
    (
        [StockMovementId] [int] IDENTITY(1,1) NOT NULL,
        [ProductId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [MovementType] [nvarchar](50) NOT NULL, -- In, Out, Adjustment, Transfer
        [Quantity] [int] NOT NULL, -- Positive for In, negative for Out
        [PreviousStock] [int] NOT NULL,
        [NewStock] [int] NOT NULL,
        [UnitCost] [decimal](18,2) NULL,
        [TotalValue] [decimal](18,2) NULL,
        [Reference] [nvarchar](255) NULL, -- Invoice, Sale, Transfer reference
        [Reason] [nvarchar](500) NULL,
        [SupplierOrderId] [int] NULL,
        [SaleId] [int] NULL, -- Link to QuickSale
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

-- =============================================
-- Sales Tables
-- =============================================

-- QuickSales table (depends on Tenants, Clients)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='QuickSales' AND xtype='U')
BEGIN
    PRINT 'Creating QuickSales table...'
    CREATE TABLE [dbo].[QuickSales]
    (
        [QuickSaleId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [ClientId] [int] NULL, -- Can be null for anonymous sales
        [SaleDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [SaleType] [nvarchar](50) NOT NULL DEFAULT 'Retail', -- Retail, Service, Package
        [TotalAmount] [decimal](18,2) NOT NULL,
        [DiscountAmount] [decimal](18,2) NOT NULL DEFAULT 0,
        [TaxAmount] [decimal](18,2) NOT NULL DEFAULT 0,
        [FinalAmount] [decimal](18,2) NOT NULL,
        [PaymentMethod] [int] NOT NULL,
        [PaymentStatus] [int] NOT NULL DEFAULT 1, -- Paid, Pending, Failed
        [PaymentReference] [nvarchar](255) NULL,
        [ReceiptNumber] [nvarchar](100) NOT NULL,
        [Notes] [nvarchar](500) NULL,
        [SoldBy] [nvarchar](255) NOT NULL, -- Staff member who made the sale
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_QuickSales] PRIMARY KEY ([QuickSaleId]),
        CONSTRAINT [FK_QuickSales_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [FK_QuickSales_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
        CONSTRAINT [UK_QuickSales_ReceiptNumber] UNIQUE ([ReceiptNumber])
    )
    
    CREATE INDEX [IX_QuickSales_TenantId] ON [dbo].[QuickSales] ([TenantId])
    CREATE INDEX [IX_QuickSales_ClientId] ON [dbo].[QuickSales] ([ClientId])
    CREATE INDEX [IX_QuickSales_SaleDate] ON [dbo].[QuickSales] ([SaleDate])
    CREATE INDEX [IX_QuickSales_SaleType] ON [dbo].[QuickSales] ([SaleType])
    CREATE INDEX [IX_QuickSales_PaymentMethod] ON [dbo].[QuickSales] ([PaymentMethod])
    CREATE INDEX [IX_QuickSales_PaymentStatus] ON [dbo].[QuickSales] ([PaymentStatus])
    CREATE INDEX [IX_QuickSales_SoldBy] ON [dbo].[QuickSales] ([SoldBy])
    PRINT 'QuickSales table created successfully'
END
ELSE
    PRINT 'QuickSales table already exists'

-- QuickSaleItems table (depends on QuickSales, Products, Services)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='QuickSaleItems' AND xtype='U')
BEGIN
    PRINT 'Creating QuickSaleItems table...'
    CREATE TABLE [dbo].[QuickSaleItems]
    (
        [QuickSaleItemId] [int] IDENTITY(1,1) NOT NULL,
        [QuickSaleId] [int] NOT NULL,
        [TenantId] [int] NOT NULL,
        [ItemType] [nvarchar](50) NOT NULL, -- Product, Service, Package
        [ProductId] [int] NULL, -- For product sales
        [ServiceId] [int] NULL, -- For service sales
        [PackageId] [int] NULL, -- For package sales
        [ItemName] [nvarchar](255) NOT NULL,
        [ItemSKU] [nvarchar](100) NULL,
        [Quantity] [int] NOT NULL DEFAULT 1,
        [UnitPrice] [decimal](18,2) NOT NULL,
        [DiscountPercentage] [decimal](5,2) NOT NULL DEFAULT 0,
        [DiscountAmount] [decimal](18,2) NOT NULL DEFAULT 0,
        [TotalPrice] [decimal](18,2) NOT NULL,
        [TaxPercentage] [decimal](5,2) NOT NULL DEFAULT 0,
        [TaxAmount] [decimal](18,2) NOT NULL DEFAULT 0,
        [FinalPrice] [decimal](18,2) NOT NULL,
        
        -- Standard audit fields
        [Status] [int] NOT NULL DEFAULT 1,
        [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](255) NOT NULL,
        [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](255) NOT NULL,
        
        CONSTRAINT [PK_QuickSaleItems] PRIMARY KEY ([QuickSaleItemId]),
        CONSTRAINT [FK_QuickSaleItems_QuickSales] FOREIGN KEY ([QuickSaleId]) REFERENCES [dbo].[QuickSales] ([QuickSaleId]),
        CONSTRAINT [FK_QuickSaleItems_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
        CONSTRAINT [FK_QuickSaleItems_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId]),
        CONSTRAINT [FK_QuickSaleItems_Services] FOREIGN KEY ([ServiceId]) REFERENCES [dbo].[Services] ([ServiceId]),
        CONSTRAINT [FK_QuickSaleItems_Packages] FOREIGN KEY ([PackageId]) REFERENCES [dbo].[Packages] ([PackageId])
    )
    
    CREATE INDEX [IX_QuickSaleItems_TenantId] ON [dbo].[QuickSaleItems] ([TenantId])
    CREATE INDEX [IX_QuickSaleItems_QuickSaleId] ON [dbo].[QuickSaleItems] ([QuickSaleId])
    CREATE INDEX [IX_QuickSaleItems_ProductId] ON [dbo].[QuickSaleItems] ([ProductId])
    CREATE INDEX [IX_QuickSaleItems_ServiceId] ON [dbo].[QuickSaleItems] ([ServiceId])
    CREATE INDEX [IX_QuickSaleItems_PackageId] ON [dbo].[QuickSaleItems] ([PackageId])
    CREATE INDEX [IX_QuickSaleItems_ItemType] ON [dbo].[QuickSaleItems] ([ItemType])
    PRINT 'QuickSaleItems table created successfully'
END
ELSE
    PRINT 'QuickSaleItems table already exists'

-- =============================================
-- Additional Configuration Tables
-- =============================================

-- PaymentMethods table (depends on Tenants)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PaymentMethods' AND xtype='U')
BEGIN
    PRINT 'Creating PaymentMethods table...'
    CREATE TABLE [dbo].[PaymentMethods]
    (
        [PaymentMethodId] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL,
        [Name] [nvarchar](100) NOT NULL,
        [Type] [nvarchar](50) NOT NULL, -- Cash, Card, BankTransfer, Digital, etc.
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [SortOrder] [int] NOT NULL DEFAULT 0,
        [Configuration] [nvarchar](max) NULL, -- JSON configuration for payment gateway
        [Fees] [decimal](5,2) NOT NULL DEFAULT 0, -- Processing fees percentage
        [MinAmount] [decimal](18,2) NULL,
        [MaxAmount] [decimal](18,2) NULL,
        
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
    CREATE INDEX [IX_PaymentMethods_Type] ON [dbo].[PaymentMethods] ([Type])
    CREATE INDEX [IX_PaymentMethods_IsActive] ON [dbo].[PaymentMethods] ([IsActive])
    CREATE INDEX [IX_PaymentMethods_SortOrder] ON [dbo].[PaymentMethods] ([SortOrder])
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
        [Type] [nvarchar](50) NOT NULL, -- Email, SMS, WhatsApp, Push
        [Category] [nvarchar](100) NOT NULL, -- Booking, Payment, Reminder, Marketing
        [Subject] [nvarchar](500) NULL, -- For emails
        [BodyTemplate] [nvarchar](max) NOT NULL,
        [Variables] [nvarchar](max) NULL, -- JSON array of available variables
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [IsDefault] [bit] NOT NULL DEFAULT 0,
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
    CREATE INDEX [IX_NotificationTemplates_Category] ON [dbo].[NotificationTemplates] ([Category])
    CREATE INDEX [IX_NotificationTemplates_IsActive] ON [dbo].[NotificationTemplates] ([IsActive])
    CREATE INDEX [IX_NotificationTemplates_Language] ON [dbo].[NotificationTemplates] ([Language])
    PRINT 'NotificationTemplates table created successfully'
END
ELSE
    PRINT 'NotificationTemplates table already exists'

PRINT ''
PRINT '========================================='
PRINT 'ALL MISSING TABLES CREATED SUCCESSFULLY!'
PRINT '========================================='
PRINT ''
PRINT 'Total tables should now be: 36'
PRINT ''
PRINT 'Run VerifyDeployment.sql to confirm all tables exist.'
GO