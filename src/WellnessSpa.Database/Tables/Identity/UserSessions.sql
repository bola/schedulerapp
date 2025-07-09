CREATE TABLE [dbo].[UserSessions]
(
    [SessionId] [int] IDENTITY(1,1) NOT NULL,
    [UserId] [int] NOT NULL,
    [Token] [nvarchar](500) NOT NULL,
    [ExpiresAt] [datetime] NOT NULL,
    [IpAddress] [nvarchar](45) NULL,
    [UserAgent] [nvarchar](1000) NULL,
    [IsActive] [bit] NOT NULL DEFAULT 1,
    [LastActivityDate] [datetime] NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_UserSessions] PRIMARY KEY ([SessionId]),
    CONSTRAINT [FK_UserSessions_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]) ON DELETE CASCADE,
    CONSTRAINT [UK_UserSessions_Token] UNIQUE ([Token])
)

-- Indexes
CREATE INDEX [IX_UserSessions_UserId] ON [dbo].[UserSessions] ([UserId])
CREATE INDEX [IX_UserSessions_Token] ON [dbo].[UserSessions] ([Token])
CREATE INDEX [IX_UserSessions_ExpiresAt] ON [dbo].[UserSessions] ([ExpiresAt])
CREATE INDEX [IX_UserSessions_IsActive] ON [dbo].[UserSessions] ([IsActive])
CREATE INDEX [IX_UserSessions_Status] ON [dbo].[UserSessions] ([Status])