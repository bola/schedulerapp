CREATE TABLE [dbo].[ClientProfiles]
(
    [ClientProfileId] [int] IDENTITY(1,1) NOT NULL,
    [ClientId] [int] NOT NULL,
    [DateOfBirth] [date] NULL,
    [Gender] [nvarchar](20) NULL,
    [Address] [nvarchar](500) NULL,
    [City] [nvarchar](100) NULL,
    [Country] [nvarchar](100) NULL,
    [Preferences] [nvarchar](max) NOT NULL DEFAULT '{}',
    [MedicalInfo] [nvarchar](max) NOT NULL DEFAULT '{}',
    [EmergencyContact] [nvarchar](255) NULL,
    [EmergencyPhone] [nvarchar](50) NULL,
    [Allergies] [nvarchar](1000) NULL,
    [SpecialRequirements] [nvarchar](1000) NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_ClientProfiles] PRIMARY KEY ([ClientProfileId]),
    CONSTRAINT [FK_ClientProfiles_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [UK_ClientProfiles_ClientId] UNIQUE ([ClientId])
)

-- Indexes
CREATE INDEX [IX_ClientProfiles_ClientId] ON [dbo].[ClientProfiles] ([ClientId])
CREATE INDEX [IX_ClientProfiles_DateOfBirth] ON [dbo].[ClientProfiles] ([DateOfBirth])
CREATE INDEX [IX_ClientProfiles_Gender] ON [dbo].[ClientProfiles] ([Gender])
CREATE INDEX [IX_ClientProfiles_Status] ON [dbo].[ClientProfiles] ([Status])