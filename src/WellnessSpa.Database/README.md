# WellnessSpa Database Deployment

This directory contains the database schema and deployment scripts for the WellnessSpa Management System.

## Quick Start

### Option 1: Automated Deployment (Recommended)
1. Open Command Prompt as Administrator
2. Navigate to this directory
3. Run: `Deploy.bat`

### Option 2: Manual Deployment
1. Open SQL Server Management Studio (SSMS)
2. Connect to `DESKTOP-EIO2JN4\SQLEXPRESS01`
3. Create database `SchedulerDB` if it doesn't exist
4. Open and run `ManualDeploy.sql` against the `SchedulerDB` database

### Option 3: Visual Studio Deployment
1. Open Visual Studio
2. Load `WellnessSpa.Database.sqlproj`
3. Right-click project → Publish
4. Use `PublishProfiles\Local.publish.xml` or create new profile:
   - **Server**: `DESKTOP-EIO2JN4\SQLEXPRESS01`
   - **Database**: `SchedulerDB`
   - **Authentication**: Windows Authentication

## Database Structure

The database includes 36 tables organized into logical groups:

### Identity & Security (5 tables)
- `Tenants` - Multi-tenant business isolation
- `Users` - User authentication and management
- `UserProfiles` - Extended user information
- `UserSessions` - Active session tracking
- `UserRoles` - Role-based access control

### Business Configuration (4 tables)
- `BusinessSettings` - Tenant-specific configuration
- `ServiceCategories` - Service organization
- `PaymentMethods` - Payment gateway configuration
- `NotificationTemplates` - Email/SMS templates

### Staff Management (3 tables)
- `Staff` - Employee profiles
- `StaffAvailability` - Schedule management
- `StaffServices` - Service assignments

### Services & Resources (4 tables)
- `Services` - Service catalog
- `Resources` - Rooms and equipment
- `ResourceAvailability` - Resource scheduling
- `ServiceResources` - Service-resource mapping

### Client Management (4 tables)
- `Clients` - Client profiles
- `ClientProfiles` - Extended client data
- `ClientNotes` - Interaction history
- `ClientConsents` - Consent tracking

### Booking & Visits (5 tables)
- `Bookings` - Appointment scheduling
- `Visits` - Service delivery tracking
- `VisitServices` - Multi-service visits
- `VisitNotes` - Service notes
- `AppointmentHistory` - Change audit trail

### Payments & Packages (5 tables)
- `Payments` - Financial transactions
- `Packages` - Service package definitions
- `ClientPackages` - Client package ownership
- `PackageUsage` - Credit consumption
- `Refunds` - Refund processing

### Inventory Management (4 tables)
- `Products` - Product catalog
- `Inventory` - Stock levels
- `Suppliers` - Supplier management
- `StockMovements` - Inventory audit trail

### Sales (2 tables)
- `QuickSales` - POS transactions
- `QuickSaleItems` - Transaction line items

## Connection Details

After successful deployment, use these connection details:

**Server**: `DESKTOP-EIO2JN4\SQLEXPRESS01`  
**Database**: `SchedulerDB`  
**Authentication**: Windows Authentication

**Connection String**:
```
Server=DESKTOP-EIO2JN4\SQLEXPRESS01;Database=SchedulerDB;Integrated Security=true;TrustServerCertificate=true;
```

## Troubleshooting

### Common Issues

1. **SQL Server not found**
   - Verify SQL Server Express is running
   - Check SQL Server Configuration Manager
   - Ensure TCP/IP is enabled

2. **Permission denied**
   - Run Command Prompt as Administrator
   - Ensure your Windows account has SQL Server permissions

3. **Database already exists**
   - The scripts handle existing databases safely
   - Tables are created only if they don't exist

4. **Build errors in Visual Studio**
   - Ensure SQL Server Data Tools (SSDT) is installed
   - Update Visual Studio to latest version
   - Check project references are correct

### Manual Verification

After deployment, verify the installation:

```sql
-- Connect to SchedulerDB and run:
SELECT 
    TABLE_SCHEMA,
    TABLE_NAME,
    TABLE_TYPE
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_SCHEMA, TABLE_NAME
```

You should see 36+ tables in the `dbo` schema.

## Seed Data

The deployment includes basic seed data:
- Demo tenant (localhost)
- Default service category (Massage Therapy)
- Sample service (Deep Tissue Massage)
- Default resource (Massage Room 1)

## Next Steps

1. **Verify deployment** by connecting to the database
2. **Update connection strings** in your applications
3. **Test the API** endpoints with the new database
4. **Import additional data** as needed

## Support

If you encounter issues:
1. Check the error messages carefully
2. Verify SQL Server is running
3. Ensure proper permissions
4. Review the manual deployment script for specific errors
5. Use SQL Server Management Studio for direct troubleshooting