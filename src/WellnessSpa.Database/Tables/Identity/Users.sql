CREATE TABLE [dbo].[Users]
(
    [UserId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [Email] [nvarchar](255) NOT NULL,
    [PasswordHash] [nvarchar](255) NOT NULL,
    [Salt] [nvarchar](255) NOT NULL,
    [Role] [int] NOT NULL, -- UserRole enum
    [IsActive] [bit] NOT NULL DEFAULT 1,
    [EmailConfirmed] [bit] NOT NULL DEFAULT 0,
    [LastLoginDate] [datetime] NULL,
    [RefreshToken] [nvarchar](500) NULL,
    [RefreshTokenExpiryTime] [datetime] NULL,
    [PasswordResetToken] [nvarchar](500) NULL,
    [PasswordResetExpiry] [datetime] NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId]),
    CONSTRAINT [FK_Users_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [UK_Users_TenantId_Email] UNIQUE ([TenantId], [Email])
)

-- Indexes
CREATE INDEX [IX_Users_TenantId] ON [dbo].[Users] ([TenantId])
CREATE INDEX [IX_Users_Email] ON [dbo].[Users] ([Email])
CREATE INDEX [IX_Users_Role] ON [dbo].[Users] ([Role])
CREATE INDEX [IX_Users_IsActive] ON [dbo].[Users] ([IsActive])
CREATE INDEX [IX_Users_Status] ON [dbo].[Users] ([Status])
CREATE INDEX [IX_Users_RefreshToken] ON [dbo].[Users] ([RefreshToken])
CREATE INDEX [IX_Users_PasswordResetToken] ON [dbo].[Users] ([PasswordResetToken])