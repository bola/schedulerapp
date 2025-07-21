-- WellnessSpa SQLite Database Schema
-- This script creates the essential tables for the tenant onboarding test

-- Enable foreign keys in SQLite
PRAGMA foreign_keys = ON;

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
    
    -- Standard audit fields
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL
);

-- Users table with ALL the required columns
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
    
    -- Standard audit fields
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    UNIQUE(TenantId, Email)
);

-- UserProfiles table
CREATE TABLE IF NOT EXISTS UserProfiles (
    UserProfileId INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    TenantId INTEGER NOT NULL,
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    Phone TEXT,
    Address TEXT,
    City TEXT,
    State TEXT,
    Country TEXT,
    PostalCode TEXT,
    DateOfBirth TEXT,
    Gender TEXT,
    ProfilePictureUrl TEXT,
    Bio TEXT,
    Preferences TEXT DEFAULT '{}',
    
    -- Standard audit fields
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedOn TEXT NOT NULL DEFAULT (datetime('now')),
    CreatedBy TEXT NOT NULL,
    ModifiedOn TEXT NOT NULL DEFAULT (datetime('now')),
    ModifiedBy TEXT NOT NULL,
    
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
    UNIQUE(UserId, TenantId)
);

-- Create indexes for performance
CREATE INDEX IF NOT EXISTS idx_users_tenant ON Users(TenantId);
CREATE INDEX IF NOT EXISTS idx_users_email ON Users(Email);
CREATE INDEX IF NOT EXISTS idx_users_role ON Users(Role);
CREATE INDEX IF NOT EXISTS idx_userprofiles_tenant ON UserProfiles(TenantId);
CREATE INDEX IF NOT EXISTS idx_userprofiles_user ON UserProfiles(UserId);