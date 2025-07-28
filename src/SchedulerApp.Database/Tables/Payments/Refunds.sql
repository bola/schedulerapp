CREATE TABLE [dbo].[Refunds]
(
    [RefundId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [OriginalPaymentId] [int] NOT NULL,
    [Amount] [decimal](18,2) NOT NULL,
    [Reason] [nvarchar](500) NOT NULL,
    [RefundMethod] [nvarchar](50) NOT NULL, -- Same as original, Cash, Transfer
    [RefundDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ProcessedBy] [nvarchar](255) NOT NULL,
    [RefundStatus] [nvarchar](50) NOT NULL DEFAULT 'Pending', -- Pending, Completed, Failed
    [Notes] [nvarchar](1000) NULL,
    [TransactionId] [nvarchar](255) NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_Refunds] PRIMARY KEY ([RefundId]),
    CONSTRAINT [FK_Refunds_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [FK_Refunds_Payments] FOREIGN KEY ([OriginalPaymentId]) REFERENCES [dbo].[Payments] ([PaymentId])
)

-- Indexes
CREATE INDEX [IX_Refunds_TenantId] ON [dbo].[Refunds] ([TenantId])
CREATE INDEX [IX_Refunds_OriginalPaymentId] ON [dbo].[Refunds] ([OriginalPaymentId])
CREATE INDEX [IX_Refunds_RefundDate] ON [dbo].[Refunds] ([RefundDate])
CREATE INDEX [IX_Refunds_RefundStatus] ON [dbo].[Refunds] ([RefundStatus])
CREATE INDEX [IX_Refunds_ProcessedBy] ON [dbo].[Refunds] ([ProcessedBy])
CREATE INDEX [IX_Refunds_Status] ON [dbo].[Refunds] ([Status])