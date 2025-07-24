// Client Management Interface Definitions
// Following the existing API response patterns from auth.interface.ts

export interface Client {
  clientId: number;
  tenantId: number;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  vipStatus: 'Regular' | 'VIP' | 'New';
  lastVisitDate?: string; // ISO date string
  totalVisits: number;
  totalSpent: number;
  isActive: boolean;
  status: number;
  createdOn: string; // ISO date string
  createdBy: string;
  modifiedOn: string; // ISO date string
  modifiedBy: string;
  
  // Optional navigation properties (populated by API)
  profile?: ClientProfile;
  notes?: ClientNote[];
  consents?: ClientConsent[];
}

export interface ClientProfile {
  clientProfileId: number;
  tenantId: number;
  clientId: number;
  dateOfBirth?: string; // ISO date string
  gender: string;
  address: string;
  city: string;
  country: string;
  preferences: string; // JSON string - parse as needed
  medicalInfo: string; // JSON string - parse as needed
  emergencyContact: string;
  emergencyPhone: string;
  allergies: string;
  specialRequirements: string;
  status: number;
  createdOn: string;
  createdBy: string;
  modifiedOn: string;
  modifiedBy: string;
}

export interface ClientNote {
  noteId: number;
  tenantId: number;
  clientId: number;
  note: string;
  noteType: 'General' | 'Medical' | 'Preference' | 'Alert';
  staffId: number;
  status: number;
  createdOn: string;
  createdBy: string;
  modifiedOn: string;
  modifiedBy: string;
  
  // Navigation properties (if populated by API)
  staffName?: string;
}

export interface ClientConsent {
  consentId: number;
  clientId: number;
  consentType: 'Medical' | 'Photography' | 'Marketing';
  isConsented: boolean;
  consentDate: string; // ISO date string
  consentDetails: string;
  witnessStaffId: string;
  status: number;
  createdOn: string;
  createdBy: string;
  modifiedOn: string;
  modifiedBy: string;
}

// Request/Response DTOs
export interface ClientCreateRequest {
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  vipStatus?: 'Regular' | 'VIP' | 'New';
}

export interface ClientUpdateRequest extends ClientCreateRequest {
  clientId: number;
  isActive?: boolean;
}

export interface ClientProfileUpdateRequest {
  clientProfileId?: number;
  clientId: number;
  dateOfBirth?: string;
  gender?: string;
  address?: string;
  city?: string;
  country?: string;
  preferences?: string;
  medicalInfo?: string;
  emergencyContact?: string;
  emergencyPhone?: string;
  allergies?: string;
  specialRequirements?: string;
}

export interface ClientNoteCreateRequest {
  clientId: number;
  note: string;
  noteType: 'General' | 'Medical' | 'Preference' | 'Alert';
}

export interface ClientSearchParams {
  searchTerm?: string;
  page?: number;
  size?: number;
  vipOnly?: boolean;
  newClientsOnly?: boolean;
  days?: number; // for new clients filter
}

// Paginated response (extends the API response pattern)
export interface PaginatedClientResponse {
  success: boolean;
  message: string;
  data: Client[];
  currentPage: number;
  pageSize: number;
  totalPages: number;
  totalCount: number;
  hasPrevious: boolean;
  hasNext: boolean;
  errors?: string[];
}

// Client statistics for dashboard/overview
export interface ClientStats {
  totalClients: number;
  vipClients: number;
  newClients: number;
  activeClients: number;
  totalRevenue: number;
  averageSpentPerClient: number;
}

// UI-specific interfaces for display
export interface ClientListItem {
  clientId: number;
  fullName: string; // firstName + lastName
  email: string;
  phone: string;
  vipStatus: 'Regular' | 'VIP' | 'New';
  lastVisit: string; // formatted date
  totalVisits: number;
  totalSpent: number;
  statusBadgeColor: string; // for UI styling
  isActive: boolean;
}

export interface ClientDetailView extends Client {
  fullName: string;
  formattedLastVisit: string;
  formattedCreatedDate: string;
  recentNotes: ClientNote[];
  upcomingBookings?: any[]; // Will be defined when booking interface is created
  visitHistory?: any[]; // Will be defined when visit interface is created
}

// Form validation interfaces
export interface ClientFormErrors {
  firstName?: string;
  lastName?: string;
  email?: string;
  phone?: string;
  general?: string;
}

export interface ClientProfileFormErrors {
  dateOfBirth?: string;
  gender?: string;
  address?: string;
  city?: string;
  country?: string;
  emergencyContact?: string;
  emergencyPhone?: string;
  general?: string;
}