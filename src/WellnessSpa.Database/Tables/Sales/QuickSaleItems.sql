CREATE TABLE [dbo].[QuickSaleItems]
(
    [SaleItemId] [int] IDENTITY(1,1) NOT NULL,
    [SaleId] [int] NOT NULL,
    [ItemType] [nvarchar](50) NOT NULL, -- service, product, package
    [ItemId] [int] NOT NULL, -- ServiceId, ProductId, or PackageId
    [ItemName] [nvarchar](255) NOT NULL,
    [Quantity] [int] NOT NULL DEFAULT 1,
    [UnitPrice] [decimal](18,2) NOT NULL,
    [Discount] [decimal](18,2) NOT NULL DEFAULT 0,
    [TotalPrice] [decimal](18,2) NOT NULL,
    [Notes] [nvarchar](500) NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_QuickSaleItems] PRIMARY KEY ([SaleItemId]),
    CONSTRAINT [FK_QuickSaleItems_QuickSales] FOREIGN KEY ([SaleId]) REFERENCES [dbo].[QuickSales] ([SaleId]) ON DELETE CASCADE
)

-- Indexes
CREATE INDEX [IX_QuickSaleItems_SaleId] ON [dbo].[QuickSaleItems] ([SaleId])
CREATE INDEX [IX_QuickSaleItems_ItemType] ON [dbo].[QuickSaleItems] ([ItemType])
CREATE INDEX [IX_QuickSaleItems_ItemId] ON [dbo].[QuickSaleItems] ([ItemId])
CREATE INDEX [IX_QuickSaleItems_Status] ON [dbo].[QuickSaleItems] ([Status])