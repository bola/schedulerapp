/**
 * WellnessSpa API Client
 * Handles all communication with the backend API
 */

class ApiClient {
    constructor(baseUrl = 'http://localhost:5000/api/v1') {
        // Check if we're running in development with .NET API
        const isDevelopment = window.location.hostname === 'localhost' || window.location.hostname === '127.0.0.1';
        
        if (isDevelopment) {
            this.baseUrl = 'http://localhost:5000/api/v1';
        } else {
            this.baseUrl = baseUrl;
        }
        
        this.token = this.getAuthToken();
        this.tenantId = this.getTenantId();
    }

    // Auth token management
    getAuthToken() {
        return localStorage.getItem('auth_token') || sessionStorage.getItem('auth_token');
    }

    setAuthToken(token) {
        localStorage.setItem('auth_token', token);
    }

    getTenantId() {
        // Try to get tenant ID from multiple sources
        let tenantId = localStorage.getItem('tenant_id') || sessionStorage.getItem('tenant_id');
        
        // If not found, try to get from subdomain
        if (!tenantId && typeof tenantUtils !== 'undefined') {
            const tenant = tenantUtils.getTenantInfo();
            if (tenant && tenant.id) {
                tenantId = tenant.id;
            }
        }
        
        return tenantId || '1';
    }

    setTenantId(tenantId) {
        localStorage.setItem('tenant_id', tenantId);
    }

    // HTTP request wrapper
    async request(endpoint, options = {}) {
        const url = `${this.baseUrl}${endpoint}`;
        
        const defaultHeaders = {
            'Content-Type': 'application/json',
            'X-Tenant-Id': this.getTenantId()
        };

        // Add subdomain header if available
        if (typeof tenantUtils !== 'undefined') {
            const tenant = tenantUtils.getTenantInfo();
            if (tenant && tenant.subdomain) {
                defaultHeaders['X-Tenant-Subdomain'] = tenant.subdomain;
            }
        }

        if (this.token) {
            defaultHeaders['Authorization'] = `Bearer ${this.token}`;
        }

        const config = {
            headers: { ...defaultHeaders, ...options.headers },
            ...options
        };

        if (config.body && typeof config.body === 'object') {
            config.body = JSON.stringify(config.body);
        }

        try {
            const response = await fetch(url, config);
            
            if (!response.ok) {
                if (response.status === 401) {
                    this.handleAuthError();
                    throw new Error('Authentication failed');
                }
                
                const errorData = await response.json().catch(() => ({}));
                throw new Error(errorData.message || `HTTP ${response.status}: ${response.statusText}`);
            }

            return await response.json();
        } catch (error) {
            console.error('API Request failed:', error);
            throw error;
        }
    }

    handleAuthError() {
        localStorage.removeItem('auth_token');
        sessionStorage.removeItem('auth_token');
        if (window.location.pathname !== '/prototype/admin/login.html') {
            window.location.href = '/prototype/admin/login.html';
        }
    }

    // GET request
    async get(endpoint) {
        return this.request(endpoint, { method: 'GET' });
    }

    // POST request
    async post(endpoint, data) {
        return this.request(endpoint, {
            method: 'POST',
            body: data
        });
    }

    // PUT request
    async put(endpoint, data) {
        return this.request(endpoint, {
            method: 'PUT',
            body: data
        });
    }

    // PATCH request
    async patch(endpoint, data) {
        return this.request(endpoint, {
            method: 'PATCH',
            body: data
        });
    }

    // DELETE request
    async delete(endpoint) {
        return this.request(endpoint, { method: 'DELETE' });
    }

    // Visit API methods
    async getVisits(page = 1, size = 10) {
        return this.get(`/visits?page=${page}&size=${size}`);
    }

    async getVisit(id) {
        return this.get(`/visits/${id}`);
    }

    async getTodaysVisits() {
        return this.get('/visits/today');
    }

    async getActiveVisits() {
        return this.get('/visits/active');
    }

    async getVisitsByClient(clientId) {
        return this.get(`/visits/client/${clientId}`);
    }

    async getVisitsByStaff(staffId) {
        return this.get(`/visits/staff/${staffId}`);
    }

    async checkInClient(bookingId) {
        return this.post(`/visits/check-in/${bookingId}`);
    }

    async startService(visitId) {
        return this.post(`/visits/${visitId}/start`);
    }

