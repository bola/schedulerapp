CREATE TABLE [dbo].[ClientNotes]
(
    [NoteId] [int] IDENTITY(1,1) NOT NULL,
    [ClientId] [int] NOT NULL,
    [Note] [nvarchar](2000) NOT NULL,
    [NoteType] [nvarchar](50) NOT NULL DEFAULT 'General', -- General, Medical, Preference, Alert
    [StaffId] [int] NOT NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_ClientNotes] PRIMARY KEY ([NoteId]),
    CONSTRAINT [FK_ClientNotes_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ClientNotes_Staff] FOREIGN KEY ([StaffId]) REFERENCES [dbo].[Staff] ([StaffId])
)

-- Indexes
CREATE INDEX [IX_ClientNotes_ClientId] ON [dbo].[ClientNotes] ([ClientId])
CREATE INDEX [IX_ClientNotes_StaffId] ON [dbo].[ClientNotes] ([StaffId])
CREATE INDEX [IX_ClientNotes_NoteType] ON [dbo].[ClientNotes] ([NoteType])
CREATE INDEX [IX_ClientNotes_CreatedOn] ON [dbo].[ClientNotes] ([CreatedOn])
CREATE INDEX [IX_ClientNotes_Status] ON [dbo].[ClientNotes] ([Status])