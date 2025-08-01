export interface Staff {
  staffId: number;
  tenantId: number;
  userId?: number;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  title: string;
  bio: string;
  specialties: string; // JSON array of specialties
  imageUrl: string;
  isActive: boolean;
  hourlyRate: number;
  commissionRate: number; // Percentage
  hireDate: string; // ISO date string
  
  // Audit fields
  status: number;
  createdOn: string;
  createdBy: string;
  modifiedOn: string;
  modifiedBy: string;
  
  // Navigation properties (for API responses)
  availability?: StaffAvailability[];
  staffServices?: StaffService[];
  
  // Computed properties for UI
  fullName?: string;
  initials?: string;
  selected?: boolean;
}

export interface StaffAvailability {
  availabilityId: number;
  staffId: number;
  dayOfWeek: number; // 0 = Sunday, 1 = Monday, etc.
  startTime: string; // HH:mm format
  endTime: string; // HH:mm format
  isAvailable: boolean;
  specificDate?: string; // ISO date string for specific date overrides
  notes: string;
  
  // Audit fields
  status: number;
  createdOn: string;
  createdBy: string;
  modifiedOn: string;
  modifiedBy: string;
}

export interface StaffService {
  staffServiceId: number;
  staffId: number;
  serviceId: number;
  tenantId: number;
  serviceName?: string; // For display purposes
  
  // Audit fields
  status: number;
  createdOn: string;
  createdBy: string;
  modifiedOn: string;
  modifiedBy: string;
}

export interface StaffPerformance {
  staffId: number;
  period: {
    start: string;
    end: string;
  };
  totalBookings: number;
  completedServices: number;
  revenue: number;
  averageRating: number;
  clientRetentionRate: number;
}

export interface StaffStats {
  totalStaff: number;
  activeStaff: number;
  availableNow: number;
  averageRating: number;
  totalRevenue: number;
  averageHourlyRate: number;
  totalBookings?: number;
  completionRate?: number;
}

export interface StaffListItem {
  staffId: number;
  fullName: string;
  initials: string;
  title: string;
  email: string;
  phone: string;
  specialties: string[];
  isActive: boolean;
  isAvailable: boolean;
  imageUrl: string;
  hourlyRate: number;
  hireDate: string;
  totalServices: number;
  averageRating: number;
  selected?: boolean;
}

export interface StaffDetailView extends Staff {
  specialtiesArray: string[];
  formattedHireDate: string;
  formattedHourlyRate: string;
  workingHours: string;
  totalClients: number;
  monthlyRevenue: number;
  utilizationRate: number;
  rating: number;
}

export interface CreateStaffRequest {
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  title: string;
  bio?: string;
  specialties?: string;
  imageUrl?: string;
  hourlyRate: number;
  commissionRate?: number;
  hireDate: string;
}

export interface UpdateStaffRequest extends CreateStaffRequest {
  staffId: number;
  isActive: boolean;
}

export interface StaffFilters {
  searchTerm: string;
  role: string;
  serviceId: number | null;
  availability: 'all' | 'available' | 'busy' | 'off';
  specialties: string[];
  isActive: boolean | null;
}

export interface StaffSortOptions {
  field: 'name' | 'title' | 'hireDate' | 'hourlyRate' | 'rating';
  direction: 'asc' | 'desc';
}

// Utility types for transformations
export interface StaffFormData {
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  title: string;
  bio: string;
  specialties: string[];
  hourlyRate: number;
  commissionRate: number;
  hireDate: string;
  imageUrl: string;
}

export interface StaffAvailabilityFormData {
  [key: string]: {
    isAvailable: boolean;
    startTime: string;
    endTime: string;
    notes: string;
  };
}

export interface StaffSchedule {
  scheduleId: number;
  staffId: number;
  mondayStartTime?: string;
  mondayEndTime?: string;
  tuesdayStartTime?: string;
  tuesdayEndTime?: string;
  wednesdayStartTime?: string;
  wednesdayEndTime?: string;
  thursdayStartTime?: string;
  thursdayEndTime?: string;
  fridayStartTime?: string;
  fridayEndTime?: string;
  saturdayStartTime?: string;
  saturdayEndTime?: string;
  sundayStartTime?: string;
  sundayEndTime?: string;
  notes?: string;
  isActive: boolean;
  
  // Audit fields
  status: number;
  createdOn: string;
  createdBy: string;
  modifiedOn: string;
  modifiedBy: string;
}