CREATE TABLE [dbo].[StaffAvailability]
(
    [AvailabilityId] [int] IDENTITY(1,1) NOT NULL,
    [StaffId] [int] NOT NULL,
    [DayOfWeek] [int] NOT NULL, -- 0 = Sunday, 1 = Monday, etc.
    [StartTime] [nvarchar](10) NOT NULL,
    [EndTime] [nvarchar](10) NOT NULL,
    [IsAvailable] [bit] NOT NULL DEFAULT 1,
    [SpecificDate] [date] NULL, -- For specific date overrides
    [Notes] [nvarchar](500) NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_StaffAvailability] PRIMARY KEY ([AvailabilityId]),
    CONSTRAINT [FK_StaffAvailability_Staff] FOREIGN KEY ([StaffId]) REFERENCES [dbo].[Staff] ([StaffId]) ON DELETE CASCADE
)

-- Indexes
CREATE INDEX [IX_StaffAvailability_StaffId] ON [dbo].[StaffAvailability] ([StaffId])
CREATE INDEX [IX_StaffAvailability_DayOfWeek] ON [dbo].[StaffAvailability] ([DayOfWeek])
CREATE INDEX [IX_StaffAvailability_SpecificDate] ON [dbo].[StaffAvailability] ([SpecificDate])
CREATE INDEX [IX_StaffAvailability_IsAvailable] ON [dbo].[StaffAvailability] ([IsAvailable])
CREATE INDEX [IX_StaffAvailability_Status] ON [dbo].[StaffAvailability] ([Status])