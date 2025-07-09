CREATE TABLE [dbo].[NotificationTemplates]
(
    [TemplateId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [Name] [nvarchar](255) NOT NULL,
    [Type] [nvarchar](50) NOT NULL, -- Email, SMS, WhatsApp, Push
    [TriggerEvent] [nvarchar](100) NOT NULL, -- BookingConfirmed, PaymentReceived, etc.
    [Subject] [nvarchar](255) NULL,
    [Body] [nvarchar](max) NOT NULL,
    [Variables] [nvarchar](max) NOT NULL DEFAULT '{}',
    [IsActive] [bit] NOT NULL DEFAULT 1,
    [IsDefault] [bit] NOT NULL DEFAULT 0,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_NotificationTemplates] PRIMARY KEY ([TemplateId]),
    CONSTRAINT [FK_NotificationTemplates_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [UK_NotificationTemplates_TenantId_Name] UNIQUE ([TenantId], [Name])
)

-- Indexes
CREATE INDEX [IX_NotificationTemplates_TenantId] ON [dbo].[NotificationTemplates] ([TenantId])
CREATE INDEX [IX_NotificationTemplates_Type] ON [dbo].[NotificationTemplates] ([Type])
CREATE INDEX [IX_NotificationTemplates_TriggerEvent] ON [dbo].[NotificationTemplates] ([TriggerEvent])
CREATE INDEX [IX_NotificationTemplates_IsActive] ON [dbo].[NotificationTemplates] ([IsActive])
CREATE INDEX [IX_NotificationTemplates_Status] ON [dbo].[NotificationTemplates] ([Status])