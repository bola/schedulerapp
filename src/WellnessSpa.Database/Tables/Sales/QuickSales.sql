CREATE TABLE [dbo].[QuickSales]
(
    [SaleId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [ClientId] [int] NULL, -- NULL for walk-in customers
    [TotalAmount] [decimal](18,2) NOT NULL,
    [TaxAmount] [decimal](18,2) NOT NULL DEFAULT 0,
    [NetAmount] [decimal](18,2) NOT NULL,
    [PaymentMethod] [int] NOT NULL, -- PaymentMethod enum
    [PaymentStatus] [int] NOT NULL, -- PaymentStatus enum
    [SaleDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [SoldBy] [nvarchar](255) NOT NULL,
    [Notes] [nvarchar](1000) NULL,
    [ReceiptNumber] [nvarchar](100) NOT NULL,
    [TransactionId] [nvarchar](255) NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_QuickSales] PRIMARY KEY ([SaleId]),
    CONSTRAINT [FK_QuickSales_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [FK_QuickSales_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
    CONSTRAINT [UK_QuickSales_TenantId_ReceiptNumber] UNIQUE ([TenantId], [ReceiptNumber])
)

-- Indexes
CREATE INDEX [IX_QuickSales_TenantId] ON [dbo].[QuickSales] ([TenantId])
CREATE INDEX [IX_QuickSales_ClientId] ON [dbo].[QuickSales] ([ClientId])
CREATE INDEX [IX_QuickSales_SaleDate] ON [dbo].[QuickSales] ([SaleDate])
CREATE INDEX [IX_QuickSales_PaymentMethod] ON [dbo].[QuickSales] ([PaymentMethod])
CREATE INDEX [IX_QuickSales_PaymentStatus] ON [dbo].[QuickSales] ([PaymentStatus])
CREATE INDEX [IX_QuickSales_SoldBy] ON [dbo].[QuickSales] ([SoldBy])
CREATE INDEX [IX_QuickSales_ReceiptNumber] ON [dbo].[QuickSales] ([ReceiptNumber])
CREATE INDEX [IX_QuickSales_Status] ON [dbo].[QuickSales] ([Status])
CREATE INDEX [IX_QuickSales_TenantId_Date] ON [dbo].[QuickSales] ([TenantId], [SaleDate])