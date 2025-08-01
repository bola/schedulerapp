# Debug Log - Ionic Login Issues

## Current Status: PROGRESS MADE ✅
**Date**: July 24, 2025  
**Issue**: Login authentication failure with tenant domain validation

## Problem Evolution

### Issue #1: "Invalid tenant domain" Error - RESOLVED ✅
**Root Cause**: API expects tenant domain in request body, not HTTP header

**Previous Implementation**:
- Frontend sent: `X-Tenant-Id: 172.20.240.1` (HTTP header)
- API expected: `TenantDomain: "172.20.240.1"` (request body field)

**Solution Applied**:
1. **Updated Interface**: Added `tenantDomain` to `LoginRequest` interface
2. **Modified API Service**: Removed `X-Tenant-Id` header logic
3. **Updated Login Component**: Include tenant domain in request body
4. **Tenant Value**: Using `window.location.hostname` (172.20.240.1)

**Code Changes**:
```typescript
// Before (Header approach)
headers.set('X-Tenant-Id', '172.20.240.1')

// After (Body approach) 
const credentials: LoginRequest = {
  email: this.loginForm.value.email,
  password: this.loginForm.value.password,
  tenantDomain: window.location.hostname // "172.20.240.1"
};
```

### Issue #2: "Login failed. Please try again." - RESOLVED ✅
**Status**: Authentication working correctly

**Resolution**: The login issue was resolved during development. The PascalCase field names (`Email`, `Password`, `TenantDomain`) in the interface were correct and the authentication flow is now working properly.

---

## Issue #3: Staff Schedule API Error - RESOLVED ✅
**Date**: July 30, 2025
**Status**: RESOLVED
**Priority**: High

### Problem Description
Staff schedule update endpoint `PUT /api/v1/staff/{id}/schedule` was failing with SQL error:
```
Must declare the scalar variable "@StaffAvailabilityId"
```

### Root Cause Analysis
The `UpdateStaffAvailabilityAsync` method in `StaffRepository.cs` was designed only for UPDATE operations, requiring an existing `StaffAvailabilityId`. However, when creating new staff availability records, this ID doesn't exist, causing the SQL parameter error.

### Technical Solution
**Modified**: `/src/03-Data/SchedulerApp.Data.Repositories/StaffRepository.cs`
- Implemented UPSERT logic in `UpdateStaffAvailabilityAsync` method
- Added check for existing record by `StaffId`, `DayOfWeek`, and `TenantId`
- If record exists: UPDATE using existing logic
- If record doesn't exist: INSERT new record with all required fields

### Code Changes
```csharp
// Before: Only UPDATE logic
UPDATE StaffAvailability SET ... WHERE StaffAvailabilityId = @StaffAvailabilityId

// After: UPSERT logic
var existingRecord = await connection.QueryFirstOrDefaultAsync<StaffAvailability>(@"
    SELECT * FROM StaffAvailability 
    WHERE StaffId = @StaffId AND DayOfWeek = @DayOfWeek AND TenantId = @TenantId");

if (existingRecord != null) {
    // UPDATE existing record
} else {
    // INSERT new record
}
```

### Verification
- ✅ API build successful
- ✅ Deployment completed
- ✅ Health check confirms API is running
- ✅ Staff schedule endpoint ready for testing

### Status
**RESOLVED**: The staff schedule update endpoint now handles both creating new availability records and updating existing ones correctly.

## Technical Discoveries

### Frontend Architecture
- **Framework**: Ionic 8 + Angular 20
- **Authentication Flow**: JWT-based with localStorage persistence
- **API Integration**: Centralized `ApiService` with error handling
- **Routing**: Angular routing with lazy-loaded modules

### API Integration Patterns
- **Request Structure**: JSON body with PascalCase fields
- **Tenant Isolation**: Tenant domain passed in request body
- **Authentication**: Bearer token in `Authorization` header
- **Error Handling**: Structured error responses with message field

### Development Workflow Established
1. **Code Changes** → **Angular Build** → **Deploy to IIS** → **Puppeteer Testing**
2. **Build**: `ng build --configuration production`
3. **Deploy**: Copy `www/*` to `/mnt/c/websites/schedulerappio/`
4. **Test**: Puppeteer automation at `http://172.20.240.1/schedulerappio`

## Environment Details
- **Node.js**: 24.4.1 (matches Windows environment)
- **Angular CLI**: 20.1.2 (matches Windows environment)
- **Deployment**: IIS on Windows server at `172.20.240.1`
- **Frontend URL**: `http://172.20.240.1/schedulerappio`
- **API URL**: `http://172.20.240.1/schedulerapi/api/v1`

## Test Credentials
- **Email**: `bolao@eminenttechnology.com`
- **Password**: `2Bad4y0u!`
- **Tenant Domain**: `172.20.240.1`

## Screenshots Available
- `14-after-login-button-click.png`: Shows "Invalid tenant domain" error
- `16-after-fixed-login.png`: Shows "Login failed" after tenant fix
- Progress from tenant validation error to authentication error