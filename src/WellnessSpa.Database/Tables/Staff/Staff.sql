CREATE TABLE [dbo].[Staff]
(
    [StaffId] [int] IDENTITY(1,1) NOT NULL,
    [TenantId] [int] NOT NULL,
    [UserId] [int] NULL,
    [FirstName] [nvarchar](100) NOT NULL,
    [LastName] [nvarchar](100) NOT NULL,
    [Email] [nvarchar](255) NOT NULL,
    [Phone] [nvarchar](50) NULL,
    [Title] [nvarchar](100) NULL,
    [Bio] [nvarchar](1000) NULL,
    [Specialties] [nvarchar](max) NOT NULL DEFAULT '{}',
    [ImageUrl] [nvarchar](500) NULL,
    [IsActive] [bit] NOT NULL DEFAULT 1,
    [HourlyRate] [decimal](18,2) NOT NULL DEFAULT 0,
    [CommissionRate] [decimal](5,2) NOT NULL DEFAULT 0,
    [HireDate] [datetime] NOT NULL,
    
    -- Standard audit fields
    [Status] [int] NOT NULL DEFAULT 1,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] [nvarchar](255) NOT NULL,
    [ModifiedOn] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [ModifiedBy] [nvarchar](255) NOT NULL,
    
    CONSTRAINT [PK_Staff] PRIMARY KEY ([StaffId]),
    CONSTRAINT [FK_Staff_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenants] ([TenantId]),
    CONSTRAINT [FK_Staff_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]),
    CONSTRAINT [UK_Staff_TenantId_Email] UNIQUE ([TenantId], [Email])
)

-- Indexes
CREATE INDEX [IX_Staff_TenantId] ON [dbo].[Staff] ([TenantId])
CREATE INDEX [IX_Staff_UserId] ON [dbo].[Staff] ([UserId])
CREATE INDEX [IX_Staff_IsActive] ON [dbo].[Staff] ([IsActive])
CREATE INDEX [IX_Staff_FirstName_LastName] ON [dbo].[Staff] ([FirstName], [LastName])
CREATE INDEX [IX_Staff_Status] ON [dbo].[Staff] ([Status])