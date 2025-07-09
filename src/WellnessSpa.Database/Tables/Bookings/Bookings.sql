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

-- Indexes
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