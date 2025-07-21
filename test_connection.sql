-- Test database connection and user permissions
USE SchedulerDB;

-- Test if user can SELECT from Tenants table
SELECT 'SELECT Permission Test' AS TestType, COUNT(*) AS RecordCount FROM [dbo].[Tenants];

-- Test if user can INSERT into Tenants table
INSERT INTO [dbo].[Tenants] (
    [Domain], 
    [Name], 
    [Plan], 
    [ContactEmail], 
    [TimeZone], 
    [Currency], 
    [Settings]
) VALUES (
    'test-connection',
    'Test Tenant',
    'starter',
    'test@example.com',
    'UTC',
    'USD',
    '{}'
);

-- Verify the insert worked
SELECT 'INSERT Test Result' AS TestType, * FROM [dbo].[Tenants] WHERE [Domain] = 'test-connection';

-- Clean up test data
DELETE FROM [dbo].[Tenants] WHERE [Domain] = 'test-connection';

PRINT 'Connection test completed successfully!';