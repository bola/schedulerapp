-- WellnessSpa SQL Server Database Schema - Complete 36 Tables
-- Converted from SQLite to SQL Server

-- =============================================
-- PHASE 1: Identity Tables (No Dependencies)
-- =============================================

-- Tenants table
CREATE TABLE Tenants (
    TenantId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(255) NOT NULL,
    Domain NVARCHAR(255) NOT NULL UNIQUE,
    [Plan] NVARCHAR(50) NOT NULL DEFAULT 'Basic',
    ContactEmail NVARCHAR(255) NOT NULL UNIQUE,
    ContactPhone NVARCHAR(50),
    TimeZone NVARCHAR(50) NOT NULL DEFAULT 'UTC',
    Currency NVARCHAR(10) NOT NULL DEFAULT 'NGN',
    LogoUrl NVARCHAR(500),
    Settings NVARCHAR(MAX) NOT NULL DEFAULT '{}',
    SubscriptionExpiryDate DATETIME2,
    IsActive BIT NOT NULL DEFAULT 1,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL
);

-- Users table (depends on Tenants)
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    Email NVARCHAR(255) NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Salt NVARCHAR(255) NOT NULL,
    Role INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    EmailConfirmed BIT NOT NULL DEFAULT 0,
    LastLoginDate DATETIME2,
    RefreshToken NVARCHAR(MAX),
    RefreshTokenExpiryTime DATETIME2,
    PasswordResetToken NVARCHAR(MAX),
    PasswordResetExpiry DATETIME2,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    UNIQUE(TenantId, Email)
);

-- UserProfiles table (depends on Users)
CREATE TABLE UserProfiles (
    UserProfileId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    TenantId INT NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(50),
    Address NVARCHAR(500),
    City NVARCHAR(100),
    Country NVARCHAR(100),
    ProfileImageUrl NVARCHAR(500),
    Bio NVARCHAR(MAX),
    DateOfBirth DATETIME2,
    Gender NVARCHAR(20),
    PreferredLanguage NVARCHAR(10) NOT NULL DEFAULT 'en',
    TimeZone NVARCHAR(50) NOT NULL DEFAULT 'UTC',
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    UNIQUE(UserId)
);

