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
    [Rating] [decimal](3,2) NULL, -- 1.00 to 5.00
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_Suppliers] PRIMARY KEY ([SupplierId]),
    CONSTRAINT [FK_Suppliers_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [UK_Suppliers_TenantId_Name] UNIQUE ([TenantId], [Name])
)

-- Indexes
CREATE INDEX [IX_Suppliers_TenantId] ON [dbo].[Suppliers] ([TenantId])
CREATE INDEX [IX_Suppliers_Name] ON [dbo].[Suppliers] ([Name])
CREATE INDEX [IX_Suppliers_IsActive] ON [dbo].[Suppliers] ([IsActive])
CREATE INDEX [IX_Suppliers_Rating] ON [dbo].[Suppliers] ([Rating])
CREATE INDEX [IX_Suppliers_Status] ON [dbo].[Suppliers] ([Status])