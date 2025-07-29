// Service Management Interface Definitions
// Following the existing API response patterns and backend Service entity

export interface Service {
  serviceId: number;
  tenantId: number;
  serviceCategoryId: number;
  name: string;
  description: string;
  duration: number; // In minutes
  price: number;
  imageUrl: string;
  isActive: boolean;
  requiresResource: boolean;
  serviceType: string; // massage, facial, therapy, etc.
  displayOrder: number;
  status: number;
  createdOn: string; // ISO date string
  createdBy: string;
  modifiedOn: string; // ISO date string
  modifiedBy: string;
  
  // Optional navigation properties (populated by API)
  category?: ServiceCategory;
  staffServices?: StaffService[];
  serviceResources?: ServiceResource[];
}

export interface ServiceCategory {
  serviceCategoryId: number;
  tenantId: number;
  name: string;
  description: string;
  imageUrl: string;
  displayOrder: number;
  isActive: boolean;
  status: number;
  createdOn: string;
  createdBy: string;
  modifiedOn: string;
  modifiedBy: string;
}

export interface ServiceType {
  serviceTypeId: number;
  tenantId: number;
  name: string;
  description: string;
  displayOrder: number;
  isActive: boolean;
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
  specialization: string;
  commissionRate: number;
  isPreferred: boolean;
  status: number;
  createdOn: string;
  createdBy: string;
  modifiedOn: string;
  modifiedBy: string;
  
  // Navigation properties (if populated by API)
  staffName?: string;
  serviceName?: string;
}

export interface ServiceResource {
  serviceResourceId: number;
  serviceId: number;
  resourceId: number;
  isRequired: boolean;
  quantity: number;
  status: number;
  createdOn: string;
  createdBy: string;
  modifiedOn: string;
  modifiedBy: string;
  
  // Navigation properties (if populated by API)
  resourceName?: string;
  resourceType?: string;
}

// Request/Response DTOs
export interface ServiceCreateRequest {
  categoryId: number;
  name: string;
  description: string;
  duration: number;
  price: number;
  imageUrl?: string;
  requiresResource?: boolean;
  serviceType: string;
  displayOrder?: number;
}

export interface ServiceUpdateRequest extends ServiceCreateRequest {
  serviceId: number;
  isActive?: boolean;
}

export interface ServiceCategoryCreateRequest {
  name: string;
  description: string;
  imageUrl?: string;
  displayOrder?: number;
}

export interface ServiceCategoryUpdateRequest extends ServiceCategoryCreateRequest {
  categoryId: number;
  isActive?: boolean;
}

export interface ServiceSearchParams {
  searchTerm?: string;
  page?: number;
  size?: number;
  categoryId?: number;
  serviceType?: string;
  activeOnly?: boolean;
  minPrice?: number;
  maxPrice?: number;
  maxDuration?: number;
}

// Paginated response (extends the API response pattern)
export interface PaginatedServiceResponse {
  success: boolean;
  message: string;
  data: Service[];
  currentPage: number;
  pageSize: number;
  totalPages: number;
  totalCount: number;
  hasPrevious: boolean;
  hasNext: boolean;
  errors?: string[];
}

export interface PaginatedServiceCategoryResponse {
  success: boolean;
  message: string;
  data: ServiceCategory[];
  currentPage: number;
  pageSize: number;
  totalPages: number;
  totalCount: number;
  hasPrevious: boolean;
  hasNext: boolean;
  errors?: string[];
}

// Service statistics for dashboard/overview
export interface ServiceStats {
  totalServices: number;
  activeServices: number;
  totalCategories: number;
  popularServices: Service[];
  averagePrice: number;
  averageDuration: number;
  mostBookedService: Service | null;
  leastBookedService: Service | null;
}

// UI-specific interfaces for display
export interface ServiceListItem {
  serviceId: number;
  name: string;
  description: string;
  categoryName: string;
  price: number;
  duration: number;
  formattedPrice: string; // e.g., "$50.00"
  formattedDuration: string; // e.g., "60 min"
  serviceType: string;
  isActive: boolean;
  statusBadgeColor: string; // for UI styling
  imageUrl?: string;
  requiresResource: boolean;
  displayOrder: number;
}

export interface ServiceDetailView extends Service {
  categoryName: string;
  formattedPrice: string;
  formattedDuration: string;
  formattedCreatedDate: string;
  formattedModifiedDate: string;
  assignedStaff: StaffService[];
  requiredResources: ServiceResource[];
  upcomingBookings?: any[]; // Will be defined when booking interface is created
  bookingHistory?: any[]; // Will be defined when booking interface is created
  popularityRank?: number;
  averageRating?: number;
  totalBookings?: number;
}

export interface ServiceCategoryView extends ServiceCategory {
  formattedCreatedDate: string;
  serviceCount: number;
  activeServiceCount: number;
  services: Service[];
  averageServicePrice: number;
  totalRevenue?: number;
}

// Form validation interfaces
export interface ServiceFormErrors {
  name?: string;
  description?: string;
  categoryId?: string;
  duration?: string;
  price?: string;
  serviceType?: string;
  imageUrl?: string;
  general?: string;
}

export interface ServiceCategoryFormErrors {
  name?: string;
  description?: string;
  imageUrl?: string;
  displayOrder?: string;
  general?: string;
}

// Filter and sorting options
export interface ServiceFilterOptions {
  categories: ServiceCategory[];
  serviceTypes: string[];
  priceRanges: { label: string; min: number; max: number }[];
  durationRanges: { label: string; min: number; max: number }[];
}

export interface ServiceSortOption {
  value: string;
  label: string;
  field: keyof Service;
  direction: 'asc' | 'desc';
}

// Constants for UI
export const SERVICE_TYPES = [
  'Massage',
  'Facial',
  'Body Treatment',
  'Therapy',
  'Wellness',
  'Beauty',
  'Spa Package',
  'Consultation',
  'Other'
] as const;

export const DURATION_OPTIONS = [
  { value: 15, label: '15 minutes' },
  { value: 30, label: '30 minutes' },
  { value: 45, label: '45 minutes' },
  { value: 60, label: '1 hour' },
  { value: 90, label: '1.5 hours' },
  { value: 120, label: '2 hours' },
  { value: 150, label: '2.5 hours' },
  { value: 180, label: '3 hours' },
] as const;

export const PRICE_RANGES = [
  { label: 'Under $50', min: 0, max: 50 },
  { label: '$50 - $100', min: 50, max: 100 },
  { label: '$100 - $200', min: 100, max: 200 },
  { label: '$200 - $500', min: 200, max: 500 },
  { label: 'Over $500', min: 500, max: Infinity },
] as const;

export const SERVICE_SORT_OPTIONS: ServiceSortOption[] = [
  { value: 'name_asc', label: 'Name A-Z', field: 'name', direction: 'asc' },
  { value: 'name_desc', label: 'Name Z-A', field: 'name', direction: 'desc' },
  { value: 'price_asc', label: 'Price Low-High', field: 'price', direction: 'asc' },
  { value: 'price_desc', label: 'Price High-Low', field: 'price', direction: 'desc' },
  { value: 'duration_asc', label: 'Duration Short-Long', field: 'duration', direction: 'asc' },
  { value: 'duration_desc', label: 'Duration Long-Short', field: 'duration', direction: 'desc' },
  { value: 'created_desc', label: 'Newest First', field: 'createdOn', direction: 'desc' },
  { value: 'created_asc', label: 'Oldest First', field: 'createdOn', direction: 'asc' },
];