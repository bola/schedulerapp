CREATE TABLE [dbo].[Products]
(
    [ProductId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [Name] [nvarchar](255) NOT NULL,
    [Description] [nvarchar](1000) NULL,
    [SKU] [nvarchar](100) NOT NULL,
    [Category] [nvarchar](100) NOT NULL,
    [CostPrice] [decimal](18,2) NOT NULL DEFAULT 0,
    [SellingPrice] [decimal](18,2) NOT NULL,
    [SupplierId] [int] NULL,
    [ImageUrl] [nvarchar](500) NULL,
    [IsActive] [bit] NOT NULL DEFAULT 1,
    [MinStockLevel] [int] NOT NULL DEFAULT 0,
    [MaxStockLevel] [int] NOT NULL DEFAULT 1000,
    [Unit] [nvarchar](50) NOT NULL DEFAULT 'piece', -- piece, gram, ml, etc.
    [Barcode] [nvarchar](100) NULL,
    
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

-- Indexes
CREATE INDEX [IX_Products_TenantId] ON [dbo].[Products] ([TenantId])
CREATE INDEX [IX_Products_SKU] ON [dbo].[Products] ([SKU])
CREATE INDEX [IX_Products_Category] ON [dbo].[Products] ([Category])
CREATE INDEX [IX_Products_SupplierId] ON [dbo].[Products] ([SupplierId])
CREATE INDEX [IX_Products_IsActive] ON [dbo].[Products] ([IsActive])
CREATE INDEX [IX_Products_Name] ON [dbo].[Products] ([Name])
CREATE INDEX [IX_Products_Barcode] ON [dbo].[Products] ([Barcode])
CREATE INDEX [IX_Products_Status] ON [dbo].[Products] ([Status])