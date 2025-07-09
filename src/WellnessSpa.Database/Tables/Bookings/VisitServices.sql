CREATE TABLE [dbo].[VisitServices]
(
    [VisitServiceId] [int] IDENTITY(1,1) NOT NULL,
    [VisitId] [int] NOT NULL,
    [ServiceId] [int] NOT NULL,
    [ActualPrice] [decimal](18,2) NOT NULL,
    [Duration] [int] NOT NULL, -- In minutes
    [Notes] [nvarchar](1000) NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_VisitServices] PRIMARY KEY ([VisitServiceId]),
    CONSTRAINT [FK_VisitServices_Visits] FOREIGN KEY ([VisitId]) REFERENCES [dbo].[Visits] ([VisitId]) ON DELETE CASCADE,
    CONSTRAINT [FK_VisitServices_Services] FOREIGN KEY ([ServiceId]) REFERENCES [dbo].[Services] ([ServiceId])
)

-- Indexes
CREATE INDEX [IX_VisitServices_VisitId] ON [dbo].[VisitServices] ([VisitId])
CREATE INDEX [IX_VisitServices_ServiceId] ON [dbo].[VisitServices] ([ServiceId])
CREATE INDEX [IX_VisitServices_ActualPrice] ON [dbo].[VisitServices] ([ActualPrice])
CREATE INDEX [IX_VisitServices_Status] ON [dbo].[VisitServices] ([Status])