-- UserSessions table (depends on Users)
CREATE TABLE UserSessions (
    UserSessionId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    TenantId INT NOT NULL,
    SessionToken NVARCHAR(255) NOT NULL UNIQUE,
    IpAddress NVARCHAR(50),
    UserAgent NVARCHAR(500),
    LoginTime DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    LastActivityTime DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    LogoutTime DATETIME2,
    IsActive BIT NOT NULL DEFAULT 1,
    ExpiryTime DATETIME2 NOT NULL,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- UserRoles table (depends on Users)
CREATE TABLE UserRoles (
    UserRoleId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    TenantId INT NOT NULL,
    RoleName NVARCHAR(100) NOT NULL,
    RoleDescription NVARCHAR(500),
    Permissions NVARCHAR(MAX) NOT NULL DEFAULT '{}',
    IsActive BIT NOT NULL DEFAULT 1,
    AssignedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    RevokedDate DATETIME2,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- PHASE 2: Business Configuration Tables
-- =============================================

-- BusinessSettings table (depends on Tenants)
CREATE TABLE BusinessSettings (
    BusinessSettingId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL UNIQUE,
    BusinessName NVARCHAR(255) NOT NULL,
    BusinessDescription NVARCHAR(MAX),
    BusinessType NVARCHAR(50) NOT NULL DEFAULT 'Spa',
    Address NVARCHAR(500),
    City NVARCHAR(100),
    Country NVARCHAR(100),
    Phone NVARCHAR(50),
    Email NVARCHAR(255),
    Website NVARCHAR(255),
    LogoUrl NVARCHAR(500),
    WorkingHours NVARCHAR(MAX) NOT NULL DEFAULT '{}',
    BookingSettings NVARCHAR(MAX) NOT NULL DEFAULT '{}',
    PaymentSettings NVARCHAR(MAX) NOT NULL DEFAULT '{}',
    NotificationSettings NVARCHAR(MAX) NOT NULL DEFAULT '{}',
    Currency NVARCHAR(10) NOT NULL DEFAULT 'NGN',
    TimeZone NVARCHAR(50) NOT NULL DEFAULT 'UTC',
    Language NVARCHAR(10) NOT NULL DEFAULT 'en',
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- ServiceCategories table (depends on Tenants)
CREATE TABLE ServiceCategories (
    ServiceCategoryId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    Name NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX),
    DisplayOrder INT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- PaymentMethods table (depends on Tenants)
CREATE TABLE PaymentMethods (
    PaymentMethodId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    Name NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX),
    MethodType NVARCHAR(50) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    ProcessingFee DECIMAL(5,2) NOT NULL DEFAULT 0,
    Configuration NVARCHAR(MAX) NOT NULL DEFAULT '{}',
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- NotificationTemplates table (depends on Tenants)
CREATE TABLE NotificationTemplates (
    NotificationTemplateId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    Name NVARCHAR(255) NOT NULL,
    Type NVARCHAR(50) NOT NULL,
    Subject NVARCHAR(500),
    Template NVARCHAR(MAX) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    Language NVARCHAR(10) NOT NULL DEFAULT 'en',
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================  
-- PHASE 3: Service and Resource Tables
-- =============================================

-- Services table (depends on Tenants, ServiceCategories)
CREATE TABLE Services (
    ServiceId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    ServiceCategoryId INT,
    Name NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX),
    Duration INT NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    ImageUrl NVARCHAR(500),
    IsActive BIT NOT NULL DEFAULT 1,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    FOREIGN KEY (ServiceCategoryId) REFERENCES ServiceCategories(ServiceCategoryId)
);

-- Resources table (depends on Tenants)
CREATE TABLE Resources (
    ResourceId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    Name NVARCHAR(255) NOT NULL,
    ResourceType NVARCHAR(50) NOT NULL,
    Description NVARCHAR(MAX),
    Capacity INT NOT NULL DEFAULT 1,
    IsActive BIT NOT NULL DEFAULT 1,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- ServiceResources table (depends on Services, Resources)
CREATE TABLE ServiceResources (
    ServiceResourceId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceId INT NOT NULL,
    ResourceId INT NOT NULL,
    TenantId INT NOT NULL,
    IsRequired BIT NOT NULL DEFAULT 0,
    SetupTime INT NOT NULL DEFAULT 0,
    CleanupTime INT NOT NULL DEFAULT 0,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId),
    FOREIGN KEY (ResourceId) REFERENCES Resources(ResourceId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    UNIQUE(ServiceId, ResourceId)
);

-- ResourceAvailability table (depends on Resources)
CREATE TABLE ResourceAvailability (
    ResourceAvailabilityId INT IDENTITY(1,1) PRIMARY KEY,
    ResourceId INT NOT NULL,
    TenantId INT NOT NULL,
    DayOfWeek INT NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    IsAvailable BIT NOT NULL DEFAULT 1,
    EffectiveDate DATETIME2 NOT NULL,
    ExpiryDate DATETIME2,
    Notes NVARCHAR(MAX),
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (ResourceId) REFERENCES Resources(ResourceId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- PHASE 4: Staff Tables
-- =============================================

-- Staff table (depends on Tenants, Users)
CREATE TABLE Staff (
    StaffId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    UserId INT,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL,
    Phone NVARCHAR(50),
    Position NVARCHAR(100),
    Bio NVARCHAR(MAX),
    ImageUrl NVARCHAR(500),
    HireDate DATETIME2,
    IsActive BIT NOT NULL DEFAULT 1,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- StaffAvailability table (depends on Staff)
CREATE TABLE StaffAvailability (
    StaffAvailabilityId INT IDENTITY(1,1) PRIMARY KEY,
    StaffId INT NOT NULL,
    TenantId INT NOT NULL,
    DayOfWeek INT NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    IsAvailable BIT NOT NULL DEFAULT 1,
    BreakStartTime TIME,
    BreakEndTime TIME,
    EffectiveDate DATETIME2 NOT NULL,
    ExpiryDate DATETIME2,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (StaffId) REFERENCES Staff(StaffId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- StaffServices table (depends on Staff, Services)
CREATE TABLE StaffServices (
    StaffServiceId INT IDENTITY(1,1) PRIMARY KEY,
    StaffId INT NOT NULL,
    ServiceId INT NOT NULL,
    TenantId INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    AssignedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    RemovedDate DATETIME2,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (StaffId) REFERENCES Staff(StaffId),
    FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    UNIQUE(StaffId, ServiceId)
);

-- =============================================
-- PHASE 5: Client Tables
-- =============================================

-- Clients table (depends on Tenants)
CREATE TABLE Clients (
    ClientId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL,
    Phone NVARCHAR(50) NOT NULL,
    VIPStatus NVARCHAR(20) NOT NULL DEFAULT 'Regular',
    LastVisitDate DATETIME2,
    TotalVisits INT NOT NULL DEFAULT 0,
    TotalSpent DECIMAL(18,2) NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    UNIQUE(TenantId, Email)
);

-- ClientProfiles table (depends on Clients)
CREATE TABLE ClientProfiles (
    ClientProfileId INT IDENTITY(1,1) PRIMARY KEY,
    ClientId INT NOT NULL UNIQUE,
    TenantId INT NOT NULL,
    DateOfBirth DATETIME2,
    Gender NVARCHAR(20),
    Address NVARCHAR(500),
    City NVARCHAR(100),
    Country NVARCHAR(100),
    EmergencyContactName NVARCHAR(255),
    EmergencyContactPhone NVARCHAR(50),
    MedicalConditions NVARCHAR(MAX),
    Allergies NVARCHAR(MAX),
    Medications NVARCHAR(MAX),
    Preferences NVARCHAR(MAX),
    Notes NVARCHAR(MAX),
    ProfileImageUrl NVARCHAR(500),
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- ClientNotes table (depends on Clients)
CREATE TABLE ClientNotes (
    ClientNoteId INT IDENTITY(1,1) PRIMARY KEY,
    ClientId INT NOT NULL,
    TenantId INT NOT NULL,
    NoteType NVARCHAR(50) NOT NULL DEFAULT 'General',
    Note NVARCHAR(MAX) NOT NULL,
    IsPrivate BIT NOT NULL DEFAULT 0,
    AlertFlag BIT NOT NULL DEFAULT 0,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- ClientConsents table (depends on Clients)
CREATE TABLE ClientConsents (
    ClientConsentId INT IDENTITY(1,1) PRIMARY KEY,
    ClientId INT NOT NULL,
    TenantId INT NOT NULL,
    ConsentType NVARCHAR(50) NOT NULL,
    ConsentText NVARCHAR(MAX) NOT NULL,
    IsConsented BIT NOT NULL DEFAULT 0,
    ConsentDate DATETIME2,
    WithdrawnDate DATETIME2,
    SignatureUrl NVARCHAR(500),
    IPAddress NVARCHAR(50),
    UserAgent NVARCHAR(500),
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- PHASE 6: Package and Payment Tables  
-- =============================================

-- Packages table (depends on Tenants)
CREATE TABLE Packages (
    PackageId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    Name NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX),
    ServiceId INT,
    TotalSessions INT NOT NULL,
    PricePerSession DECIMAL(18,2) NOT NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    ValidityPeriod INT NOT NULL,
    DiscountPercentage DECIMAL(5,2) NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId)
);

-- ClientPackages table (depends on Clients, Packages)
CREATE TABLE ClientPackages (
    ClientPackageId INT IDENTITY(1,1) PRIMARY KEY,
    ClientId INT NOT NULL,
    PackageId INT NOT NULL,
    TenantId INT NOT NULL,
    PurchaseDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ExpiryDate DATETIME2 NOT NULL,
    TotalSessions INT NOT NULL,
    UsedSessions INT NOT NULL DEFAULT 0,
    RemainingCredits INT NOT NULL,
    AmountPaid DECIMAL(18,2) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (PackageId) REFERENCES Packages(PackageId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- Bookings table (depends on Tenants, Clients, Services, Staff, Resources)
CREATE TABLE Bookings (
    BookingId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    ClientId INT NOT NULL,
    ServiceId INT NOT NULL,
    StaffId INT NOT NULL,
    ResourceId INT,
    BookingDate DATETIME2 NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    BookingStatus INT NOT NULL,
    ServicePrice DECIMAL(18,2) NOT NULL,
    PaymentMethod INT,
    PackageId INT,
    Notes NVARCHAR(MAX),
    ClientName NVARCHAR(255) NOT NULL,
    ClientEmail NVARCHAR(255) NOT NULL,
    ClientPhone NVARCHAR(50) NOT NULL,
    IsAdvancePayment BIT NOT NULL DEFAULT 0,
    AdvanceAmount DECIMAL(18,2),
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId),
    FOREIGN KEY (StaffId) REFERENCES Staff(StaffId),
    FOREIGN KEY (ResourceId) REFERENCES Resources(ResourceId)
);

-- Payments table (depends on Tenants, Clients, Bookings)
CREATE TABLE Payments (
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    ClientId INT NOT NULL,
    BookingId INT,
    Amount DECIMAL(18,2) NOT NULL,
    PaymentMethod INT NOT NULL,
    PaymentStatus INT NOT NULL,
    PaymentDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    Reference NVARCHAR(255),
    Description NVARCHAR(MAX),
    ProcessorResponse NVARCHAR(MAX),
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId)
);

-- PackageUsage table (depends on ClientPackages, Bookings)
CREATE TABLE PackageUsage (
    PackageUsageId INT IDENTITY(1,1) PRIMARY KEY,
    ClientPackageId INT NOT NULL,
    BookingId INT NOT NULL,
    TenantId INT NOT NULL,
    UsageDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    SessionsUsed INT NOT NULL DEFAULT 1,
    Notes NVARCHAR(MAX),
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (ClientPackageId) REFERENCES ClientPackages(ClientPackageId),
    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- Refunds table (depends on Payments)
CREATE TABLE Refunds (
    RefundId INT IDENTITY(1,1) PRIMARY KEY,
    PaymentId INT NOT NULL,
    TenantId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Reason NVARCHAR(MAX) NOT NULL,
    RefundDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    RefundMethod NVARCHAR(50) NOT NULL,
    ProcessorResponse NVARCHAR(MAX),
    IsProcessed BIT NOT NULL DEFAULT 0,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (PaymentId) REFERENCES Payments(PaymentId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- PHASE 7: Visit and History Tables
-- =============================================

-- Visits table (depends on Bookings, Clients)
CREATE TABLE Visits (
    VisitId INT IDENTITY(1,1) PRIMARY KEY,
    BookingId INT NOT NULL,
    ClientId INT NOT NULL,
    TenantId INT NOT NULL,
    VisitDate DATETIME2 NOT NULL,
    CheckInTime DATETIME2,
    CheckOutTime DATETIME2,
    VisitStatus INT NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    AmountPaid DECIMAL(18,2) NOT NULL DEFAULT 0,
    PaymentStatus INT NOT NULL,
    Notes NVARCHAR(MAX),
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId),
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- VisitServices table (depends on Visits, Services, Staff)
CREATE TABLE VisitServices (
    VisitServiceId INT IDENTITY(1,1) PRIMARY KEY,
    VisitId INT NOT NULL,
    ServiceId INT NOT NULL,
    StaffId INT NOT NULL,
    TenantId INT NOT NULL,
    StartTime DATETIME2 NOT NULL,
    EndTime DATETIME2 NOT NULL,
    ServicePrice DECIMAL(18,2) NOT NULL,
    ServiceStatus INT NOT NULL,
    Notes NVARCHAR(MAX),
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (VisitId) REFERENCES Visits(VisitId),
    FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId),
    FOREIGN KEY (StaffId) REFERENCES Staff(StaffId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- VisitNotes table (depends on Visits, Staff)
CREATE TABLE VisitNotes (
    VisitNoteId INT IDENTITY(1,1) PRIMARY KEY,
    VisitId INT NOT NULL,
    StaffId INT NOT NULL,
    TenantId INT NOT NULL,
    NoteType NVARCHAR(50) NOT NULL DEFAULT 'General',
    Note NVARCHAR(MAX) NOT NULL,
    IsPrivate BIT NOT NULL DEFAULT 0,
    NoteDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (VisitId) REFERENCES Visits(VisitId),
    FOREIGN KEY (StaffId) REFERENCES Staff(StaffId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- AppointmentHistory table (depends on Bookings, Clients)
CREATE TABLE AppointmentHistory (
    AppointmentHistoryId INT IDENTITY(1,1) PRIMARY KEY,
    BookingId INT NOT NULL,
    ClientId INT NOT NULL,
    TenantId INT NOT NULL,
    ActionType NVARCHAR(50) NOT NULL,
    ActionDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ActionBy NVARCHAR(255) NOT NULL,
    PreviousValues NVARCHAR(MAX),
    NewValues NVARCHAR(MAX),
    Notes NVARCHAR(MAX),
    IPAddress NVARCHAR(50),
    UserAgent NVARCHAR(500),
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId),
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- PHASE 8: Inventory Tables
-- =============================================

-- Suppliers table (depends on Tenants)
CREATE TABLE Suppliers (
    SupplierId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    Name NVARCHAR(255) NOT NULL,
    ContactPerson NVARCHAR(255),
    Email NVARCHAR(255),
    Phone NVARCHAR(50),
    Address NVARCHAR(500),
    City NVARCHAR(100),
    Country NVARCHAR(100),
    PaymentTerms NVARCHAR(MAX),
    Notes NVARCHAR(MAX),
    IsActive BIT NOT NULL DEFAULT 1,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- Products table (depends on Tenants, Suppliers)
CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    SupplierId INT,
    Name NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX),
    SKU NVARCHAR(100) NOT NULL,
    Category NVARCHAR(100) NOT NULL,
    Brand NVARCHAR(100),
    Unit NVARCHAR(20) NOT NULL DEFAULT 'pcs',
    CostPrice DECIMAL(18,2) NOT NULL,
    SellingPrice DECIMAL(18,2) NOT NULL,
    MinimumStock INT NOT NULL DEFAULT 10,
    ImageUrl NVARCHAR(500),
    IsActive BIT NOT NULL DEFAULT 1,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    FOREIGN KEY (SupplierId) REFERENCES Suppliers(SupplierId),
    UNIQUE(TenantId, SKU)
);

-- Inventory table (depends on Products)
CREATE TABLE Inventory (
    InventoryId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL UNIQUE,
    TenantId INT NOT NULL,
    CurrentStock INT NOT NULL DEFAULT 0,
    ReservedStock INT NOT NULL DEFAULT 0,
    AvailableStock INT NOT NULL DEFAULT 0,
    ReorderLevel INT NOT NULL DEFAULT 10,
    MaxStock INT,
    LastRestockDate DATETIME2,
    LastSaleDate DATETIME2,
    StockValue DECIMAL(18,2) NOT NULL DEFAULT 0,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- StockMovements table (depends on Products)
CREATE TABLE StockMovements (
    StockMovementId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL,
    TenantId INT NOT NULL,
    MovementType NVARCHAR(50) NOT NULL,
    Quantity INT NOT NULL,
    PreviousStock INT NOT NULL,
    NewStock INT NOT NULL,
    UnitCost DECIMAL(18,2),
    TotalCost DECIMAL(18,2),
    Reason NVARCHAR(MAX),
    Reference NVARCHAR(255),
    MovementDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- PHASE 9: Sales Tables
-- =============================================

-- QuickSales table (depends on Tenants, Staff)
CREATE TABLE QuickSales (
    QuickSaleId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    StaffId INT NOT NULL,
    ClientId INT,
    SaleDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    TotalAmount DECIMAL(18,2) NOT NULL,
    PaymentMethod INT NOT NULL,
    PaymentStatus INT NOT NULL,
    Notes NVARCHAR(MAX),
    Receipt NVARCHAR(MAX) NOT NULL,
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    FOREIGN KEY (StaffId) REFERENCES Staff(StaffId),
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId)
);

-- QuickSaleItems table (depends on QuickSales, Products)
CREATE TABLE QuickSaleItems (
    QuickSaleItemId INT IDENTITY(1,1) PRIMARY KEY,
    QuickSaleId INT NOT NULL,
    ProductId INT NOT NULL,
    TenantId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    Discount DECIMAL(18,2) NOT NULL DEFAULT 0,
    Notes NVARCHAR(MAX),
    Status INT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(255) NOT NULL,
    FOREIGN KEY (QuickSaleId) REFERENCES QuickSales(QuickSaleId),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

-- =============================================
-- Create Indexes for Performance
-- =============================================

-- Identity indexes
CREATE INDEX idx_tenants_domain ON Tenants(Domain);
CREATE INDEX idx_tenants_isactive ON Tenants(IsActive);
CREATE INDEX idx_users_tenant ON Users(TenantId);
CREATE INDEX idx_users_email ON Users(Email);
CREATE INDEX idx_users_role ON Users(Role);
CREATE INDEX idx_userprofiles_tenant ON UserProfiles(TenantId);
CREATE INDEX idx_usersessions_tenant ON UserSessions(TenantId);
CREATE INDEX idx_usersessions_token ON UserSessions(SessionToken);
CREATE INDEX idx_userroles_tenant ON UserRoles(TenantId);

-- Business indexes
CREATE INDEX idx_businesssettings_tenant ON BusinessSettings(TenantId);
CREATE INDEX idx_servicecategories_tenant ON ServiceCategories(TenantId);
CREATE INDEX idx_paymentmethods_tenant ON PaymentMethods(TenantId);
CREATE INDEX idx_notificationtemplates_tenant ON NotificationTemplates(TenantId);

-- Service indexes
CREATE INDEX idx_services_tenant ON Services(TenantId);
CREATE INDEX idx_services_category ON Services(ServiceCategoryId);
CREATE INDEX idx_resources_tenant ON Resources(TenantId);
CREATE INDEX idx_serviceresources_tenant ON ServiceResources(TenantId);
CREATE INDEX idx_resourceavailability_tenant ON ResourceAvailability(TenantId);

-- Staff indexes
CREATE INDEX idx_staff_tenant ON Staff(TenantId);
CREATE INDEX idx_staffavailability_tenant ON StaffAvailability(TenantId);
CREATE INDEX idx_staffservices_tenant ON StaffServices(TenantId);

-- Client indexes
CREATE INDEX idx_clients_tenant ON Clients(TenantId);
CREATE INDEX idx_clients_email ON Clients(Email);
CREATE INDEX idx_clientprofiles_tenant ON ClientProfiles(TenantId);
CREATE INDEX idx_clientnotes_tenant ON ClientNotes(TenantId);
CREATE INDEX idx_clientconsents_tenant ON ClientConsents(TenantId);

-- Package and Payment indexes
CREATE INDEX idx_packages_tenant ON Packages(TenantId);
CREATE INDEX idx_clientpackages_tenant ON ClientPackages(TenantId);
CREATE INDEX idx_bookings_tenant ON Bookings(TenantId);
CREATE INDEX idx_bookings_date ON Bookings(BookingDate);
CREATE INDEX idx_payments_tenant ON Payments(TenantId);
CREATE INDEX idx_packageusage_tenant ON PackageUsage(TenantId);
CREATE INDEX idx_refunds_tenant ON Refunds(TenantId);

-- Visit indexes
CREATE INDEX idx_visits_tenant ON Visits(TenantId);
CREATE INDEX idx_visitservices_tenant ON VisitServices(TenantId);
CREATE INDEX idx_visitnotes_tenant ON VisitNotes(TenantId);
CREATE INDEX idx_appointmenthistory_tenant ON AppointmentHistory(TenantId);

-- Inventory indexes
CREATE INDEX idx_suppliers_tenant ON Suppliers(TenantId);
CREATE INDEX idx_products_tenant ON Products(TenantId);
CREATE INDEX idx_products_sku ON Products(SKU);
CREATE INDEX idx_inventory_tenant ON Inventory(TenantId);
CREATE INDEX idx_stockmovements_tenant ON StockMovements(TenantId);

-- Sales indexes
CREATE INDEX idx_quicksales_tenant ON QuickSales(TenantId);
CREATE INDEX idx_quicksaleitems_tenant ON QuickSaleItems(TenantId);