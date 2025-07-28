CREATE TABLE [dbo].[ServiceCategories]
(
    [CategoryId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [Name] [nvarchar](255) NOT NULL,
    [Description] [nvarchar](1000) NULL,
    [ImageUrl] [nvarchar](500) NULL,
    [DisplayOrder] [int] NOT NULL DEFAULT 0,
    [IsActive] [bit] NOT NULL DEFAULT 1,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_ServiceCategories] PRIMARY KEY ([CategoryId]),
    CONSTRAINT [FK_ServiceCategories_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [UK_ServiceCategories_TenantId_Name] UNIQUE ([TenantId], [Name])
)

-- Indexes
CREATE INDEX [IX_ServiceCategories_TenantId] ON [dbo].[ServiceCategories] ([TenantId])
CREATE INDEX [IX_ServiceCategories_IsActive] ON [dbo].[ServiceCategories] ([IsActive])
CREATE INDEX [IX_ServiceCategories_DisplayOrder] ON [dbo].[ServiceCategories] ([DisplayOrder])
CREATE INDEX [IX_ServiceCategories_Status] ON [dbo].[ServiceCategories] ([Status])