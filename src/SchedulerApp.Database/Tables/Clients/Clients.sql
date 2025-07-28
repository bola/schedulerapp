CREATE TABLE [dbo].[Clients]
(
    [ClientId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [FirstName] [nvarchar](100) NOT NULL,
    [LastName] [nvarchar](100) NOT NULL,
    [Email] [nvarchar](255) NOT NULL,
    [Phone] [nvarchar](50) NOT NULL,
    [VIPStatus] [nvarchar](20) NOT NULL DEFAULT 'Regular', -- Regular, VIP, New
    [LastVisitDate] [datetime] NULL,
    [TotalVisits] [int] NOT NULL DEFAULT 0,
    [TotalSpent] [decimal](18,2) NOT NULL DEFAULT 0,
    [IsActive] [bit] NOT NULL DEFAULT 1,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_Clients] PRIMARY KEY ([ClientId]),
    CONSTRAINT [FK_Clients_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [UK_Clients_TenantId_Email] UNIQUE ([TenantId], [Email])
)

-- Indexes
CREATE INDEX [IX_Clients_TenantId] ON [dbo].[Clients] ([TenantId])
CREATE INDEX [IX_Clients_Email] ON [dbo].[Clients] ([Email])
CREATE INDEX [IX_Clients_Phone] ON [dbo].[Clients] ([Phone])
CREATE INDEX [IX_Clients_FirstName_LastName] ON [dbo].[Clients] ([FirstName], [LastName])
CREATE INDEX [IX_Clients_VIPStatus] ON [dbo].[Clients] ([VIPStatus])
CREATE INDEX [IX_Clients_LastVisitDate] ON [dbo].[Clients] ([LastVisitDate])
CREATE INDEX [IX_Clients_IsActive] ON [dbo].[Clients] ([IsActive])
CREATE INDEX [IX_Clients_Status] ON [dbo].[Clients] ([Status])