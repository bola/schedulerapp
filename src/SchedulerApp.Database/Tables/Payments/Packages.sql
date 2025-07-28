CREATE TABLE [dbo].[Packages]
(
    [PackageId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [Name] [nvarchar](255) NOT NULL,
    [Description] [nvarchar](1000) NULL,
    [TotalSessions] [int] NOT NULL,
    [Price] [decimal](18,2) NOT NULL,
    [ValidityDays] [int] NOT NULL DEFAULT 365, -- Days before expiry
    [ServiceIds] [nvarchar](max) NOT NULL DEFAULT '[]', -- JSON array of compatible service IDs
    [DiscountPercentage] [decimal](5,2) NOT NULL DEFAULT 0,
    [IsActive] [bit] NOT NULL DEFAULT 1,
    [IsUnlimited] [bit] NOT NULL DEFAULT 0,
    [DisplayOrder] [int] NOT NULL DEFAULT 0,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_Packages] PRIMARY KEY ([PackageId]),
    CONSTRAINT [FK_Packages_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [UK_Packages_TenantId_Name] UNIQUE ([TenantId], [Name])
)

-- Indexes
CREATE INDEX [IX_Packages_TenantId] ON [dbo].[Packages] ([TenantId])
CREATE INDEX [IX_Packages_IsActive] ON [dbo].[Packages] ([IsActive])
CREATE INDEX [IX_Packages_Price] ON [dbo].[Packages] ([Price])
CREATE INDEX [IX_Packages_DisplayOrder] ON [dbo].[Packages] ([DisplayOrder])
CREATE INDEX [IX_Packages_Status] ON [dbo].[Packages] ([Status])