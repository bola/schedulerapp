/**
 * Subdomain Manager for Multi-Tenant Architecture
 * Handles subdomain detection, tenant resolution, and routing
 */

class SubdomainManager {
    constructor() {
        this.baseDomain = 'wellnessspa.app';
        this.apiBaseUrl = 'https://api.wellnessspa.app';
        this.currentSubdomain = this.extractSubdomain();
        this.tenantData = this.loadTenantData();
    }

    /**
     * Extract subdomain from current URL
     */
    extractSubdomain() {
        const hostname = window.location.hostname;
        
        // For development/local testing
        if (hostname === 'localhost' || hostname.startsWith('127.0.0.1')) {
            // Check URL parameters for subdomain simulation
            const urlParams = new URLSearchParams(window.location.search);
            return urlParams.get('subdomain') || localStorage.getItem('tenant_subdomain') || null;
        }
        
        // Production subdomain extraction
        const parts = hostname.split('.');
        if (parts.length >= 3 && parts[parts.length - 2] === 'wellnessspa' && parts[parts.length - 1] === 'app') {
            return parts[0];
        }
        
        return null;
    }

    /**
     * Get current tenant information
     */
    getCurrentTenant() {
        return {
            subdomain: this.currentSubdomain,
            isMultiTenant: !!this.currentSubdomain,
            ...this.tenantData
        };
    }

    /**
     * Load tenant data from storage or API
     */
    loadTenantData() {
        if (!this.currentSubdomain) return null;
        
        // Try to load from localStorage first (for demo/development)
        const cachedData = localStorage.getItem(`tenant_${this.currentSubdomain}`);
        if (cachedData) {
            try {
                return JSON.parse(cachedData);
            } catch (e) {
                console.error('Error parsing cached tenant data:', e);
            }
        }
        
        // Return default structure
        return {
            id: this.currentSubdomain,
            name: localStorage.getItem('tenant_name') || this.currentSubdomain,
            subdomain: this.currentSubdomain,
            plan: 'starter',
            status: 'active'
        };
    }

    /**
     * Cache tenant data
     */
    cacheTenantData(data) {
        if (this.currentSubdomain) {
            localStorage.setItem(`tenant_${this.currentSubdomain}`, JSON.stringify(data));
            this.tenantData = data;
        }
    }

    /**
     * Get API URL for current tenant
     */
    getApiUrl() {
        if (this.currentSubdomain) {
            return `${this.apiBaseUrl}/tenant/${this.currentSubdomain}`;
        }
        return this.apiBaseUrl;
    }

    /**
     * Get tenant-specific headers for API requests
     */
    getTenantHeaders() {
        const headers = {};
        
        if (this.currentSubdomain) {
            headers['X-Tenant-Subdomain'] = this.currentSubdomain;
            if (this.tenantData?.id) {
                headers['X-Tenant-Id'] = this.tenantData.id;
            }
        }
        
        return headers;
    }

    /**
     * Redirect to tenant subdomain
     */
    redirectToTenant(subdomain, path = '/admin/dashboard.html') {
        const currentDomain = window.location.hostname;
        
        // For development
        if (currentDomain === 'localhost' || currentDomain.startsWith('127.0.0.1')) {
            const port = window.location.port ? `:${window.location.port}` : '';
            window.location.href = `${window.location.protocol}//${currentDomain}${port}${path}?subdomain=${subdomain}`;
            return;
        }
        
        // Production
        window.location.href = `https://${subdomain}.${this.baseDomain}${path}`;
    }

    /**
     * Redirect to main domain (for signup/login)
     */
    redirectToMain(path = '/') {
        const currentDomain = window.location.hostname;
        
        // For development
        if (currentDomain === 'localhost' || currentDomain.startsWith('127.0.0.1')) {
            const port = window.location.port ? `:${window.location.port}` : '';
            window.location.href = `${window.location.protocol}//${currentDomain}${port}${path}`;
            return;
        }
        
        // Production
        window.location.href = `https://${this.baseDomain}${path}`;
    }

    /**
     * Check if current domain is a tenant subdomain
     */
    isTenantDomain() {
        return !!this.currentSubdomain;
    }

    /**
     * Validate subdomain format
     */
    isValidSubdomain(subdomain) {
        const pattern = /^[a-z0-9]([a-z0-9-]*[a-z0-9])?$/;
        return pattern.test(subdomain) && subdomain.length >= 2 && subdomain.length <= 30;
    }

    /**
     * Check subdomain availability
     */
    async checkSubdomainAvailability(subdomain) {
        if (!this.isValidSubdomain(subdomain)) {
            return { available: false, reason: 'Invalid format' };
        }
        
        // Reserved subdomains
        const reserved = [
            'admin', 'api', 'www', 'mail', 'ftp', 'app', 'test', 'demo', 
            'staging', 'dev', 'support', 'help', 'blog', 'cdn', 'static'
        ];
        
        if (reserved.includes(subdomain.toLowerCase())) {
            return { available: false, reason: 'Reserved name' };
        }
        
        try {
            // In real implementation, this would check the database
            // For demo, we'll simulate some taken subdomains
            const takenSubdomains = ['wellness', 'spa', 'beauty', 'massage'];
            
            await new Promise(resolve => setTimeout(resolve, 500)); // Simulate API delay
            
            const available = !takenSubdomains.includes(subdomain.toLowerCase());
            return { 
                available, 
                reason: available ? null : 'Already taken' 
            };
        } catch (error) {
            return { available: false, reason: 'Check failed' };
        }
    }