    async completeVisit(visitId) {
        return this.post(`/visits/${visitId}/complete`);
    }

    async checkOutClient(visitId) {
        return this.post(`/visits/${visitId}/checkout`);
    }

    async createWalkInVisit(data) {
        return this.post('/visits/walk-in', data);
    }

    async updateVisitStatus(visitId, status) {
        return this.patch(`/visits/${visitId}/status`, status);
    }

    async getVisitNotes(visitId) {
        return this.get(`/visits/${visitId}/notes`);
    }

    async addVisitNote(visitId, note) {
        return this.post(`/visits/${visitId}/notes`, note);
    }

    // Payment API methods
    async getPayments(page = 1, size = 10) {
        return this.get(`/payments?page=${page}&size=${size}`);
    }

    async getPayment(id) {
        return this.get(`/payments/${id}`);
    }

    async createPayment(payment) {
        return this.post('/payments', payment);
    }

    async updatePayment(id, payment) {
        return this.put(`/payments/${id}`, payment);
    }

    async getPaymentsByClient(clientId) {
        return this.get(`/payments/client/${clientId}`);
    }

    async getPaymentsByDateRange(startDate, endDate) {
        return this.get(`/payments/date-range?startDate=${startDate}&endDate=${endDate}`);
    }

    async getPendingPayments() {
        return this.get('/payments/pending');
    }

    async getTodaysPayments() {
        return this.get('/payments/today');
    }

    async processRefund(paymentId, amount, reason) {
        return this.post(`/payments/${paymentId}/refund`, { amount, reason });
    }

    async createBankTransferPayment(data) {
        return this.post('/payments/bank-transfer', data);
    }

    async verifyBankTransfer(paymentId, actualAmount, verificationNotes) {
        return this.post(`/payments/${paymentId}/verify-bank-transfer`, {
            actualAmount,
            verificationNotes
        });
    }

    async createPartialPayment(originalPaymentId, partialAmount, paymentMethod) {
        return this.post('/payments/partial', {
            originalPaymentId,
            partialAmount,
            paymentMethod
        });
    }

    async getTotalRevenue(startDate, endDate) {
        return this.get(`/payments/revenue?startDate=${startDate}&endDate=${endDate}`);
    }

    async getOutstandingAmount() {
        return this.get('/payments/outstanding');
    }

    // Booking API methods
    async getBookings(page = 1, size = 10) {
        return this.get(`/bookings?page=${page}&size=${size}`);
    }

    async getBooking(id) {
        return this.get(`/bookings/${id}`);
    }

    async createBooking(booking) {
        return this.post('/bookings', booking);
    }

    async updateBooking(id, booking) {
        return this.put(`/bookings/${id}`, booking);
    }

    async getTodaysBookings() {
        return this.get('/bookings/today');
    }

    async getBookingsByClient(clientId) {
        return this.get(`/bookings/client/${clientId}`);
    }

    async getBookingsByStaff(staffId) {
        return this.get(`/bookings/staff/${staffId}`);
    }

    async getBookingsByDateRange(startDate, endDate) {
        return this.get(`/bookings/date-range?startDate=${startDate}&endDate=${endDate}`);
    }

    async cancelBooking(id, reason) {
        return this.post(`/bookings/${id}/cancel`, { reason });
    }

    async confirmBooking(id) {
        return this.post(`/bookings/${id}/confirm`);
    }

    // Client API methods
    async getClients(page = 1, size = 10) {
        return this.get(`/clients?page=${page}&size=${size}`);
    }

    async getClient(id) {
        return this.get(`/clients/${id}`);
    }

    async createClient(client) {
        return this.post('/clients', client);
    }

    async updateClient(id, client) {
        return this.put(`/clients/${id}`, client);
    }

    async searchClients(searchTerm) {
        return this.get(`/clients/search?term=${encodeURIComponent(searchTerm)}`);
    }

    async getClientProfile(clientId) {
        return this.get(`/clients/${clientId}/profile`);
    }

    async updateClientProfile(clientId, profile) {
        return this.put(`/clients/${clientId}/profile`, profile);
    }

    async getClientNotes(clientId) {
        return this.get(`/clients/${clientId}/notes`);
    }

    async addClientNote(clientId, note) {
        return this.post(`/clients/${clientId}/notes`, note);
    }

