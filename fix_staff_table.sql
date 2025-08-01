-- Fix Staff table columns if they are missing or have incorrect names
-- Run this script in SQL Server Management Studio on the Schedulerapp database

USE Schedulerapp;
GO

-- Check if columns exist and add them if missing
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Staff]') AND name = 'Title')
BEGIN
    ALTER TABLE [dbo].[Staff] ADD [Title] NVARCHAR(100) NULL;
    PRINT 'Added Title column to Staff table';
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Staff]') AND name = 'Specialties')
BEGIN
    ALTER TABLE [dbo].[Staff] ADD [Specialties] NVARCHAR(MAX) NOT NULL DEFAULT '[]';
    PRINT 'Added Specialties column to Staff table';
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Staff]') AND name = 'HourlyRate')
BEGIN
    ALTER TABLE [dbo].[Staff] ADD [HourlyRate] DECIMAL(18,2) NOT NULL DEFAULT 0;
    PRINT 'Added HourlyRate column to Staff table';
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Staff]') AND name = 'CommissionRate')
BEGIN
    ALTER TABLE [dbo].[Staff] ADD [CommissionRate] DECIMAL(5,2) NOT NULL DEFAULT 0;
    PRINT 'Added CommissionRate column to Staff table';
END

-- If the columns exist but have different names (e.g., JobTitle instead of Title)
-- Check for JobTitle column and rename it
IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Staff]') AND name = 'JobTitle')
    AND NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Staff]') AND name = 'Title')
BEGIN
    EXEC sp_rename 'Staff.JobTitle', 'Title', 'COLUMN';
    PRINT 'Renamed JobTitle column to Title';
END

-- Show current Staff table structure
SELECT 
    c.name AS ColumnName,
    t.name AS DataType,
    c.max_length,
    c.is_nullable
FROM sys.columns c
INNER JOIN sys.types t ON c.system_type_id = t.system_type_id
WHERE c.object_id = OBJECT_ID('dbo.Staff')
ORDER BY c.column_id;

GO