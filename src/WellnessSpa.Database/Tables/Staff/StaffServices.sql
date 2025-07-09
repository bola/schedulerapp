CREATE TABLE [dbo].[StaffServices]
(
    [StaffServiceId] [int] IDENTITY(1,1) NOT NULL,
    [StaffId] [int] NOT NULL,
    [ServiceId] [int] NOT NULL,
    [IsPrimary] [bit] NOT NULL DEFAULT 0,
    [CustomRate] [decimal](18,2) NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_StaffServices] PRIMARY KEY ([StaffServiceId]),
    CONSTRAINT [FK_StaffServices_Staff] FOREIGN KEY ([StaffId]) REFERENCES [dbo].[Staff] ([StaffId]) ON DELETE CASCADE,
    CONSTRAINT [FK_StaffServices_Services] FOREIGN KEY ([ServiceId]) REFERENCES [dbo].[Services] ([ServiceId]) ON DELETE CASCADE,
    CONSTRAINT [UK_StaffServices_StaffId_ServiceId] UNIQUE ([StaffId], [ServiceId])
)

-- Indexes
CREATE INDEX [IX_StaffServices_StaffId] ON [dbo].[StaffServices] ([StaffId])
CREATE INDEX [IX_StaffServices_ServiceId] ON [dbo].[StaffServices] ([ServiceId])
CREATE INDEX [IX_StaffServices_IsPrimary] ON [dbo].[StaffServices] ([IsPrimary])
CREATE INDEX [IX_StaffServices_Status] ON [dbo].[StaffServices] ([Status])