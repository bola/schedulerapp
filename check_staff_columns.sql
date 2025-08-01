-- Check if the Staff table has the correct columns
-- Run this in SQL Server Management Studio

-- Check current schema
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Staff'
ORDER BY ORDINAL_POSITION;

-- If columns are missing, add them:
/*
-- Add missing columns if needed
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Staff]') AND name = 'Title')
    ALTER TABLE [dbo].[Staff] ADD [Title] NVARCHAR(100) NULL;

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Staff]') AND name = 'Specialties')
    ALTER TABLE [dbo].[Staff] ADD [Specialties] NVARCHAR(MAX) NOT NULL DEFAULT '{}';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Staff]') AND name = 'HourlyRate')
    ALTER TABLE [dbo].[Staff] ADD [HourlyRate] DECIMAL(18,2) NOT NULL DEFAULT 0;

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Staff]') AND name = 'CommissionRate')
    ALTER TABLE [dbo].[Staff] ADD [CommissionRate] DECIMAL(5,2) NOT NULL DEFAULT 0;
*/

-- Alternative: Check for case-sensitivity issues
-- SQL Server might be case-sensitive depending on collation
SELECT 
    name AS ColumnName,
    system_type_id,
    max_length,
    is_nullable
FROM sys.columns
WHERE object_id = OBJECT_ID('dbo.Staff')
ORDER BY column_id;