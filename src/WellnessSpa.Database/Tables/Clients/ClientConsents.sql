CREATE TABLE [dbo].[ClientConsents]
(
    [ConsentId] [int] IDENTITY(1,1) NOT NULL,
    [ClientId] [int] NOT NULL,
    [ConsentType] [nvarchar](100) NOT NULL, -- Medical, Photography, Marketing, etc.
    [IsConsented] [bit] NOT NULL DEFAULT 0,
    [ConsentDate] [datetime] NOT NULL,
    [ConsentDetails] [nvarchar](1000) NULL,
    [WitnessStaffId] [nvarchar](100) NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_ClientConsents] PRIMARY KEY ([ConsentId]),
    CONSTRAINT [FK_ClientConsents_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [UK_ClientConsents_ClientId_ConsentType] UNIQUE ([ClientId], [ConsentType])
)

-- Indexes
CREATE INDEX [IX_ClientConsents_ClientId] ON [dbo].[ClientConsents] ([ClientId])
CREATE INDEX [IX_ClientConsents_ConsentType] ON [dbo].[ClientConsents] ([ConsentType])
CREATE INDEX [IX_ClientConsents_IsConsented] ON [dbo].[ClientConsents] ([IsConsented])
CREATE INDEX [IX_ClientConsents_ConsentDate] ON [dbo].[ClientConsents] ([ConsentDate])
CREATE INDEX [IX_ClientConsents_Status] ON [dbo].[ClientConsents] ([Status])