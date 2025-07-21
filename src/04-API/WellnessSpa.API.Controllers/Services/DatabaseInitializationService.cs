using Microsoft.Data.Sqlite;
using System.Reflection;

namespace WellnessSpa.API.Controllers.Services
{
    public class DatabaseInitializationService
    {
        private readonly string _connectionString;
        private readonly ILogger<DatabaseInitializationService> _logger;

        public DatabaseInitializationService(IConfiguration configuration, ILogger<DatabaseInitializationService> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("DefaultConnection connection string is not configured.");
            _logger = logger;
        }

        public async Task InitializeAsync()
        {
            _logger.LogInformation("Initializing SQLite database...");
            
            try
            {
                using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();
                
                // Read the schema SQL file
                var assembly = Assembly.GetExecutingAssembly();
                var resourceName = "WellnessSpa.API.Controllers.sqlite_schema.sql";
                
                string schemaScript;
                using (var stream = assembly.GetManifestResourceStream(resourceName))
                {
                    if (stream == null)
                    {
                        // If embedded resource doesn't work, try reading from file
                        var basePath = Path.GetDirectoryName(assembly.Location) ?? "";
                        var schemaPath = Path.Combine(basePath, "sqlite_schema.sql");
                        
                        if (File.Exists(schemaPath))
                        {
                            schemaScript = await File.ReadAllTextAsync(schemaPath);
                        }
                        else
                        {
                            // Fallback: inline schema
                            schemaScript = GetInlineSchema();
                        }
                    }
                    else
                    {
                        using var reader = new StreamReader(stream);
                        schemaScript = await reader.ReadToEndAsync();
                    }
                }
                
                // Execute the schema script
                using var command = connection.CreateCommand();
                command.CommandText = schemaScript;
                await command.ExecuteNonQueryAsync();
                
                _logger.LogInformation("SQLite database initialized successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize SQLite database");
                throw;
            }
        }