    /**
     * Initialize tenant-specific UI elements
     */
    initializeTenantUI() {
        if (!this.isTenantDomain()) return;
        
        // Update page title
        const tenant = this.getCurrentTenant();
        if (tenant.name) {
            document.title = `${tenant.name} - Wellness Spa Management`;
        }
        
        // Update branding elements
        this.updateBranding(tenant);
        
        // Set up tenant-specific CSS variables if needed
        this.updateTenantTheme(tenant);
    }

    /**
     * Update branding elements with tenant info
     */
    updateBranding(tenant) {
        // Update logo/business name in navigation
        const logoElements = document.querySelectorAll('.logo, .business-name');
        logoElements.forEach(el => {
            if (tenant.name) {
                el.textContent = tenant.name;
            }
        });
        
        // Update subdomain displays
        const subdomainElements = document.querySelectorAll('.tenant-subdomain');
        subdomainElements.forEach(el => {
            el.textContent = tenant.subdomain;
        });
        
        // Update favicon if tenant has custom one
        if (tenant.favicon) {
            const favicon = document.querySelector('link[rel="icon"]');
            if (favicon) {
                favicon.href = tenant.favicon;
            }
        }
    }

    /**
     * Update theme based on tenant preferences
     */
    updateTenantTheme(tenant) {
        if (tenant.theme) {
            const root = document.documentElement;
            
            // Apply custom colors if available
            if (tenant.theme.primaryColor) {
                root.style.setProperty('--tenant-primary', tenant.theme.primaryColor);
            }
            if (tenant.theme.accentColor) {
                root.style.setProperty('--tenant-accent', tenant.theme.accentColor);
            }
        }
    }

    /**
     * Handle authentication for multi-tenant
     */
    handleTenantAuth() {
        const authToken = localStorage.getItem('auth_token') || sessionStorage.getItem('auth_token');
        
        if (this.isTenantDomain() && !authToken) {
            // Redirect to tenant-specific login
            this.redirectToMain(`/admin/login.html?tenant=${this.currentSubdomain}`);
            return false;
        }
        
        return true;
    }

    /**
     * Get tenant-specific login URL
     */
    getTenantLoginUrl() {
        if (this.currentSubdomain) {
            return `/admin/login.html?tenant=${this.currentSubdomain}`;
        }
        return '/admin/login.html';
    }

    /**
     * Create new tenant (for onboarding)
     */
    async createTenant(tenantData) {
        try {
            // In real implementation, this would call the API
            const tenant = {
                id: tenantData.subdomain,
                subdomain: tenantData.subdomain,
                name: tenantData.businessName,
                type: tenantData.businessType,
                plan: tenantData.selectedPlan || 'starter',
                status: 'active',
                createdAt: new Date().toISOString(),
                owner: {
                    name: tenantData.fullName,
                    email: tenantData.email
                }
            };
            
            // Cache tenant data
            this.cacheTenantData(tenant);
            
            return { success: true, tenant };
        } catch (error) {
            console.error('Error creating tenant:', error);
            return { success: false, error: error.message };
        }
    }

    /**
     * Switch between tenants (for users with access to multiple tenants)
     */
    switchTenant(subdomain) {
        this.redirectToTenant(subdomain);
    }

    /**
     * Get tenant status and plan information
     */
    getTenantStatus() {
        const tenant = this.getCurrentTenant();
        return {
            isActive: tenant?.status === 'active',
            plan: tenant?.plan || 'starter',
            features: this.getPlanFeatures(tenant?.plan),
            limits: this.getPlanLimits(tenant?.plan)
        };
    }

    /**
     * Get features available for tenant's plan
     */
    getPlanFeatures(plan = 'starter') {
        const features = {
            starter: {
                maxStaff: 3,
                maxBookingsPerMonth: 100,
                analytics: 'basic',
                support: 'email',
                customBranding: false,
                apiAccess: false
            },
            professional: {
                maxStaff: 15,
                maxBookingsPerMonth: -1, // unlimited
                analytics: 'advanced',
                support: 'priority',
                customBranding: true,
                apiAccess: true
            },
            enterprise: {
                maxStaff: -1, // unlimited
                maxBookingsPerMonth: -1,
                analytics: 'enterprise',
                support: 'dedicated',
                customBranding: true,
                apiAccess: true,
                multiLocation: true
            }
        };
        
        return features[plan] || features.starter;
    }

    /**
     * Get plan limits for tenant
     */
    getPlanLimits(plan = 'starter') {
        const features = this.getPlanFeatures(plan);
        return {
            canAddStaff: features.maxStaff === -1 || this.getCurrentStaffCount() < features.maxStaff,
            canCreateBooking: features.maxBookingsPerMonth === -1 || this.getCurrentMonthBookings() < features.maxBookingsPerMonth,
            hasAnalytics: features.analytics !== 'none',
            hasApiAccess: features.apiAccess
        };
    }

    /**
     * Helper methods for plan enforcement
     */
    getCurrentStaffCount() {
        // In real implementation, this would come from API
        return 2; // Demo value
    }

    getCurrentMonthBookings() {
        // In real implementation, this would come from API
        return 45; // Demo value
    }
}

// Global instance
const subdomainManager = new SubdomainManager();

// Initialize on DOM load
document.addEventListener('DOMContentLoaded', function() {
    subdomainManager.initializeTenantUI();
});

// Export for module use
if (typeof module !== 'undefined' && module.exports) {
    module.exports = SubdomainManager;
}