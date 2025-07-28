CREATE TABLE [dbo].[ServiceResources]
(
    [ServiceResourceId] [int] IDENTITY(1,1) NOT NULL,
    [ServiceId] [int] NOT NULL,
    [ResourceId] [int] NOT NULL,
    [IsRequired] [bit] NOT NULL DEFAULT 1,
    [IsPreferred] [bit] NOT NULL DEFAULT 0,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_ServiceResources] PRIMARY KEY ([ServiceResourceId]),
    CONSTRAINT [FK_ServiceResources_Services] FOREIGN KEY ([ServiceId]) REFERENCES [dbo].[Services] ([ServiceId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ServiceResources_Resources] FOREIGN KEY ([ResourceId]) REFERENCES [dbo].[Resources] ([ResourceId]) ON DELETE CASCADE,
    CONSTRAINT [UK_ServiceResources_ServiceId_ResourceId] UNIQUE ([ServiceId], [ResourceId])
)

-- Indexes
CREATE INDEX [IX_ServiceResources_ServiceId] ON [dbo].[ServiceResources] ([ServiceId])
CREATE INDEX [IX_ServiceResources_ResourceId] ON [dbo].[ServiceResources] ([ResourceId])
CREATE INDEX [IX_ServiceResources_IsRequired] ON [dbo].[ServiceResources] ([IsRequired])
CREATE INDEX [IX_ServiceResources_Status] ON [dbo].[ServiceResources] ([Status])