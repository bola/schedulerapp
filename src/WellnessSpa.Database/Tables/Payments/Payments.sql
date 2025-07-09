CREATE TABLE [dbo].[Payments]
(
    [PaymentId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [ClientId] [int] NOT NULL,
    [BookingId] [int] NULL,
    [VisitId] [int] NULL,
    [Amount] [decimal](18,2) NOT NULL,
    [PaymentMethod] [int] NOT NULL, -- PaymentMethod enum
    [PaymentStatus] [int] NOT NULL, -- PaymentStatus enum
    [PaymentType] [nvarchar](50) NOT NULL, -- single_session, package, quick_sale
    [PackageId] [int] NULL,
    [TransactionId] [nvarchar](255) NULL,
    [ReferenceNumber] [nvarchar](255) NULL,
    [PaymentDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [Notes] [nvarchar](1000) NULL,
    [ReceiptUrl] [nvarchar](500) NULL,
    [ProcessingFee] [decimal](18,2) NOT NULL DEFAULT 0,
    [NetAmount] [decimal](18,2) NOT NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_Payments] PRIMARY KEY ([PaymentId]),
    CONSTRAINT [FK_Payments_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [FK_Payments_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
    CONSTRAINT [FK_Payments_Bookings] FOREIGN KEY ([BookingId]) REFERENCES [dbo].[Bookings] ([BookingId]),
    CONSTRAINT [FK_Payments_Visits] FOREIGN KEY ([VisitId]) REFERENCES [dbo].[Visits] ([VisitId])
)

-- Indexes
CREATE INDEX [IX_Payments_TenantId] ON [dbo].[Payments] ([TenantId])
CREATE INDEX [IX_Payments_ClientId] ON [dbo].[Payments] ([ClientId])
CREATE INDEX [IX_Payments_BookingId] ON [dbo].[Payments] ([BookingId])
CREATE INDEX [IX_Payments_VisitId] ON [dbo].[Payments] ([VisitId])
CREATE INDEX [IX_Payments_PaymentMethod] ON [dbo].[Payments] ([PaymentMethod])
CREATE INDEX [IX_Payments_PaymentStatus] ON [dbo].[Payments] ([PaymentStatus])
CREATE INDEX [IX_Payments_PaymentType] ON [dbo].[Payments] ([PaymentType])
CREATE INDEX [IX_Payments_PaymentDate] ON [dbo].[Payments] ([PaymentDate])
CREATE INDEX [IX_Payments_TransactionId] ON [dbo].[Payments] ([TransactionId])
CREATE INDEX [IX_Payments_ReferenceNumber] ON [dbo].[Payments] ([ReferenceNumber])
CREATE INDEX [IX_Payments_Status] ON [dbo].[Payments] ([Status])
CREATE INDEX [IX_Payments_TenantId_Date] ON [dbo].[Payments] ([TenantId], [PaymentDate])