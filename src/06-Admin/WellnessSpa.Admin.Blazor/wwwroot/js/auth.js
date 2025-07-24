// Authentication JavaScript interop functions
window.authInterop = {
    // Set authentication data in both localStorage and as secure cookie
    setAuthData: function(token, userInfo, tenantId, tenantSubdomain) {
        try {
            // Store in localStorage for client-side access
            localStorage.setItem('auth_token', token);
            localStorage.setItem('user_info', JSON.stringify(userInfo));
            localStorage.setItem('tenant_id', tenantId);
            localStorage.setItem('tenant_subdomain', tenantSubdomain);
            
            // Set secure cookie for server-side access (HttpOnly for security)
            const expiryDate = new Date();
            expiryDate.setDate(expiryDate.getDate() + 1); // 1 day expiry
            
            document.cookie = `auth_token=${token}; expires=${expiryDate.toUTCString()}; path=/; secure; samesite=strict`;
            document.cookie = `user_info=${encodeURIComponent(JSON.stringify(userInfo))}; expires=${expiryDate.toUTCString()}; path=/; secure; samesite=strict`;
            document.cookie = `tenant_id=${tenantId}; expires=${expiryDate.toUTCString()}; path=/; secure; samesite=strict`;
            
            console.log('Auth data set successfully');
            return true;
        } catch (error) {
            console.error('Error setting auth data:', error);
            return false;
        }
    },
    
    // Get authentication data from localStorage
    getAuthData: function() {
        try {
            const token = localStorage.getItem('auth_token');
            const userInfoStr = localStorage.getItem('user_info');
            const tenantId = localStorage.getItem('tenant_id');
            const tenantSubdomain = localStorage.getItem('tenant_subdomain');
            
            if (!token || !userInfoStr) {
                return null;
            }
            
            const userInfo = JSON.parse(userInfoStr);
            
            return {
                token: token,
                userInfo: userInfo,
                tenantId: tenantId,
                tenantSubdomain: tenantSubdomain
            };
        } catch (error) {
            console.error('Error getting auth data:', error);
            return null;
        }
    },
    
    // Clear all authentication data
    clearAuthData: function() {
        try {
            // Clear localStorage
            localStorage.removeItem('auth_token');
            localStorage.removeItem('user_info');
            localStorage.removeItem('tenant_id');
            localStorage.removeItem('tenant_subdomain');
            
            // Clear cookies
            document.cookie = 'auth_token=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;';
            document.cookie = 'user_info=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;';
            document.cookie = 'tenant_id=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;';
            
            console.log('Auth data cleared successfully');
            return true;
        } catch (error) {
            console.error('Error clearing auth data:', error);
            return false;
        }
    },
    
    // Check if user is authenticated
    isAuthenticated: function() {
        try {
            const token = localStorage.getItem('auth_token');
            const userInfo = localStorage.getItem('user_info');
            return !!(token && userInfo);
        } catch (error) {
            console.error('Error checking authentication status:', error);
            return false;
        }
    }
};