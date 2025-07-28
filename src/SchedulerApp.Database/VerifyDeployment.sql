-- Verify Database Deployment
-- Run this script to check which tables exist and which are missing

USE [SchedulerDB]
GO

PRINT '========================================='
PRINT 'WellnessSpa Database Verification Report'
PRINT '========================================='
PRINT ''

-- Check if database exists
IF DB_ID('SchedulerDB') IS NULL
BEGIN
    PRINT 'ERROR: Database SchedulerDB does not exist!'
    RETURN
END

-- List all existing tables
PRINT 'EXISTING TABLES:'
PRINT '---------------'
SELECT 
    TABLE_SCHEMA as [Schema],
    TABLE_NAME as [Table Name],
    TABLE_TYPE as [Type]
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME

PRINT ''
PRINT 'TABLE COUNT:'
SELECT COUNT(*) as [Total Tables] FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'

PRINT ''
PRINT 'EXPECTED TABLES (should be 36):'
PRINT '-------------------------------'

-- Check for each expected table
DECLARE @expectedTables TABLE (TableName NVARCHAR(100), Category NVARCHAR(50))

INSERT INTO @expectedTables VALUES
-- Identity Tables
('Tenants', 'Identity'),
('Users', 'Identity'),
('UserProfiles', 'Identity'),
('UserSessions', 'Identity'),
('UserRoles', 'Identity'),

-- Business Configuration
('BusinessSettings', 'Business'),
('ServiceCategories', 'Business'),
('PaymentMethods', 'Business'),
('NotificationTemplates', 'Business'),

-- Staff Tables
('Staff', 'Staff'),
('StaffAvailability', 'Staff'),
('StaffServices', 'Staff'),

-- Services & Resources
('Services', 'Services'),
('Resources', 'Services'),
('ResourceAvailability', 'Services'),
('ServiceResources', 'Services'),

-- Client Tables
('Clients', 'Clients'),
('ClientProfiles', 'Clients'),
('ClientNotes', 'Clients'),
('ClientConsents', 'Clients'),

-- Booking & Visit Tables
('Bookings', 'Bookings'),
('Visits', 'Bookings'),
('VisitServices', 'Bookings'),
('VisitNotes', 'Bookings'),
('AppointmentHistory', 'Bookings'),

-- Payment & Package Tables
('Payments', 'Payments'),
('Packages', 'Payments'),
('ClientPackages', 'Payments'),
('PackageUsage', 'Payments'),
('Refunds', 'Payments'),

-- Inventory Tables
('Products', 'Inventory'),
('Inventory', 'Inventory'),
('Suppliers', 'Inventory'),
('StockMovements', 'Inventory'),

-- Sales Tables
('QuickSales', 'Sales'),
('QuickSaleItems', 'Sales')

SELECT 
    e.Category,
    e.TableName,
    CASE 
        WHEN t.TABLE_NAME IS NOT NULL THEN 'EXISTS ✓'
        ELSE 'MISSING ✗'
    END as Status
FROM @expectedTables e
LEFT JOIN INFORMATION_SCHEMA.TABLES t ON e.TableName = t.TABLE_NAME AND t.TABLE_TYPE = 'BASE TABLE'
ORDER BY e.Category, e.TableName

PRINT ''
PRINT 'MISSING TABLES:'
PRINT '--------------'
SELECT 
    e.Category + '.' + e.TableName as [Missing Table]
FROM @expectedTables e
LEFT JOIN INFORMATION_SCHEMA.TABLES t ON e.TableName = t.TABLE_NAME AND t.TABLE_TYPE = 'BASE TABLE'
WHERE t.TABLE_NAME IS NULL
ORDER BY e.Category, e.TableName

-- Check for foreign key constraint errors
PRINT ''
PRINT 'FOREIGN KEY CONSTRAINTS:'
PRINT '-----------------------'
SELECT 
    fk.name AS [Constraint Name],
    OBJECT_NAME(fk.parent_object_id) AS [Table Name],
    COL_NAME(fc.parent_object_id, fc.parent_column_id) AS [Column Name],
    OBJECT_NAME (fk.referenced_object_id) AS [Referenced Table],
    COL_NAME(fc.referenced_object_id, fc.referenced_column_id) AS [Referenced Column]
FROM sys.foreign_keys AS fk
INNER JOIN sys.foreign_key_columns AS fc ON fk.object_id = fc.constraint_object_id
ORDER BY [Table Name], [Constraint Name]

PRINT ''
PRINT 'VERIFICATION COMPLETE'
PRINT '===================='