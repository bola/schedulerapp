CREATE TABLE [dbo].[Visits]
(
    [VisitId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [BookingId] [int] NULL, -- Optional for walk-ins
    [ClientId] [int] NOT NULL,
    [ServiceId] [int] NOT NULL,
    [StaffId] [int] NOT NULL,
    [ResourceId] [int] NULL,
    [VisitStatus] [int] NOT NULL, -- VisitStatus enum
    [CheckInTime] [datetime] NULL,
    [StartTime] [datetime] NULL,
    [EndTime] [datetime] NULL,
    [Notes] [nvarchar](2000) NULL,
    [PaymentStatus] [int] NOT NULL, -- PaymentStatus enum
    [PaymentMethod] [int] NULL, -- PaymentMethod enum
    [ActualPrice] [decimal](18,2) NOT NULL,
    [ReceiptUrl] [nvarchar](500) NULL, -- For bank transfer receipts
    [ConfirmedBy] [nvarchar](255) NULL,
    [ConfirmedAt] [datetime] NULL,
    [IsWalkIn] [bit] NOT NULL DEFAULT 0,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_Visits] PRIMARY KEY ([VisitId]),
    CONSTRAINT [FK_Visits_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [FK_Visits_Bookings] FOREIGN KEY ([BookingId]) REFERENCES [dbo].[Bookings] ([BookingId]),
    CONSTRAINT [FK_Visits_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
    CONSTRAINT [FK_Visits_Services] FOREIGN KEY ([ServiceId]) REFERENCES [dbo].[Services] ([ServiceId]),
    CONSTRAINT [FK_Visits_Staff] FOREIGN KEY ([StaffId]) REFERENCES [dbo].[Staff] ([StaffId]),
    CONSTRAINT [FK_Visits_Resources] FOREIGN KEY ([ResourceId]) REFERENCES [dbo].[Resources] ([ResourceId])
)

-- Indexes
CREATE INDEX [IX_Visits_TenantId] ON [dbo].[Visits] ([TenantId])
CREATE INDEX [IX_Visits_BookingId] ON [dbo].[Visits] ([BookingId])
CREATE INDEX [IX_Visits_ClientId] ON [dbo].[Visits] ([ClientId])
CREATE INDEX [IX_Visits_ServiceId] ON [dbo].[Visits] ([ServiceId])
CREATE INDEX [IX_Visits_StaffId] ON [dbo].[Visits] ([StaffId])
CREATE INDEX [IX_Visits_ResourceId] ON [dbo].[Visits] ([ResourceId])
CREATE INDEX [IX_Visits_VisitStatus] ON [dbo].[Visits] ([VisitStatus])
CREATE INDEX [IX_Visits_PaymentStatus] ON [dbo].[Visits] ([PaymentStatus])
CREATE INDEX [IX_Visits_CheckInTime] ON [dbo].[Visits] ([CheckInTime])
CREATE INDEX [IX_Visits_IsWalkIn] ON [dbo].[Visits] ([IsWalkIn])
CREATE INDEX [IX_Visits_Status] ON [dbo].[Visits] ([Status])
CREATE INDEX [IX_Visits_TenantId_Date] ON [dbo].[Visits] ([TenantId], [CheckInTime])