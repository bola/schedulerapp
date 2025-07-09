CREATE TABLE [dbo].[ResourceAvailability]
(
    [AvailabilityId] [int] IDENTITY(1,1) NOT NULL,
    [ResourceId] [int] NOT NULL,
    [Date] [date] NOT NULL,
    [StartTime] [nvarchar](10) NOT NULL,
    [EndTime] [nvarchar](10) NOT NULL,
    [IsBlocked] [bit] NOT NULL DEFAULT 0,
    [BlockReason] [nvarchar](255) NULL,
    [BookingId] [int] NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_ResourceAvailability] PRIMARY KEY ([AvailabilityId]),
    CONSTRAINT [FK_ResourceAvailability_Resources] FOREIGN KEY ([ResourceId]) REFERENCES [dbo].[Resources] ([ResourceId]) ON DELETE CASCADE
)

-- Indexes
CREATE INDEX [IX_ResourceAvailability_ResourceId] ON [dbo].[ResourceAvailability] ([ResourceId])
CREATE INDEX [IX_ResourceAvailability_Date] ON [dbo].[ResourceAvailability] ([Date])
CREATE INDEX [IX_ResourceAvailability_IsBlocked] ON [dbo].[ResourceAvailability] ([IsBlocked])
CREATE INDEX [IX_ResourceAvailability_BookingId] ON [dbo].[ResourceAvailability] ([BookingId])
CREATE INDEX [IX_ResourceAvailability_Status] ON [dbo].[ResourceAvailability] ([Status])
CREATE INDEX [IX_ResourceAvailability_Date_Time] ON [dbo].[ResourceAvailability] ([Date], [StartTime], [EndTime])