    async getVipClients() {
        return this.get('/clients/vip');
    }

    async getNewClients(days = 30) {
        return this.get(`/clients/new?days=${days}`);
    }

    async getInactiveClients(days = 90) {
        return this.get(`/clients/inactive?days=${days}`);
    }

    // Staff API methods
    async getStaff(page = 1, size = 10) {
        return this.get(`/staff?page=${page}&size=${size}`);
    }

    async getStaffMember(id) {
        return this.get(`/staff/${id}`);
    }

    async createStaff(staff) {
        return this.post('/staff', staff);
    }

    async updateStaff(id, staff) {
        return this.put(`/staff/${id}`, staff);
    }

    async getActiveStaff() {
        return this.get('/staff/active');
    }

    async getStaffByService(serviceId) {
        return this.get(`/staff/service/${serviceId}`);
    }

    async getStaffSchedule(staffId, date) {
        return this.get(`/staff/${staffId}/schedule?date=${date}`);
    }

    async updateStaffSchedule(staffId, schedule) {
        return this.put(`/staff/${staffId}/schedule`, schedule);
    }

    // Service API methods
    async getServices(page = 1, size = 10) {
        return this.get(`/services?page=${page}&size=${size}`);
    }

    async getService(id) {
        return this.get(`/services/${id}`);
    }

    async createService(service) {
        return this.post('/services', service);
    }

    async updateService(id, service) {
        return this.put(`/services/${id}`, service);
    }

    async getActiveServices() {
        return this.get('/services/active');
    }

    async getServicesByCategory(category) {
        return this.get(`/services/category/${category}`);
    }

    // Package API methods
    async getPackages(page = 1, size = 10) {
        return this.get(`/packages?page=${page}&size=${size}`);
    }

    async getPackage(id) {
        return this.get(`/packages/${id}`);
    }

    async createPackage(package) {
        return this.post('/packages', package);
    }

    async updatePackage(id, package) {
        return this.put(`/packages/${id}`, package);
    }

    async getClientPackages(clientId) {
        return this.get(`/packages/client/${clientId}`);
    }

    async purchasePackage(clientId, packageId) {
        return this.post(`/packages/purchase`, { clientId, packageId });
    }

    async usePackageCredit(clientId, packageId, serviceId) {
        return this.post(`/packages/use-credit`, { clientId, packageId, serviceId });
    }

    // Quick Sale API methods
    async getQuickSales(page = 1, size = 10) {
        return this.get(`/quicksales?page=${page}&size=${size}`);
    }

    async getQuickSale(id) {
        return this.get(`/quicksales/${id}`);
    }

    async createQuickSale(sale) {
        return this.post('/quicksales', sale);
    }

    async updateQuickSale(id, sale) {
        return this.put(`/quicksales/${id}`, sale);
    }

    async getTodaysQuickSales() {
        return this.get('/quicksales/today');
    }

    async getQuickSalesByClient(clientId) {
        return this.get(`/quicksales/client/${clientId}`);
    }

    async getQuickSalesByDateRange(startDate, endDate) {
        return this.get(`/quicksales/date-range?startDate=${startDate}&endDate=${endDate}`);
    }

    // Inventory API methods
    async getInventoryItems(page = 1, size = 10) {
        return this.get(`/inventory?page=${page}&size=${size}`);
    }

    async getInventoryItem(id) {
        return this.get(`/inventory/${id}`);
    }

    async createInventoryItem(item) {
        return this.post('/inventory', item);
    }

    async updateInventoryItem(id, item) {
        return this.put(`/inventory/${id}`, item);
    }

    async getLowStockItems() {
        return this.get('/inventory/low-stock');
    }

    async updateStock(id, quantity, reason) {
        return this.post(`/inventory/${id}/update-stock`, { quantity, reason });
    }

    async getStockHistory(id) {
        return this.get(`/inventory/${id}/history`);
    }

    // Tenant onboarding methods
    async checkSubdomain(subdomain) {
        return this.get(`/tenants/check-subdomain/${encodeURIComponent(subdomain)}`);
    }

    async onboardTenant(onboardingData) {
        return this.post('/tenants/onboard', onboardingData);
    }
}

// Global API client instance
const apiClient = new ApiClient();

// Export for use in other modules
if (typeof module !== 'undefined' && module.exports) {
    module.exports = ApiClient;
}