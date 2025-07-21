// Shared authentication functions for admin panel

function logout() {
    if (confirm('Are you sure you want to logout?')) {
        // Clear all session data
        localStorage.removeItem('adminSession');
        sessionStorage.removeItem('adminSession');
        localStorage.removeItem('auth_token');
        sessionStorage.removeItem('auth_token');
        localStorage.removeItem('tenant_id');
        sessionStorage.removeItem('tenant_id');
        
        // Redirect to login page
        window.location.href = 'login.html';
    }
}

function checkAuthentication() {
    // Check for both old and new authentication methods
    const session = localStorage.getItem('adminSession') || sessionStorage.getItem('adminSession');
    const authToken = localStorage.getItem('auth_token') || sessionStorage.getItem('auth_token');
    
    if (!session && !authToken) {
        window.location.href = 'login.html';
        return false;
    }
    
    // If we have a JWT token, validate it
    if (authToken) {
        try {
            const payload = JSON.parse(atob(authToken.split('.')[1]));
            // Check if token is expired
            if (payload.exp * 1000 < Date.now()) {
                clearAuthData();
                window.location.href = 'login.html';
                return false;
            }
            return true;
        } catch (e) {
            clearAuthData();
            window.location.href = 'login.html';
            return false;
        }
    }
    
    // Legacy session check
    try {
        const sessionData = JSON.parse(session);
        // Check if session is still valid (24 hours)
        if (Date.now() - sessionData.loginTime > 24 * 60 * 60 * 1000) {
            clearAuthData();
            window.location.href = 'login.html';
            return false;
        }
        return true;
    } catch (e) {
        clearAuthData();
        window.location.href = 'login.html';
        return false;
    }
}

function clearAuthData() {
    localStorage.removeItem('adminSession');
    sessionStorage.removeItem('adminSession');
    localStorage.removeItem('auth_token');
    sessionStorage.removeItem('auth_token');
    localStorage.removeItem('tenant_id');
    sessionStorage.removeItem('tenant_id');
}

function getCurrentUser() {
    const authToken = localStorage.getItem('auth_token') || sessionStorage.getItem('auth_token');
    
    if (authToken) {
        try {
            const payload = JSON.parse(atob(authToken.split('.')[1]));
            return {
                userId: payload.userId || payload.sub,
                email: payload.email,
                name: payload.name,
                tenantId: payload.tenantId,
                loginTime: payload.iat * 1000,
                expiresAt: payload.exp * 1000
            };
        } catch (e) {
            console.error('Error parsing JWT token:', e);
        }
    }
    
    // Fallback to legacy session
    const session = localStorage.getItem('adminSession') || sessionStorage.getItem('adminSession');
    if (!session) {
        return null;
    }
    
    try {
        return JSON.parse(session);
    } catch (e) {
        return null;
    }
}

// Authentication API calls
async function authenticateUser(email, password, rememberMe = false) {
    try {
        // Use the same base URL as the API client
        const baseUrl = 'http://localhost:5000/api/v1';
        const response = await fetch(`${baseUrl}/auth/login`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ email, password })
        });

        if (!response.ok) {
            const error = await response.json();
            throw new Error(error.message || 'Authentication failed');
        }

        const data = await response.json();
        
        if (data.success && data.data) {
            const storage = rememberMe ? localStorage : sessionStorage;
            storage.setItem('auth_token', data.data.token);
            storage.setItem('tenant_id', data.data.tenantId);
            
            // Set API client token
            if (window.apiClient) {
                window.apiClient.setAuthToken(data.data.token);
                window.apiClient.setTenantId(data.data.tenantId);
            }
            
            return data.data;
        } else {
            throw new Error('Invalid response from server');
        }
    } catch (error) {
        console.error('Authentication error:', error);
        throw error;
    }
}

// Demo authentication for development
function authenticateDemo(email, password, rememberMe = false) {
    // Demo credentials
    if (email === 'admin@wellnessspa.com' && password === 'admin123') {
        const sessionData = {
            userId: 'demo_admin',
            email: email,
            name: 'Demo Admin',
            tenantId: '1',
            loginTime: Date.now(),
            expiresAt: Date.now() + (24 * 60 * 60 * 1000) // 24 hours
        };
        
        const storage = rememberMe ? localStorage : sessionStorage;
        storage.setItem('adminSession', JSON.stringify(sessionData));
        storage.setItem('tenant_id', '1');
        
        // Create a demo token for API client
        const demoToken = btoa(JSON.stringify({
            userId: 'demo_admin',
            email: email,
            name: 'Demo Admin',
            tenantId: '1',
            iat: Math.floor(Date.now() / 1000),
            exp: Math.floor((Date.now() + (24 * 60 * 60 * 1000)) / 1000)
        }));
        
        storage.setItem('auth_token', `demo.${demoToken}.demo`);
        
        return sessionData;
    } else {
        throw new Error('Invalid credentials');
    }
}

// Auto-redirect to login if not authenticated (for protected pages)
function requireAuth() {
    document.addEventListener('DOMContentLoaded', function() {
        // Don't check auth on login page to avoid redirect loops
        if (window.location.pathname.includes('login.html') || 
            window.location.pathname.includes('onboarding.html') ||
            window.location.pathname.includes('forgot-password.html')) {
            return;
        }
        
        if (!checkAuthentication()) {
            return;
        }
    });
}

// Call this function on page load for all admin pages
requireAuth();