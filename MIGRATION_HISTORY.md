# SchedulerApp Migration History

## Migration #001: SQLite to SQL Server - COMPLETED ✅
**Date**: July 25, 2025  
**Scope**: Complete backend database migration from SQLite to SQL Server using existing Dapper ORM

**Components Migrated**:
- **Database Schema**: 36 tables converted from SQLite to SQL Server syntax
- **Connection Strings**: Updated to use SQL Server (DESKTOP-EIO2JN4\SQLEXPRESS01)
- **Repository Layer**: Switched from `SqliteConnection` to `SqlConnection` with `Microsoft.Data.SqlClient`
- **Data Migration**: Successfully migrated all existing data (6 Tenants, 7 Users, 1 Client)
- **SQL Syntax**: Updated `AUTOINCREMENT` to `IDENTITY(1,1)`, `last_insert_rowid()` to `SCOPE_IDENTITY()`

**Database Configuration**:
- **Server**: DESKTOP-EIO2JN4\SQLEXPRESS01
- **Database**: Schedulerapp
- **Authentication**: SQL Server Authentication (sa/Password1)
- **Connection String**: `Server=DESKTOP-EIO2JN4\\SQLEXPRESS01;Database=Schedulerapp;User Id=sa;Password=Password1;TrustServerCertificate=true;`

**Status**: **FULLY COMPLETED** - Backend now uses SQL Server instead of SQLite

## Migration #002: Global Rebranding - COMPLETED ✅
**Date**: July 25, 2025  
**Scope**: Complete application rebranding from "Wellness Spa" to "SchedulerApp" across frontend and backend

**Components Updated**:
- **Frontend Branding**: All user-facing text updated in Ionic and Blazor frontends
- **Configuration Settings**: JWT issuer/audience updated to "SchedulerApp" and "SchedulerAppUsers"
- **Application Names**: Page titles, headers, and navigation updated
- **API Configuration**: JWT settings rebranded in appsettings.json files

**Status**: **FULLY COMPLETED** - Application globally rebranded to SchedulerApp