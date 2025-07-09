CREATE TABLE [dbo].[StockMovements]
(
    [MovementId] [int] IDENTITY(1,1) NOT NULL,
    [ProductId] [int] NOT NULL,
    [MovementType] [nvarchar](50) NOT NULL, -- IN, OUT, ADJUSTMENT, SALE, RETURN, DAMAGE
    [Quantity] [int] NOT NULL,
    [PreviousStock] [int] NOT NULL,
    [NewStock] [int] NOT NULL,
    [Reference] [nvarchar](255) NULL, -- Reference to related transaction
    [Reason] [nvarchar](500) NULL,
    [MovementDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ProcessedBy] [nvarchar](255) NOT NULL,
    [Cost] [decimal](18,2) NULL, -- Cost per unit for this movement
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_StockMovements] PRIMARY KEY ([MovementId]),
    CONSTRAINT [FK_StockMovements_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId])
)

-- Indexes
CREATE INDEX [IX_StockMovements_ProductId] ON [dbo].[StockMovements] ([ProductId])
CREATE INDEX [IX_StockMovements_MovementType] ON [dbo].[StockMovements] ([MovementType])
CREATE INDEX [IX_StockMovements_MovementDate] ON [dbo].[StockMovements] ([MovementDate])
CREATE INDEX [IX_StockMovements_Reference] ON [dbo].[StockMovements] ([Reference])
CREATE INDEX [IX_StockMovements_ProcessedBy] ON [dbo].[StockMovements] ([ProcessedBy])
CREATE INDEX [IX_StockMovements_Status] ON [dbo].[StockMovements] ([Status])