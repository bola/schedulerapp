CREATE TABLE [dbo].[BusinessSettings]
(
    [BusinessSettingsId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [BusinessName] [nvarchar](255) NOT NULL,
    [Description] [nvarchar](1000) NULL,
    [Address] [nvarchar](500) NULL,
    [City] [nvarchar](100) NULL,
    [Country] [nvarchar](100) NULL,
    [Phone] [nvarchar](50) NULL,
    [Email] [nvarchar](255) NULL,
    [Website] [nvarchar](255) NULL,
    [OperatingHours] [nvarchar](max) NOT NULL DEFAULT '{}',
    [TaxSettings] [nvarchar](max) NOT NULL DEFAULT '{}',
    [BookingSettings] [nvarchar](max) NOT NULL DEFAULT '{}',
    [NotificationSettings] [nvarchar](max) NOT NULL DEFAULT '{}',
    [LogoUrl] [nvarchar](500) NULL,
    [ThemeSettings] [nvarchar](max) NOT NULL DEFAULT '{}',
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_BusinessSettings] PRIMARY KEY ([BusinessSettingsId]),
    CONSTRAINT [FK_BusinessSettings_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [UK_BusinessSettings_TenantId] UNIQUE ([TenantId])
)

-- Indexes
CREATE INDEX [IX_BusinessSettings_TenantId] ON [dbo].[BusinessSettings] ([TenantId])
CREATE INDEX [IX_BusinessSettings_Status] ON [dbo].[BusinessSettings] ([Status])