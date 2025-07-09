CREATE TABLE [dbo].[AppointmentHistory]
(
    [HistoryId] [int] IDENTITY(1,1) NOT NULL,
    [BookingId] [int] NOT NULL,
    [StatusChange] [nvarchar](100) NOT NULL,
    [PreviousStatus] [int] NULL,
    [NewStatus] [int] NOT NULL,
    [ChangedBy] [nvarchar](255) NOT NULL,
    [ChangeReason] [nvarchar](500) NULL,
    [ChangeDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_AppointmentHistory] PRIMARY KEY ([HistoryId]),
    CONSTRAINT [FK_AppointmentHistory_Bookings] FOREIGN KEY ([BookingId]) REFERENCES [dbo].[Bookings] ([BookingId]) ON DELETE CASCADE
)

-- Indexes
CREATE INDEX [IX_AppointmentHistory_BookingId] ON [dbo].[AppointmentHistory] ([BookingId])
CREATE INDEX [IX_AppointmentHistory_ChangeDate] ON [dbo].[AppointmentHistory] ([ChangeDate])
CREATE INDEX [IX_AppointmentHistory_NewStatus] ON [dbo].[AppointmentHistory] ([NewStatus])
CREATE INDEX [IX_AppointmentHistory_ChangedBy] ON [dbo].[AppointmentHistory] ([ChangedBy])
CREATE INDEX [IX_AppointmentHistory_Status] ON [dbo].[AppointmentHistory] ([Status])