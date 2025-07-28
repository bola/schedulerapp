CREATE TABLE [dbo].[VisitNotes]
(
    [NoteId] [int] IDENTITY(1,1) NOT NULL,
    [VisitId] [int] NOT NULL,
    [Note] [nvarchar](2000) NOT NULL,
    [StaffId] [int] NOT NULL,
    [NoteType] [nvarchar](50) NOT NULL DEFAULT 'General', -- General, Medical, Service, Payment
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_VisitNotes] PRIMARY KEY ([NoteId]),
    CONSTRAINT [FK_VisitNotes_Visits] FOREIGN KEY ([VisitId]) REFERENCES [dbo].[Visits] ([VisitId]) ON DELETE CASCADE,
    CONSTRAINT [FK_VisitNotes_Staff] FOREIGN KEY ([StaffId]) REFERENCES [dbo].[Staff] ([StaffId])
)

-- Indexes
CREATE INDEX [IX_VisitNotes_VisitId] ON [dbo].[VisitNotes] ([VisitId])
CREATE INDEX [IX_VisitNotes_StaffId] ON [dbo].[VisitNotes] ([StaffId])
CREATE INDEX [IX_VisitNotes_NoteType] ON [dbo].[VisitNotes] ([NoteType])
CREATE INDEX [IX_VisitNotes_CreatedOn] ON [dbo].[VisitNotes] ([CreatedOn])
CREATE INDEX [IX_VisitNotes_Status] ON [dbo].[VisitNotes] ([Status])