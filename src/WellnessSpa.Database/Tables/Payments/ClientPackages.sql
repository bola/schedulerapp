CREATE TABLE [dbo].[ClientPackages]
(
    [ClientPackageId] [int] IDENTITY(1,1) NOT NULL,
    [ClientId] [int] NOT NULL,
    [PackageId] [int] NOT NULL,
    [RemainingCredits] [int] NOT NULL,
    [TotalCredits] [int] NOT NULL,
    [PurchaseDate] [datetime] NOT NULL,
    [ExpiryDate] [datetime] NOT NULL,
    [IsActive] [bit] NOT NULL DEFAULT 1,
    [PaymentId] [int] NULL, -- Link to payment record
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_ClientPackages] PRIMARY KEY ([ClientPackageId]),
    CONSTRAINT [FK_ClientPackages_Clients] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
    CONSTRAINT [FK_ClientPackages_Packages] FOREIGN KEY ([PackageId]) REFERENCES [dbo].[Packages] ([PackageId]),
    CONSTRAINT [FK_ClientPackages_Payments] FOREIGN KEY ([PaymentId]) REFERENCES [dbo].[Payments] ([PaymentId])
)

-- Indexes
CREATE INDEX [IX_ClientPackages_ClientId] ON [dbo].[ClientPackages] ([ClientId])
CREATE INDEX [IX_ClientPackages_PackageId] ON [dbo].[ClientPackages] ([PackageId])
CREATE INDEX [IX_ClientPackages_PaymentId] ON [dbo].[ClientPackages] ([PaymentId])
CREATE INDEX [IX_ClientPackages_ExpiryDate] ON [dbo].[ClientPackages] ([ExpiryDate])
CREATE INDEX [IX_ClientPackages_IsActive] ON [dbo].[ClientPackages] ([IsActive])
CREATE INDEX [IX_ClientPackages_RemainingCredits] ON [dbo].[ClientPackages] ([RemainingCredits])
CREATE INDEX [IX_ClientPackages_Status] ON [dbo].[ClientPackages] ([Status])