        private string GetInlineSchema()
        {
            return @"
-- WellnessSpa SQLite Database Schema - Complete 36 Tables
PRAGMA foreign_keys = ON;

-- =============================================
-- PHASE 1: Identity Tables (No Dependencies)
-- =============================================

-- Tenants table
CREATE TABLE IF NOT EXISTS Tenants (
    TenantId INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Domain TEXT NOT NULL UNIQUE,
    Plan TEXT NOT NULL DEFAULT 'Basic',
    ContactEmail TEXT NOT NULL UNIQUE,
    ContactPhone TEXT,
    TimeZone TEXT NOT NULL DEFAULT 'UTC',
    Currency TEXT NOT NULL DEFAULT 'NGN',
    LogoUrl TEXT,
    Settings TEXT NOT NULL DEFAULT '{}',
    SubscriptionExpiryDate TEXT,
    IsActive INTEGER NOT NULL DEFAULT 1,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL
);

-- Users table (depends on Tenants)
CREATE TABLE IF NOT EXISTS Users (
    UserId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL,
    Email TEXT NOT NULL,
    PasswordHash TEXT NOT NULL,
    Salt TEXT NOT NULL,
    Role INTEGER NOT NULL,
    IsActive INTEGER NOT NULL DEFAULT 1,
    EmailConfirmed INTEGER NOT NULL DEFAULT 0,
    LastLoginDate TEXT,
    RefreshToken TEXT,
    RefreshTokenExpiryTime TEXT,
    PasswordResetToken TEXT,
    PasswordResetExpiry TEXT,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    UNIQUE(TenantId, Email)
);

-- UserProfiles table (depends on Users)
CREATE TABLE IF NOT EXISTS UserProfiles (
    UserProfileId INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    Phone TEXT,
    Address TEXT,
    City TEXT,
    Country TEXT,
    ProfileImageUrl TEXT,
    Bio TEXT,
    DateOfBirth TEXT,
    Gender TEXT,
    PreferredLanguage TEXT NOT NULL DEFAULT 'en',
    TimeZone TEXT NOT NULL DEFAULT 'UTC',
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    UNIQUE(UserId)
);

-- UserSessions table (depends on Users)
CREATE TABLE IF NOT EXISTS UserSessions (
    UserSessionId INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    SessionToken TEXT NOT NULL UNIQUE,
    IpAddress TEXT,
    UserAgent TEXT,
    LoginTime TEXT NOT NULL DEFAULT (datetime('now')),
    LastActivityTime TEXT NOT NULL DEFAULT (datetime('now')),
    LogoutTime TEXT,
    IsActive INTEGER NOT NULL DEFAULT 1,
    ExpiryTime TEXT NOT NULL,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- UserRoles table (depends on Users)
CREATE TABLE IF NOT EXISTS UserRoles (
    UserRoleId INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    RoleName TEXT NOT NULL,
    RoleDescription TEXT,
    Permissions TEXT NOT NULL DEFAULT '{}',
    IsActive INTEGER NOT NULL DEFAULT 1,
    AssignedDate TEXT NOT NULL DEFAULT (datetime('now')),
    RevokedDate TEXT,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- PHASE 2: Business Configuration Tables
-- =============================================

-- BusinessSettings table (depends on Tenants)
CREATE TABLE IF NOT EXISTS BusinessSettings (
    BusinessSettingId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL UNIQUE,
    BusinessName TEXT NOT NULL,
    BusinessDescription TEXT,
    BusinessType TEXT NOT NULL DEFAULT 'Spa',
    Address TEXT,
    City TEXT,
    Country TEXT,
    Phone TEXT,
    Email TEXT,
    Website TEXT,
    LogoUrl TEXT,
    WorkingHours TEXT NOT NULL DEFAULT '{}',
    BookingSettings TEXT NOT NULL DEFAULT '{}',
    PaymentSettings TEXT NOT NULL DEFAULT '{}',
    NotificationSettings TEXT NOT NULL DEFAULT '{}',
    Currency TEXT NOT NULL DEFAULT 'NGN',
    TimeZone TEXT NOT NULL DEFAULT 'UTC',
    Language TEXT NOT NULL DEFAULT 'en',
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- ServiceCategories table (depends on Tenants)
CREATE TABLE IF NOT EXISTS ServiceCategories (
    ServiceCategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL,
    Name TEXT NOT NULL,
    Description TEXT,
    DisplayOrder INTEGER NOT NULL DEFAULT 0,
    IsActive INTEGER NOT NULL DEFAULT 1,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- PaymentMethods table (depends on Tenants)
CREATE TABLE IF NOT EXISTS PaymentMethods (
    PaymentMethodId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL,
    Name TEXT NOT NULL,
    Description TEXT,
    MethodType TEXT NOT NULL,
    IsActive INTEGER NOT NULL DEFAULT 1,
    ProcessingFee DECIMAL(5,2) NOT NULL DEFAULT 0,
    Configuration TEXT NOT NULL DEFAULT '{}',
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- NotificationTemplates table (depends on Tenants)
CREATE TABLE IF NOT EXISTS NotificationTemplates (
    NotificationTemplateId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL,
    Name TEXT NOT NULL,
    Type TEXT NOT NULL,
    Subject TEXT,
    Template TEXT NOT NULL,
    IsActive INTEGER NOT NULL DEFAULT 1,
    Language TEXT NOT NULL DEFAULT 'en',
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- PHASE 3: Service and Resource Tables
-- =============================================

-- Services table (depends on Tenants, ServiceCategories)
CREATE TABLE IF NOT EXISTS Services (
    ServiceId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL,
    ServiceCategoryId INTEGER,
    Name TEXT NOT NULL,
    Description TEXT,
    Duration INTEGER NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    ImageUrl TEXT,
    IsActive INTEGER NOT NULL DEFAULT 1,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    FOREIGN KEY (ServiceCategoryId) REFERENCES ServiceCategories(ServiceCategoryId)
);

-- Resources table (depends on Tenants)
CREATE TABLE IF NOT EXISTS Resources (
    ResourceId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL,
    Name TEXT NOT NULL,
    ResourceType TEXT NOT NULL,
    Description TEXT,
    Capacity INTEGER NOT NULL DEFAULT 1,
    IsActive INTEGER NOT NULL DEFAULT 1,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- ServiceResources table (depends on Services, Resources)
CREATE TABLE IF NOT EXISTS ServiceResources (
    ServiceResourceId INTEGER PRIMARY KEY AUTOINCREMENT,
    ServiceId INTEGER NOT NULL,
    ResourceId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    IsRequired INTEGER NOT NULL DEFAULT 0,
    SetupTime INTEGER NOT NULL DEFAULT 0,
    CleanupTime INTEGER NOT NULL DEFAULT 0,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId),
    FOREIGN KEY (ResourceId) REFERENCES Resources(ResourceId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    UNIQUE(ServiceId, ResourceId)
);

-- ResourceAvailability table (depends on Resources)
CREATE TABLE IF NOT EXISTS ResourceAvailability (
    ResourceAvailabilityId INTEGER PRIMARY KEY AUTOINCREMENT,
    ResourceId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    DayOfWeek INTEGER NOT NULL,
    StartTime TEXT NOT NULL,
    EndTime TEXT NOT NULL,
    IsAvailable INTEGER NOT NULL DEFAULT 1,
    EffectiveDate TEXT NOT NULL,
    ExpiryDate TEXT,
    Notes TEXT,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (ResourceId) REFERENCES Resources(ResourceId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- PHASE 4: Staff Tables
-- =============================================

-- Staff table (depends on Tenants, Users)
CREATE TABLE IF NOT EXISTS Staff (
    StaffId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL,
    UserId INTEGER,
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    Email TEXT NOT NULL,
    Phone TEXT,
    Position TEXT,
    Bio TEXT,
    ImageUrl TEXT,
    HireDate TEXT,
    IsActive INTEGER NOT NULL DEFAULT 1,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- StaffAvailability table (depends on Staff)
CREATE TABLE IF NOT EXISTS StaffAvailability (
    StaffAvailabilityId INTEGER PRIMARY KEY AUTOINCREMENT,
    StaffId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    DayOfWeek INTEGER NOT NULL,
    StartTime TEXT NOT NULL,
    EndTime TEXT NOT NULL,
    IsAvailable INTEGER NOT NULL DEFAULT 1,
    BreakStartTime TEXT,
    BreakEndTime TEXT,
    EffectiveDate TEXT NOT NULL,
    ExpiryDate TEXT,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (StaffId) REFERENCES Staff(StaffId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- StaffServices table (depends on Staff, Services)
CREATE TABLE IF NOT EXISTS StaffServices (
    StaffServiceId INTEGER PRIMARY KEY AUTOINCREMENT,
    StaffId INTEGER NOT NULL,
    ServiceId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    IsActive INTEGER NOT NULL DEFAULT 1,
    AssignedDate TEXT NOT NULL DEFAULT (datetime('now')),
    RemovedDate TEXT,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (StaffId) REFERENCES Staff(StaffId),
    FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    UNIQUE(StaffId, ServiceId)
);

-- =============================================
-- PHASE 5: Client Tables
-- =============================================

-- Clients table (depends on Tenants)
CREATE TABLE IF NOT EXISTS Clients (
    ClientId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL,
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    Email TEXT NOT NULL,
    Phone TEXT NOT NULL,
    VIPStatus TEXT NOT NULL DEFAULT 'Regular',
    LastVisitDate TEXT,
    TotalVisits INTEGER NOT NULL DEFAULT 0,
    TotalSpent DECIMAL(18,2) NOT NULL DEFAULT 0,
    IsActive INTEGER NOT NULL DEFAULT 1,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    UNIQUE(TenantId, Email)
);

-- ClientProfiles table (depends on Clients)
CREATE TABLE IF NOT EXISTS ClientProfiles (
    ClientProfileId INTEGER PRIMARY KEY AUTOINCREMENT,
    ClientId INTEGER NOT NULL UNIQUE,
    TenantId INTEGER NOT NULL,
    DateOfBirth TEXT,
    Gender TEXT,
    Address TEXT,
    City TEXT,
    Country TEXT,
    EmergencyContactName TEXT,
    EmergencyContactPhone TEXT,
    MedicalConditions TEXT,
    Allergies TEXT,
    Medications TEXT,
    Preferences TEXT,
    Notes TEXT,
    ProfileImageUrl TEXT,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- ClientNotes table (depends on Clients)
CREATE TABLE IF NOT EXISTS ClientNotes (
    ClientNoteId INTEGER PRIMARY KEY AUTOINCREMENT,
    ClientId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    NoteType TEXT NOT NULL DEFAULT 'General',
    Note TEXT NOT NULL,
    IsPrivate INTEGER NOT NULL DEFAULT 0,
    AlertFlag INTEGER NOT NULL DEFAULT 0,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- ClientConsents table (depends on Clients)
CREATE TABLE IF NOT EXISTS ClientConsents (
    ClientConsentId INTEGER PRIMARY KEY AUTOINCREMENT,
    ClientId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    ConsentType TEXT NOT NULL,
    ConsentText TEXT NOT NULL,
    IsConsented INTEGER NOT NULL DEFAULT 0,
    ConsentDate TEXT,
    WithdrawnDate TEXT,
    SignatureUrl TEXT,
    IPAddress TEXT,
    UserAgent TEXT,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- PHASE 6: Package and Payment Tables
-- =============================================

-- Packages table (depends on Tenants)
CREATE TABLE IF NOT EXISTS Packages (
    PackageId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL,
    Name TEXT NOT NULL,
    Description TEXT,
    ServiceId INTEGER,
    TotalSessions INTEGER NOT NULL,
    PricePerSession DECIMAL(18,2) NOT NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    ValidityPeriod INTEGER NOT NULL,
    DiscountPercentage DECIMAL(5,2) NOT NULL DEFAULT 0,
    IsActive INTEGER NOT NULL DEFAULT 1,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId)
);

-- ClientPackages table (depends on Clients, Packages)
CREATE TABLE IF NOT EXISTS ClientPackages (
    ClientPackageId INTEGER PRIMARY KEY AUTOINCREMENT,
    ClientId INTEGER NOT NULL,
    PackageId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    PurchaseDate TEXT NOT NULL DEFAULT (datetime('now')),
    ExpiryDate TEXT NOT NULL,
    TotalSessions INTEGER NOT NULL,
    UsedSessions INTEGER NOT NULL DEFAULT 0,
    RemainingCredits INTEGER NOT NULL,
    AmountPaid DECIMAL(18,2) NOT NULL,
    IsActive INTEGER NOT NULL DEFAULT 1,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (PackageId) REFERENCES Packages(PackageId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- Bookings table (depends on Tenants, Clients, Services, Staff, Resources)
CREATE TABLE IF NOT EXISTS Bookings (
    BookingId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL,
    ClientId INTEGER NOT NULL,
    ServiceId INTEGER NOT NULL,
    StaffId INTEGER NOT NULL,
    ResourceId INTEGER,
    BookingDate TEXT NOT NULL,
    StartTime TEXT NOT NULL,
    EndTime TEXT NOT NULL,
    BookingStatus INTEGER NOT NULL,
    ServicePrice DECIMAL(18,2) NOT NULL,
    PaymentMethod INTEGER,
    PackageId INTEGER,
    Notes TEXT,
    ClientName TEXT NOT NULL,
    ClientEmail TEXT NOT NULL,
    ClientPhone TEXT NOT NULL,
    IsAdvancePayment INTEGER NOT NULL DEFAULT 0,
    AdvanceAmount DECIMAL(18,2),
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId),
    FOREIGN KEY (StaffId) REFERENCES Staff(StaffId),
    FOREIGN KEY (ResourceId) REFERENCES Resources(ResourceId)
);

-- Payments table (depends on Tenants, Clients, Bookings)
CREATE TABLE IF NOT EXISTS Payments (
    PaymentId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL,
    ClientId INTEGER NOT NULL,
    BookingId INTEGER,
    Amount DECIMAL(18,2) NOT NULL,
    PaymentMethod INTEGER NOT NULL,
    PaymentStatus INTEGER NOT NULL,
    PaymentDate TEXT NOT NULL DEFAULT (datetime('now')),
    Reference TEXT,
    Description TEXT,
    ProcessorResponse TEXT,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId)
);

-- PackageUsage table (depends on ClientPackages, Bookings)
CREATE TABLE IF NOT EXISTS PackageUsage (
    PackageUsageId INTEGER PRIMARY KEY AUTOINCREMENT,
    ClientPackageId INTEGER NOT NULL,
    BookingId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    UsageDate TEXT NOT NULL DEFAULT (datetime('now')),
    SessionsUsed INTEGER NOT NULL DEFAULT 1,
    Notes TEXT,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (ClientPackageId) REFERENCES ClientPackages(ClientPackageId),
    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- Refunds table (depends on Payments)
CREATE TABLE IF NOT EXISTS Refunds (
    RefundId INTEGER PRIMARY KEY AUTOINCREMENT,
    PaymentId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Reason TEXT NOT NULL,
    RefundDate TEXT NOT NULL DEFAULT (datetime('now')),
    RefundMethod TEXT NOT NULL,
    ProcessorResponse TEXT,
    IsProcessed INTEGER NOT NULL DEFAULT 0,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (PaymentId) REFERENCES Payments(PaymentId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- PHASE 7: Visit and History Tables
-- =============================================

-- Visits table (depends on Bookings, Clients, Services, Staff)
CREATE TABLE IF NOT EXISTS Visits (
    VisitId INTEGER PRIMARY KEY AUTOINCREMENT,
    BookingId INTEGER NOT NULL,
    ClientId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    VisitDate TEXT NOT NULL,
    CheckInTime TEXT,
    CheckOutTime TEXT,
    VisitStatus INTEGER NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    AmountPaid DECIMAL(18,2) NOT NULL DEFAULT 0,
    PaymentStatus INTEGER NOT NULL,
    Notes TEXT,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId),
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- VisitServices table (depends on Visits, Services, Staff)
CREATE TABLE IF NOT EXISTS VisitServices (
    VisitServiceId INTEGER PRIMARY KEY AUTOINCREMENT,
    VisitId INTEGER NOT NULL,
    ServiceId INTEGER NOT NULL,
    StaffId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    StartTime TEXT NOT NULL,
    EndTime TEXT NOT NULL,
    ServicePrice DECIMAL(18,2) NOT NULL,
    ServiceStatus INTEGER NOT NULL,
    Notes TEXT,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (VisitId) REFERENCES Visits(VisitId),
    FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId),
    FOREIGN KEY (StaffId) REFERENCES Staff(StaffId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- VisitNotes table (depends on Visits, Staff)
CREATE TABLE IF NOT EXISTS VisitNotes (
    VisitNoteId INTEGER PRIMARY KEY AUTOINCREMENT,
    VisitId INTEGER NOT NULL,
    StaffId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    NoteType TEXT NOT NULL DEFAULT 'General',
    Note TEXT NOT NULL,
    IsPrivate INTEGER NOT NULL DEFAULT 0,
    NoteDate TEXT NOT NULL DEFAULT (datetime('now')),
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (VisitId) REFERENCES Visits(VisitId),
    FOREIGN KEY (StaffId) REFERENCES Staff(StaffId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- AppointmentHistory table (depends on Bookings, Clients, Staff)
CREATE TABLE IF NOT EXISTS AppointmentHistory (
    AppointmentHistoryId INTEGER PRIMARY KEY AUTOINCREMENT,
    BookingId INTEGER NOT NULL,
    ClientId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    ActionType TEXT NOT NULL,
    ActionDate TEXT NOT NULL DEFAULT (datetime('now')),
    ActionBy TEXT NOT NULL,
    PreviousValues TEXT,
    NewValues TEXT,
    Notes TEXT,
    IPAddress TEXT,
    UserAgent TEXT,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId),
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- PHASE 8: Inventory Tables
-- =============================================

-- Suppliers table (depends on Tenants)
CREATE TABLE IF NOT EXISTS Suppliers (
    SupplierId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL,
    Name TEXT NOT NULL,
    ContactPerson TEXT,
    Email TEXT,
    Phone TEXT,
    Address TEXT,
    City TEXT,
    Country TEXT,
    PaymentTerms TEXT,
    Notes TEXT,
    IsActive INTEGER NOT NULL DEFAULT 1,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- Products table (depends on Tenants, Suppliers)
CREATE TABLE IF NOT EXISTS Products (
    ProductId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL,
    SupplierId INTEGER,
    Name TEXT NOT NULL,
    Description TEXT,
    SKU TEXT NOT NULL,
    Category TEXT NOT NULL,
    Brand TEXT,
    Unit TEXT NOT NULL DEFAULT 'pcs',
    CostPrice DECIMAL(18,2) NOT NULL,
    SellingPrice DECIMAL(18,2) NOT NULL,
    MinimumStock INTEGER NOT NULL DEFAULT 10,
    ImageUrl TEXT,
    IsActive INTEGER NOT NULL DEFAULT 1,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    FOREIGN KEY (SupplierId) REFERENCES Suppliers(SupplierId),
    UNIQUE(TenantId, SKU)
);

-- Inventory table (depends on Products)
CREATE TABLE IF NOT EXISTS Inventory (
    InventoryId INTEGER PRIMARY KEY AUTOINCREMENT,
    ProductId INTEGER NOT NULL UNIQUE,
    TenantId INTEGER NOT NULL,
    CurrentStock INTEGER NOT NULL DEFAULT 0,
    ReservedStock INTEGER NOT NULL DEFAULT 0,
    AvailableStock INTEGER NOT NULL DEFAULT 0,
    ReorderLevel INTEGER NOT NULL DEFAULT 10,
    MaxStock INTEGER,
    LastRestockDate TEXT,
    LastSaleDate TEXT,
    StockValue DECIMAL(18,2) NOT NULL DEFAULT 0,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- StockMovements table (depends on Products)
CREATE TABLE IF NOT EXISTS StockMovements (
    StockMovementId INTEGER PRIMARY KEY AUTOINCREMENT,
    ProductId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    MovementType TEXT NOT NULL,
    Quantity INTEGER NOT NULL,
    PreviousStock INTEGER NOT NULL,
    NewStock INTEGER NOT NULL,
    UnitCost DECIMAL(18,2),
    TotalCost DECIMAL(18,2),
    Reason TEXT,
    Reference TEXT,
    MovementDate TEXT NOT NULL DEFAULT (datetime('now')),
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- PHASE 9: Sales Tables
-- =============================================

-- QuickSales table (depends on Tenants, Staff)
CREATE TABLE IF NOT EXISTS QuickSales (
    QuickSaleId INTEGER PRIMARY KEY AUTOINCREMENT,
    TenantId INTEGER NOT NULL,
    StaffId INTEGER NOT NULL,
    ClientId INTEGER,
    SaleDate TEXT NOT NULL DEFAULT (datetime('now')),
    TotalAmount DECIMAL(18,2) NOT NULL,
    PaymentMethod INTEGER NOT NULL,
    PaymentStatus INTEGER NOT NULL,
    Notes TEXT,
    Receipt TEXT NOT NULL,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    FOREIGN KEY (StaffId) REFERENCES Staff(StaffId),
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId)
);

-- QuickSaleItems table (depends on QuickSales, Products)
CREATE TABLE IF NOT EXISTS QuickSaleItems (
    QuickSaleItemId INTEGER PRIMARY KEY AUTOINCREMENT,
    QuickSaleId INTEGER NOT NULL,
    ProductId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    Quantity INTEGER NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    Discount DECIMAL(18,2) NOT NULL DEFAULT 0,
    Notes TEXT,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    FOREIGN KEY (QuickSaleId) REFERENCES QuickSales(QuickSaleId),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- Create Indexes for Performance
-- =============================================

-- Identity indexes
CREATE INDEX IF NOT EXISTS idx_tenants_domain ON Tenants(Domain);
CREATE INDEX IF NOT EXISTS idx_tenants_isactive ON Tenants(IsActive);
CREATE INDEX IF NOT EXISTS idx_users_tenant ON Users(TenantId);
CREATE INDEX IF NOT EXISTS idx_users_email ON Users(Email);
CREATE INDEX IF NOT EXISTS idx_users_role ON Users(Role);
CREATE INDEX IF NOT EXISTS idx_userprofiles_tenant ON UserProfiles(TenantId);
CREATE INDEX IF NOT EXISTS idx_usersessions_tenant ON UserSessions(TenantId);
CREATE INDEX IF NOT EXISTS idx_usersessions_token ON UserSessions(SessionToken);
CREATE INDEX IF NOT EXISTS idx_userroles_tenant ON UserRoles(TenantId);

-- Business indexes
CREATE INDEX IF NOT EXISTS idx_businesssettings_tenant ON BusinessSettings(TenantId);
CREATE INDEX IF NOT EXISTS idx_servicecategories_tenant ON ServiceCategories(TenantId);
CREATE INDEX IF NOT EXISTS idx_paymentmethods_tenant ON PaymentMethods(TenantId);
CREATE INDEX IF NOT EXISTS idx_notificationtemplates_tenant ON NotificationTemplates(TenantId);

-- Service indexes
CREATE INDEX IF NOT EXISTS idx_services_tenant ON Services(TenantId);
CREATE INDEX IF NOT EXISTS idx_services_category ON Services(ServiceCategoryId);
CREATE INDEX IF NOT EXISTS idx_resources_tenant ON Resources(TenantId);
CREATE INDEX IF NOT EXISTS idx_serviceresources_tenant ON ServiceResources(TenantId);
CREATE INDEX IF NOT EXISTS idx_resourceavailability_tenant ON ResourceAvailability(TenantId);

-- Staff indexes
CREATE INDEX IF NOT EXISTS idx_staff_tenant ON Staff(TenantId);
CREATE INDEX IF NOT EXISTS idx_staffavailability_tenant ON StaffAvailability(TenantId);
CREATE INDEX IF NOT EXISTS idx_staffservices_tenant ON StaffServices(TenantId);

-- Client indexes
CREATE INDEX IF NOT EXISTS idx_clients_tenant ON Clients(TenantId);
CREATE INDEX IF NOT EXISTS idx_clients_email ON Clients(Email);
CREATE INDEX IF NOT EXISTS idx_clientprofiles_tenant ON ClientProfiles(TenantId);
CREATE INDEX IF NOT EXISTS idx_clientnotes_tenant ON ClientNotes(TenantId);
CREATE INDEX IF NOT EXISTS idx_clientconsents_tenant ON ClientConsents(TenantId);

-- Package and Payment indexes
CREATE INDEX IF NOT EXISTS idx_packages_tenant ON Packages(TenantId);
CREATE INDEX IF NOT EXISTS idx_clientpackages_tenant ON ClientPackages(TenantId);
CREATE INDEX IF NOT EXISTS idx_bookings_tenant ON Bookings(TenantId);
CREATE INDEX IF NOT EXISTS idx_bookings_date ON Bookings(BookingDate);
CREATE INDEX IF NOT EXISTS idx_payments_tenant ON Payments(TenantId);
CREATE INDEX IF NOT EXISTS idx_packageusage_tenant ON PackageUsage(TenantId);
CREATE INDEX IF NOT EXISTS idx_refunds_tenant ON Refunds(TenantId);

-- Visit indexes
CREATE INDEX IF NOT EXISTS idx_visits_tenant ON Visits(TenantId);
CREATE INDEX IF NOT EXISTS idx_visitservices_tenant ON VisitServices(TenantId);
CREATE INDEX IF NOT EXISTS idx_visitnotes_tenant ON VisitNotes(TenantId);
CREATE INDEX IF NOT EXISTS idx_appointmenthistory_tenant ON AppointmentHistory(TenantId);

-- Inventory indexes
CREATE INDEX IF NOT EXISTS idx_suppliers_tenant ON Suppliers(TenantId);
CREATE INDEX IF NOT EXISTS idx_products_tenant ON Products(TenantId);
CREATE INDEX IF NOT EXISTS idx_products_sku ON Products(SKU);
CREATE INDEX IF NOT EXISTS idx_inventory_tenant ON Inventory(TenantId);
CREATE INDEX IF NOT EXISTS idx_stockmovements_tenant ON StockMovements(TenantId);

-- Sales indexes
CREATE INDEX IF NOT EXISTS idx_quicksales_tenant ON QuickSales(TenantId);
CREATE INDEX IF NOT EXISTS idx_quicksaleitems_tenant ON QuickSaleItems(TenantId);
";
        }
    }
}