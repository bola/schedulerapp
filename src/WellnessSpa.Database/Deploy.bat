@echo off
echo WellnessSpa Database Deployment
echo ================================
echo.
echo This script will deploy the database to:
echo Server: DESKTOP-EIO2JN4\SQLEXPRESS01
echo Database: SchedulerDB
echo.

REM Check if SQLCMD is available
sqlcmd -? >nul 2>&1
if %errorlevel% neq 0 (
    echo ERROR: SQLCMD is not available in the PATH.
    echo Please install SQL Server Command Line Tools or SQL Server Management Studio.
    echo.
    echo Alternative: Open SQL Server Management Studio and run ManualDeploy.sql manually.
    pause
    exit /b 1
)

echo Creating database if it doesn't exist...
sqlcmd -S "DESKTOP-EIO2JN4\SQLEXPRESS01" -E -Q "IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'SchedulerDB') BEGIN CREATE DATABASE [SchedulerDB] END"

if %errorlevel% neq 0 (
    echo ERROR: Failed to create database. Please check:
    echo 1. SQL Server instance is running
    echo 2. You have appropriate permissions
    echo 3. Server name is correct: DESKTOP-EIO2JN4\SQLEXPRESS01
    pause
    exit /b 1
)

echo Database created/verified successfully!
echo.
echo Deploying database schema...
sqlcmd -S "DESKTOP-EIO2JN4\SQLEXPRESS01" -E -d "SchedulerDB" -i "ManualDeploy.sql"

if %errorlevel% neq 0 (
    echo ERROR: Failed to deploy database schema.
    echo Please check the ManualDeploy.sql file for errors.
    pause
    exit /b 1
)

echo.
echo ================================
echo SUCCESS: Database deployed successfully!
echo ================================
echo.
echo Connection Details:
echo Server: DESKTOP-EIO2JN4\SQLEXPRESS01
echo Database: SchedulerDB
echo Authentication: Windows Authentication
echo.
echo Connection String for your application:
echo Server=DESKTOP-EIO2JN4\SQLEXPRESS01;Database=SchedulerDB;Integrated Security=true;TrustServerCertificate=true;
echo.
pause