CREATE TABLE [dbo].[PaymentMethods]
(
    [PaymentMethodId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [Name] [nvarchar](255) NOT NULL,
    [Type] [nvarchar](50) NOT NULL, -- Cash, Card, Transfer, Gateway
    [Configuration] [nvarchar](max) NOT NULL DEFAULT '{}',
    [IsActive] [bit] NOT NULL DEFAULT 1,
    [IsDefault] [bit] NOT NULL DEFAULT 0,
    [ProcessingFee] [decimal](18,2) NOT NULL DEFAULT 0,
    [ProcessingFeeType] [nvarchar](20) NOT NULL DEFAULT 'Fixed', -- Fixed or Percentage
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_PaymentMethods] PRIMARY KEY ([PaymentMethodId]),
    CONSTRAINT [FK_PaymentMethods_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [UK_PaymentMethods_TenantId_Name] UNIQUE ([TenantId], [Name])
)

-- Indexes
CREATE INDEX [IX_PaymentMethods_TenantId] ON [dbo].[PaymentMethods] ([TenantId])
CREATE INDEX [IX_PaymentMethods_Type] ON [dbo].[PaymentMethods] ([Type])
CREATE INDEX [IX_PaymentMethods_IsActive] ON [dbo].[PaymentMethods] ([IsActive])
CREATE INDEX [IX_PaymentMethods_IsDefault] ON [dbo].[PaymentMethods] ([IsDefault])
CREATE INDEX [IX_PaymentMethods_Status] ON [dbo].[PaymentMethods] ([Status])