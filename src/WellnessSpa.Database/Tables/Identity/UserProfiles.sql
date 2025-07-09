CREATE TABLE [dbo].[UserProfiles]
(
    [UserProfileId] [int] IDENTITY(1,1) NOT NULL,
    [UserId] [int] NOT NULL,
    [FirstName] [nvarchar](100) NOT NULL,
    [LastName] [nvarchar](100) NOT NULL,
    [Phone] [nvarchar](50) NULL,
    [AvatarUrl] [nvarchar](500) NULL,
    [DateOfBirth] [date] NULL,
    [Gender] [nvarchar](20) NULL,
    [Address] [nvarchar](500) NULL,
    [City] [nvarchar](100) NULL,
    [Country] [nvarchar](100) NULL,
    [Bio] [nvarchar](1000) NULL,
    [Preferences] [nvarchar](max) NOT NULL DEFAULT '{}',
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_UserProfiles] PRIMARY KEY ([UserProfileId]),
    CONSTRAINT [FK_UserProfiles_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]) ON DELETE CASCADE,
    CONSTRAINT [UK_UserProfiles_UserId] UNIQUE ([UserId])
)

-- Indexes
CREATE INDEX [IX_UserProfiles_UserId] ON [dbo].[UserProfiles] ([UserId])
CREATE INDEX [IX_UserProfiles_FirstName_LastName] ON [dbo].[UserProfiles] ([FirstName], [LastName])
CREATE INDEX [IX_UserProfiles_Status] ON [dbo].[UserProfiles] ([Status])