CREATE TABLE [dbo].[UserRoles]
(
    [RoleId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [RoleName] [nvarchar](100) NOT NULL,
    [Description] [nvarchar](500) NULL,
    [Permissions] [nvarchar](max) NOT NULL DEFAULT '{}',
    [IsSystemRole] [bit] NOT NULL DEFAULT 0,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_UserRoles] PRIMARY KEY ([RoleId]),
    CONSTRAINT [FK_UserRoles_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [UK_UserRoles_TenantId_RoleName] UNIQUE ([TenantId], [RoleName])
)

-- Indexes
CREATE INDEX [IX_UserRoles_TenantId] ON [dbo].[UserRoles] ([TenantId])
CREATE INDEX [IX_UserRoles_RoleName] ON [dbo].[UserRoles] ([RoleName])
CREATE INDEX [IX_UserRoles_IsSystemRole] ON [dbo].[UserRoles] ([IsSystemRole])
CREATE INDEX [IX_UserRoles_Status] ON [dbo].[UserRoles] ([Status])