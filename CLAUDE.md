# SchedulerApp - Claude Documentation

## Project Overview
Full-stack .NET 8 scheduler application with multi-tenant architecture, providing appointment scheduling and management capabilities for various business types.

## Development Environment
- **Application Location**: Windows (C:\Sandbox\schedulerapp)
- **Claude Development Environment**: Ubuntu/WSL
- **Important**: The application code is hosted on Windows but Claude development is done from Ubuntu. Always use Windows paths for deployments and git operations work across both environments via network access.

## Application Architecture
- **Clean Architecture**: Core → Business → Data → API → Admin layers
- **Multi-tenant**: Tenant isolation with middleware
- **Database**: SQL Server with comprehensive schema
- **UI**: Ionic + Angular (Primary), Blazor Server (Legacy)
- **Authentication**: JWT-based with custom providers

## Live URLs
- **Primary Frontend (Ionic)**: http://172.20.240.1/schedulerappio
- **Backend API**: http://172.20.240.1/schedulerapi
- **Legacy Frontend (Blazor)**: http://172.20.240.1/schedulerapp
- **Platform**: IIS on local network

## System Components
- **Core Entities**: Bookings, Clients, Staff, Inventory, Payments, Services
- **Business Services**: 6 main services with multi-tenant context handling
- **API Controllers**: 8 REST controllers with JWT authentication and tenant resolution
- **Frontend**: Ionic + Angular SPA with dashboard, CRUD operations, and responsive design

## Database Configuration
- **Server**: DESKTOP-EIO2JN4\SQLEXPRESS01
- **Database**: Schedulerapp
- **Authentication**: SQL Server Authentication (sa/Password1)
- **Connection String**: `Server=DESKTOP-EIO2JN4\\SQLEXPRESS01;Database=Schedulerapp;User Id=sa;Password=Password1;TrustServerCertificate=true;`

**Schema Features**: Multi-tenant with TenantId, audit trails, soft deletes, 36 tables with comprehensive relationships

## Development Commands
```bash
# Build solution
dotnet build src/SchedulerApp.sln

# Run API (development)
cd src/04-API/SchedulerApp.API.Controllers
dotnet run --urls="http://localhost:5000"

# Run Ionic Frontend (development)
cd src/wellness-spa-ionic
ionic serve
```

## Deployment Process

### Complete Build-Deploy-Test Workflow
```bash
# 1. Build Solution
dotnet build src/SchedulerApp.sln

# 2. Deploy Backend API
rm -rf /mnt/c/websites/schedulerapi/*
dotnet publish src/04-API/SchedulerApp.API.Controllers -c Release -o /mnt/c/websites/schedulerapi

# 3. Deploy Ionic Frontend
cd src/wellness-spa-ionic
npx @angular/cli@20.1.2 build --configuration production --base-href /schedulerappio/
rm -rf /mnt/c/websites/schedulerappio/*
cp -r www/* /mnt/c/websites/schedulerappio/

# 4. CRITICAL: Fix base-href manually in index.html (change "/" to "/schedulerappio/")
# 5. Create web.config for IIS Angular routing (see configuration below)

# 6. Verify Deployments
curl http://172.20.240.1/schedulerapi/health     # API health check
curl -I http://172.20.240.1/schedulerappio/      # Frontend check
```

### IIS Angular Routing Configuration
```xml
<!-- Create web.config in /mnt/c/websites/schedulerappio/ -->
<configuration>
  <system.webServer>
    <rewrite>
      <rules>
        <rule name="Angular Routes" stopProcessing="true">
          <match url=".*" />
          <conditions logicalGrouping="MatchAll">
            <add input="{REQUEST_FILENAME}" matchType="IsFile" negate="true" />
            <add input="{REQUEST_FILENAME}" matchType="IsDirectory" negate="true" />
          </conditions>
          <action type="Rewrite" url="/" />
        </rule>
      </rules>
    </rewrite>
  </system.webServer>
</configuration>
```

## Test Credentials
- **Username**: bolao@eminenttechnology.com
- **Password**: 2Bad4y0u!

## Testing Strategy
- **Puppeteer**: UI automation, form testing, navigation flows
- **Curl**: API endpoint testing, authentication flows, response validation
- **Integration Tests**: End-to-end user scenarios, database state verification

## Key Features
- Multi-tenant appointment scheduling system
- Staff scheduling and availability management
- Client management with comprehensive profiles
- Service catalog with categories and pricing
- JWT authentication with role-based access control
- Real-time dashboard with KPIs
- Mobile-responsive Ionic + Angular frontend

## Documentation References
- **Migration History**: See `MIGRATION_HISTORY.md`
- **Bug Resolution History**: See `BUG_RESOLUTION_HISTORY.md`
- **Bug Tracking**: Document new issues in `Plans/bugs.md`
- **Enhancement Tracking**: Document requests in `Plans/enhancements.md`











