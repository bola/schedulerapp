CREATE TABLE [dbo].[Inventory]
(
    [InventoryId] [int] IDENTITY(1,1) NOT NULL,
    [ProductId] [int] NOT NULL,
    [CurrentStock] [int] NOT NULL DEFAULT 0,
    [MinStock] [int] NOT NULL DEFAULT 0,
    [MaxStock] [int] NOT NULL DEFAULT 1000,
    [ReorderLevel] [int] NOT NULL DEFAULT 0,
    [ReorderQuantity] [int] NOT NULL DEFAULT 0,
    [LastStockUpdate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [Location] [nvarchar](255) NULL, -- Storage location
    [Notes] [nvarchar](500) NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_Inventory] PRIMARY KEY ([InventoryId]),
    CONSTRAINT [FK_Inventory_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId]) ON DELETE CASCADE,
    CONSTRAINT [UK_Inventory_ProductId] UNIQUE ([ProductId])
)

-- Indexes
CREATE INDEX [IX_Inventory_ProductId] ON [dbo].[Inventory] ([ProductId])
CREATE INDEX [IX_Inventory_CurrentStock] ON [dbo].[Inventory] ([CurrentStock])
CREATE INDEX [IX_Inventory_ReorderLevel] ON [dbo].[Inventory] ([ReorderLevel])
CREATE INDEX [IX_Inventory_LastStockUpdate] ON [dbo].[Inventory] ([LastStockUpdate])
CREATE INDEX [IX_Inventory_Status] ON [dbo].[Inventory] ([Status])