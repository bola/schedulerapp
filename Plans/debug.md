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

### Issue #2: "Login failed. Please try again." - CURRENT ISSUE ❌
**Status**: Tenant validation passed, but authentication still failing

**Analysis**:
- ✅ Tenant domain error resolved
- ✅ API accepts `172.20.240.1` as valid tenant
- ❌ Authentication logic still rejecting login
- ❌ Same credentials work in Postman

**Potential Causes**:
1. **Field Name Casing**: API might expect PascalCase (`Email`, `Password`, `TenantDomain`) vs camelCase
2. **Additional Fields**: API might require extra fields not in Postman example
3. **Response Parsing**: Frontend might be mishandling API response
4. **JSON Serialization**: Different serialization between browser and Postman

**Next Steps**:
1. Update field names to match Postman exactly: `Email`, `Password`, `TenantDomain`
2. Add API request/response logging to compare with Postman
3. Verify API endpoint and HTTP method match Postman
4. Test with exact Postman payload structure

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