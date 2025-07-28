CREATE TABLE [dbo].[PackageUsage]
(
    [UsageId] [int] IDENTITY(1,1) NOT NULL,
    [ClientPackageId] [int] NOT NULL,
    [VisitId] [int] NOT NULL,
    [CreditsUsed] [int] NOT NULL DEFAULT 1,
    [UsageDate] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [Notes] [nvarchar](500) NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_PackageUsage] PRIMARY KEY ([UsageId]),
    CONSTRAINT [FK_PackageUsage_ClientPackages] FOREIGN KEY ([ClientPackageId]) REFERENCES [dbo].[ClientPackages] ([ClientPackageId]),
    CONSTRAINT [FK_PackageUsage_Visits] FOREIGN KEY ([VisitId]) REFERENCES [dbo].[Visits] ([VisitId])
)

-- Indexes
CREATE INDEX [IX_PackageUsage_ClientPackageId] ON [dbo].[PackageUsage] ([ClientPackageId])
CREATE INDEX [IX_PackageUsage_VisitId] ON [dbo].[PackageUsage] ([VisitId])
CREATE INDEX [IX_PackageUsage_UsageDate] ON [dbo].[PackageUsage] ([UsageDate])
CREATE INDEX [IX_PackageUsage_Status] ON [dbo].[PackageUsage] ([Status])