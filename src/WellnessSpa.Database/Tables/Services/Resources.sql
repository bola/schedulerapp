CREATE TABLE [dbo].[Resources]
(
    [ResourceId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [Name] [nvarchar](255) NOT NULL,
    [Type] [nvarchar](50) NOT NULL, -- Room, Equipment, Space
    [ServiceTypes] [nvarchar](max) NOT NULL DEFAULT '[]', -- JSON array of compatible service types
    [Capacity] [int] NOT NULL DEFAULT 1,
    [IsActive] [bit] NOT NULL DEFAULT 1,
    [Description] [nvarchar](1000) NULL,
    [Location] [nvarchar](255) NULL,
    [Equipment] [nvarchar](max) NOT NULL DEFAULT '{}', -- JSON equipment list
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_Resources] PRIMARY KEY ([ResourceId]),
    CONSTRAINT [FK_Resources_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [UK_Resources_TenantId_Name] UNIQUE ([TenantId], [Name])
)

-- Indexes
CREATE INDEX [IX_Resources_TenantId] ON [dbo].[Resources] ([TenantId])
CREATE INDEX [IX_Resources_Type] ON [dbo].[Resources] ([Type])
CREATE INDEX [IX_Resources_IsActive] ON [dbo].[Resources] ([IsActive])
CREATE INDEX [IX_Resources_Capacity] ON [dbo].[Resources] ([Capacity])
CREATE INDEX [IX_Resources_Status] ON [dbo].[Resources] ([Status])