## Current System Status (July 29, 2025)

### **✅ Production Components Working**
- **SQL Server Database**: 36 tables, user authentication, multi-tenant isolation
- **Backend API**: All 8 controllers deployed and functional with full CRUD operations
- **Ionic Frontend**: Login, dashboard, navigation, service management working
- **Authentication Flow**: Complete JWT-based authentication from frontend to SQL Server
- **Service Categories**: Full API integration with working dropdown in service creation

### **Frontend Implementation Status**
| Component | Status | Details |
|-----------|--------|---------|
| **Login/Auth** | ✅ **COMPLETE** | JWT authentication, session management |
| **Dashboard** | ✅ **COMPLETE** | Business metrics, user greeting, navigation |
| **Services Page** | ✅ **COMPLETE** | Service CRUD, category integration, filtering |
| **Categories API** | ✅ **COMPLETE** | Backend CRUD endpoints, frontend dropdown working |
| **ServiceType Management** | ✅ **COMPLETE** | Full CRUD in Settings page, dropdown integration |
| **Navigation Menu** | ⚠️ **PARTIAL** | 5/8 menu items (missing Visits, Payments, Settings) |
| **Other Pages** | ⚠️ **PARTIAL** | Pages exist but need full API integration |

## Next Development Priorities

### **Immediate Tasks**
1. **Staff Management**: Complete Staff Services Assignment Modal and finalize staff CRUD functionality
2. **Settings Page**: Implement complete Settings page with role-based administrative functions
3. **API Integration**: Replace demo data with real API calls for remaining pages (Clients, Bookings)
4. **Complete Navigation Menu**: Add missing Visits, Payments, Settings menu items

### **Future Enhancements**
- Role-based access control implementation
- Real-time updates with SignalR integration
- Calendar integrations (Google Calendar)
- Email/SMS notification system
- Advanced analytics and reporting dashboard

## Deployment Notes

### **Critical Manual Fixes Required After Build**
1. **Base-Href**: Manually edit `index.html` to change `<base href="/">` to `<base href="/schedulerappio/">`
2. **Web.Config**: Recreate IIS Angular routing configuration in deployed folder
3. **Clean Deployment**: Always delete old files before copying new build to prevent conflicts

### **Build Troubleshooting**
- **Angular Build Timeouts**: Use `ng build --configuration production` if `ionic build` times out
- **Base-Href Issues**: Build parameter sometimes ignored, requires manual fix
- **JavaScript/CSS 404 Errors**: Usually indicates base-href misconfiguration

## Current Development Status

### **ServiceType Management Implementation - ✅ COMPLETE**
**Status**: Full CRUD functionality implemented and deployed

**Completed**:
- ✅ Backend API endpoints at `/api/v1/services/service-types`
- ✅ ServiceType entity with 9 types in database
- ✅ ServiceTypesPage component with full CRUD interface
- ✅ Service layer CRUD methods added
- ✅ ServiceFormModal TypeScript extended for service-type mode
- ✅ Service-form-modal HTML template updated for ServiceType form UI
- ✅ ServiceType routes configured in settings routing
- ✅ ServiceType navigation link added to settings menu
- ✅ Complete ServiceType management workflow tested and deployed

**ServiceType Form Fields**: name, description, displayOrder, isActive

### **Staff Management Implementation - 90% COMPLETE**
**Status**: Core staff CRUD functionality implemented, finalizing service assignment modal

**Completed**:
- ✅ Staff entity interfaces with comprehensive TypeScript definitions
- ✅ StaffService with full API integration (CRUD, search, scheduling, service assignment)
- ✅ Staff listing page with grid/list views, search, filtering, and statistics
- ✅ StaffFormModal for creating/editing staff with validation and specialties management
- ✅ StaffScheduleModal for weekly schedule management and date overrides
- ✅ StaffServicesModal HTML and TypeScript components for service assignment
- ✅ Staff routing and module configuration

**Current Task**:
- ⚠️ Finalizing StaffServicesModal integration (SCSS file, module declaration, page integration)

**Remaining Tasks**:
1. Complete StaffServicesModal SCSS styling
2. Update staff.page.ts manageServices() method to use StaffServicesModal
3. Add StaffServicesModal to staff.module.ts declarations
4. Create StaffDetailModal for comprehensive staff information view
5. Build and test complete Staff Management system
6. Deploy to production

**Staff Management Features**:
- Complete staff CRUD operations (Create, Read, Update, Delete)
- Weekly schedule management with day-specific availability
- Date override system for holidays/time off
- Service assignment/removal with real-time updates
- Staff search and filtering by role, specialties, availability
- Bulk operations (delete multiple staff, toggle status)
- Staff statistics and performance metrics
- Grid and list view modes with responsive design