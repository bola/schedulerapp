CREATE TABLE [dbo].[Services]
(
    [ServiceId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [CategoryId] [int] NOT NULL,
    [Name] [nvarchar](255) NOT NULL,
    [Description] [nvarchar](1000) NULL,
    [Duration] [int] NOT NULL, -- In minutes
    [Price] [decimal](18,2) NOT NULL,
    [ImageUrl] [nvarchar](500) NULL,
    [IsActive] [bit] NOT NULL DEFAULT 1,
    [RequiresResource] [bit] NOT NULL DEFAULT 1,
    [ServiceType] [nvarchar](50) NOT NULL,
    [DisplayOrder] [int] NOT NULL DEFAULT 0,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_Services] PRIMARY KEY ([ServiceId]),
    CONSTRAINT [FK_Services_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [FK_Services_ServiceCategories] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[ServiceCategories] ([CategoryId]),
    CONSTRAINT [UK_Services_TenantId_Name] UNIQUE ([TenantId], [Name])
)

-- Indexes
CREATE INDEX [IX_Services_TenantId] ON [dbo].[Services] ([TenantId])
CREATE INDEX [IX_Services_CategoryId] ON [dbo].[Services] ([CategoryId])
CREATE INDEX [IX_Services_ServiceType] ON [dbo].[Services] ([ServiceType])
CREATE INDEX [IX_Services_IsActive] ON [dbo].[Services] ([IsActive])
CREATE INDEX [IX_Services_DisplayOrder] ON [dbo].[Services] ([DisplayOrder])
CREATE INDEX [IX_Services_Price] ON [dbo].[Services] ([Price])
CREATE INDEX [IX_Services_Status] ON [dbo].[Services] ([Status])