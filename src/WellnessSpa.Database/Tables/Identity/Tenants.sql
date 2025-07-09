CREATE TABLE [dbo].[Tenants]
(
    [TenantId] [int] IDENTITY(1,1) NOT NULL,
    [Name] [nvarchar](255) NOT NULL,
    [Domain] [nvarchar](255) NOT NULL,
    [Plan] [nvarchar](100) NOT NULL DEFAULT 'Basic',
    [ContactEmail] [nvarchar](255) NOT NULL,
    [ContactPhone] [nvarchar](50) NULL,
    [TimeZone] [nvarchar](100) NOT NULL DEFAULT 'UTC',
    [Currency] [nvarchar](10) NOT NULL DEFAULT 'NGN',
    [LogoUrl] [nvarchar](500) NULL,
    [Settings] [nvarchar](max) NOT NULL DEFAULT '{}',
    [SubscriptionExpiryDate] [datetime] NULL,
    [IsActive] [bit] NOT NULL DEFAULT 1,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_Tenants] PRIMARY KEY ([TenantId]),
    CONSTRAINT [UK_Tenants_Domain] UNIQUE ([Domain]),
    CONSTRAINT [UK_Tenants_ContactEmail] UNIQUE ([ContactEmail])
)

-- Indexes
CREATE INDEX [IX_Tenants_IsActive] ON [dbo].[Tenants] ([IsActive])
CREATE INDEX [IX_Tenants_Status] ON [dbo].[Tenants] ([Status])
CREATE INDEX [IX_Tenants_SubscriptionExpiry] ON [dbo].[Tenants] ([SubscriptionExpiryDate])