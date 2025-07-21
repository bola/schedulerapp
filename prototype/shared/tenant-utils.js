/**
 * Tenant Utilities
 * Handles subdomain persistence and tenant-specific functionality across all pages
 */

// Global tenant utility functions
window.tenantUtils = {
    
    /**
     * Get current subdomain from URL or storage
     */
    getCurrentSubdomain: function() {
        // Check URL parameters first
        const urlParams = new URLSearchParams(window.location.search);
        const subdomainFromUrl = urlParams.get('subdomain');
        
        if (subdomainFromUrl) {
            // Store in localStorage for persistence
            localStorage.setItem('current_subdomain', subdomainFromUrl);
            return subdomainFromUrl;
        }
        
        // Check localStorage
        const storedSubdomain = localStorage.getItem('current_subdomain');
        if (storedSubdomain) {
            return storedSubdomain;
        }
        
        // Check if subdomain manager is available
        if (typeof subdomainManager !== 'undefined') {
            return subdomainManager.currentSubdomain;
        }
        
        return null;
    },
    
    /**
     * Add subdomain to URL if not present
     */
    addSubdomainToUrl: function(url, subdomain) {
        if (!subdomain || url.startsWith('http') || url.startsWith('#')) {
            return url;
        }
        
        const separator = url.includes('?') ? '&' : '?';
        return `${url}${separator}subdomain=${subdomain}`;
    },
    
    /**
     * Update all navigation links to include subdomain
     */
    updateNavigationLinks: function(subdomain) {
        if (!subdomain) return;
        
        const navLinks = document.querySelectorAll('nav a[href], .nav-links a[href], .sidebar a[href]');
        navLinks.forEach(link => {
            const href = link.getAttribute('href');
            if (href && !href.startsWith('#') && !href.startsWith('http')) {
                const updatedHref = this.addSubdomainToUrl(href, subdomain);
                link.setAttribute('href', updatedHref);
            }
        });
    },
    
    /**
     * Navigate to a page with subdomain preserved
     */
    navigateTo: function(page) {
        const subdomain = this.getCurrentSubdomain();
        if (subdomain) {
            window.location.href = this.addSubdomainToUrl(page, subdomain);
        } else {
            window.location.href = page;
        }
    },
    
    /**
     * Get tenant information
     */
    getTenantInfo: function() {
        const subdomain = this.getCurrentSubdomain();
        if (!subdomain) return null;
        
        return {
            subdomain: subdomain,
            name: localStorage.getItem('tenant_name') || subdomain,
            id: localStorage.getItem('tenant_id') || subdomain
        };
    },
    
    /**
     * Update page title with tenant name
     */
    updatePageTitle: function(pageTitle) {
        const tenant = this.getTenantInfo();
        if (tenant && tenant.name) {
            document.title = `${tenant.name} - ${pageTitle}`;
        } else {
            document.title = pageTitle;
        }
    },
    
    /**
     * Update business name elements
     */
    updateBusinessName: function() {
        const tenant = this.getTenantInfo();
        if (tenant && tenant.name) {
            const businessNameElements = document.querySelectorAll('.business-name, .tenant-name, .logo');
            businessNameElements.forEach(el => {
                if (el.tagName === 'INPUT') {
                    el.value = tenant.name;
                } else {
                    el.textContent = tenant.name;
                }
            });
        }
    },
    
    /**
     * Initialize tenant-specific UI for current page
     */
    initializeTenantUI: function() {
        const subdomain = this.getCurrentSubdomain();
        
        if (subdomain) {
            console.log('Initializing tenant UI for:', subdomain);
            
            // Update navigation links
            this.updateNavigationLinks(subdomain);
            
            // Update business name
            this.updateBusinessName();
            
            // Update subdomain displays
            const subdomainElements = document.querySelectorAll('.tenant-subdomain');
            subdomainElements.forEach(el => {
                el.textContent = subdomain;
            });
        }
    },
    
    /**
     * Check if user is authenticated for current tenant
     */
    checkTenantAuth: function() {
        const subdomain = this.getCurrentSubdomain();
        const session = localStorage.getItem('adminSession') || sessionStorage.getItem('adminSession');
        
        if (!session) {
            // Redirect to login with tenant info
            const loginUrl = subdomain ? `login.html?subdomain=${subdomain}` : 'login.html';
            window.location.href = loginUrl;
            return false;
        }
        
        try {
            const sessionData = JSON.parse(session);
            // Check if session is still valid (24 hours)
            if (Date.now() - sessionData.loginTime > 24 * 60 * 60 * 1000) {
                localStorage.removeItem('adminSession');
                sessionStorage.removeItem('adminSession');
                const loginUrl = subdomain ? `login.html?subdomain=${subdomain}` : 'login.html';
                window.location.href = loginUrl;
                return false;
            }
            return true;
        } catch (e) {
            localStorage.removeItem('adminSession');
            sessionStorage.removeItem('adminSession');
            const loginUrl = subdomain ? `login.html?subdomain=${subdomain}` : 'login.html';
            window.location.href = loginUrl;
            return false;
        }
    }
};

// Auto-initialize when DOM is loaded
document.addEventListener('DOMContentLoaded', function() {
    // Initialize tenant UI
    tenantUtils.initializeTenantUI();
    
    // Override default link click behavior to preserve subdomain
    document.addEventListener('click', function(e) {
        const link = e.target.closest('a[href]');
        if (link && !link.hasAttribute('data-no-subdomain')) {
            const href = link.getAttribute('href');
            const subdomain = tenantUtils.getCurrentSubdomain();
            
            if (subdomain && href && !href.startsWith('#') && !href.startsWith('http') && !href.includes('subdomain=')) {
                e.preventDefault();
                tenantUtils.navigateTo(href);
            }
        }
    });
});