import { Injectable } from '@angular/core';
import { Observable, map, BehaviorSubject, of } from 'rxjs';
import { ApiService } from './api.service';
import { CurrencyService } from './currency.service';
import { 
  Staff, 
  StaffAvailability,
  StaffService as StaffServiceEntity,
  StaffPerformance,
  StaffStats,
  StaffListItem,
  StaffDetailView,
  CreateStaffRequest,
  UpdateStaffRequest,
  StaffFilters,
  StaffFormData,
  StaffAvailabilityFormData
} from '../interfaces/staff.interface';

export interface PaginatedStaffResponse {
  data: Staff[];
  totalCount: number;
  pageSize: number;
  currentPage: number;
  totalPages: number;
}

@Injectable({
  providedIn: 'root'
})
export class StaffService {
  private staffSubject = new BehaviorSubject<Staff[]>([]);
  public staff$ = this.staffSubject.asObservable();

  private statsSubject = new BehaviorSubject<StaffStats>({
    totalStaff: 0,
    activeStaff: 0,
    availableNow: 0,
    averageRating: 0,
    totalRevenue: 0,
    averageHourlyRate: 0
  });
  public stats$ = this.statsSubject.asObservable();

  constructor(private apiService: ApiService, private currencyService: CurrencyService) {}

  // Core Staff CRUD Operations
  getStaff(page: number = 1, size: number = 10): Observable<PaginatedStaffResponse> {
    return this.apiService.get<any>(`/staff?page=${page}&size=${size}`)
      .pipe(
        map(response => {
          const staffList = this.transformStaffList(response.data || response || []);
          this.staffSubject.next(staffList);
          return {
            data: staffList,
            totalCount: staffList.length,
            pageSize: size,
            currentPage: page,
            totalPages: Math.ceil(staffList.length / size)
          } as PaginatedStaffResponse;
        })
      );
  }

  getActiveStaff(): Observable<Staff[]> {
    return this.apiService.get<any>('/staff/active')
      .pipe(
        map(response => {
          const staffList = this.transformStaffList(response.data || []);
          return staffList;
        })
      );
  }

  getStaffById(id: number): Observable<Staff> {
    return this.apiService.get<any>(`/staff/${id}`)
      .pipe(
        map(response => this.transformStaffItem(response.data))
      );
  }

  createStaff(staffData: CreateStaffRequest): Observable<Staff> {
    // Don't double-stringify if it's already a string
    const payload = {
      ...staffData,
      specialties: typeof staffData.specialties === 'string' 
        ? staffData.specialties 
        : JSON.stringify(staffData.specialties || [])
    };

    return this.apiService.post<any>('/staff', payload)
      .pipe(
        map(response => this.transformStaffItem(response.data))
      );
  }

  updateStaff(id: number, staffData: UpdateStaffRequest): Observable<Staff> {
    // Don't double-stringify if it's already a string
    const payload = {
      ...staffData,
      specialties: typeof staffData.specialties === 'string' 
        ? staffData.specialties 
        : JSON.stringify(staffData.specialties || [])
    };

    return this.apiService.put<any>(`/staff/${id}`, payload)
      .pipe(
        map(response => this.transformStaffItem(response.data))
      );
  }

  deleteStaff(id: number): Observable<boolean> {
    return this.apiService.delete<any>(`/staff/${id}`)
      .pipe(
        map(response => response.success)
      );
  }

  toggleStaffActive(id: number): Observable<Staff> {
    return this.apiService.post<any>(`/staff/${id}/toggle-active`, {})
      .pipe(
        map(response => this.transformStaffItem(response.data))
      );
  }

  // Staff Search and Filtering
  searchStaff(searchTerm: string): Observable<Staff[]> {
    return this.apiService.get<any>(`/staff/search?searchTerm=${encodeURIComponent(searchTerm)}`)
      .pipe(
        map(response => this.transformStaffList(response.data || []))
      );
  }

  getStaffByService(serviceId: number): Observable<Staff[]> {
    return this.apiService.get<any>(`/staff/service/${serviceId}`)
      .pipe(
        map(response => this.transformStaffList(response.data || []))
      );
  }

  // Staff Schedule and Availability
  getStaffSchedule(staffId: number): Observable<StaffAvailability[]> {
    return this.apiService.get<any>(`/staff/${staffId}/schedule`)
      .pipe(
        map(response => response.data || [])
      );
  }

  updateStaffSchedule(staffId: number, availability: StaffAvailability): Observable<StaffAvailability> {
    return this.apiService.put<any>(`/staff/${staffId}/schedule`, availability)
      .pipe(
        map(response => response.data)
      );
  }

  // Bulk update staff schedule
  updateStaffScheduleBulk(staffId: number, availabilityList: StaffAvailability[]): Observable<StaffAvailability[]> {
    return this.apiService.put<any>(`/staff/${staffId}/schedule/bulk`, { schedules: availabilityList })
      .pipe(
        map(response => response.data || response)
      );
  }

  // Staff Services Management
  getStaffServices(staffId: number): Observable<StaffServiceEntity[]> {
    return this.apiService.get<any>(`/staff/${staffId}/services`)
      .pipe(
        map(response => response.data || [])
      );
  }

  assignServiceToStaff(staffId: number, serviceId: number): Observable<boolean> {
    return this.apiService.post<any>(`/staff/${staffId}/services`, serviceId)
      .pipe(
        map(response => response.success)
      );
  }

  removeServiceFromStaff(staffId: number, serviceId: number): Observable<boolean> {
    return this.apiService.delete<any>(`/staff/${staffId}/services/${serviceId}`)
      .pipe(
        map(response => response.success)
      );
  }

  // Performance Analytics
  getStaffPerformance(staffId: number, startDate?: string, endDate?: string): Observable<StaffPerformance> {
    let url = `/staff/${staffId}/performance`;
    const params = [];
    if (startDate) params.push(`startDate=${startDate}`);
    if (endDate) params.push(`endDate=${endDate}`);
    if (params.length > 0) url += `?${params.join('&')}`;

    return this.apiService.get<any>(url)
      .pipe(
        map(response => response.data)
      );
  }

  // Statistics
  getStaffStats(): Observable<StaffStats> {
    // For now, calculate stats from current staff data
    // In the future, this could be a dedicated endpoint
    return this.staff$.pipe(
      map(staffList => {
        const totalStaff = staffList.length;
        const activeStaff = staffList.filter(s => s.isActive).length;
        const totalHourlyRate = staffList.reduce((sum, s) => sum + s.hourlyRate, 0);
        const averageHourlyRate = totalStaff > 0 ? totalHourlyRate / totalStaff : 0;

        const stats: StaffStats = {
          totalStaff,
          activeStaff,
          availableNow: activeStaff, // Simplified for now
          averageRating: 4.5, // Placeholder
          totalRevenue: 0, // Would need booking data
          averageHourlyRate
        };

        this.statsSubject.next(stats);
        return stats;
      })
    );
  }

  // Utility Methods
  private transformStaffList(staffArray: any[]): Staff[] {
    return staffArray.map(staff => this.transformStaffItem(staff));
  }

  private transformStaffItem(staff: any): Staff {
    return {
      ...staff,
      fullName: `${staff.firstName} ${staff.lastName}`,
      initials: this.generateInitials(staff.firstName, staff.lastName),
      specialties: staff.specialties || '[]'
    };
  }

  private generateInitials(firstName: string, lastName: string): string {
    return `${firstName?.charAt(0) || ''}${lastName?.charAt(0) || ''}`.toUpperCase();
  }

  // Transform methods for UI
  transformToListItem(staff: Staff): StaffListItem {
    let specialtiesArray: string[] = [];
    try {
      specialtiesArray = JSON.parse(staff.specialties || '[]');
    } catch {
      specialtiesArray = [];
    }

    return {
      staffId: staff.staffId,
      fullName: staff.fullName || `${staff.firstName} ${staff.lastName}`,
      initials: staff.initials || this.generateInitials(staff.firstName, staff.lastName),
      title: staff.title,
      email: staff.email,
      phone: staff.phone,
      specialties: specialtiesArray,
      isActive: staff.isActive,
      isAvailable: true, // Would need real-time availability check
      imageUrl: staff.imageUrl,
      hourlyRate: staff.hourlyRate,
      hireDate: staff.hireDate,
      totalServices: 0, // Would need service count
      averageRating: 4.5, // Placeholder
      selected: staff.selected || false
    };
  }

  transformToDetailView(staff: Staff): StaffDetailView {
    let specialtiesArray: string[] = [];
    try {
      specialtiesArray = JSON.parse(staff.specialties || '[]');
    } catch {
      specialtiesArray = [];
    }

    return {
      ...staff,
      specialtiesArray,
      formattedHireDate: new Date(staff.hireDate).toLocaleDateString(),
      formattedHourlyRate: `${this.currencyService.formatPrice(staff.hourlyRate)}/hr`,
      workingHours: 'Mon-Fri 9AM-5PM', // Would need actual schedule
      totalClients: 0, // Would need client data
      monthlyRevenue: 0, // Would need booking data
      utilizationRate: 85, // Placeholder
      rating: 4.5 // Placeholder
    };
  }

  transformToFormData(staff: Staff): StaffFormData {
    let specialtiesArray: string[] = [];
    try {
      specialtiesArray = JSON.parse(staff.specialties || '[]');
    } catch {
      specialtiesArray = [];
    }

    return {
      firstName: staff.firstName,
      lastName: staff.lastName,
      email: staff.email,
      phone: staff.phone,
      title: staff.title,
      bio: staff.bio,
      specialties: specialtiesArray,
      hourlyRate: staff.hourlyRate,
      commissionRate: staff.commissionRate,
      hireDate: staff.hireDate,
      imageUrl: staff.imageUrl
    };
  }

  // Helper methods for form validation
  validateEmail(email: string): boolean {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
  }

  validatePhone(phone: string): boolean {
    const phoneRegex = /^(\+234|0)[789]\d{9}$/;
    return phoneRegex.test(phone);
  }

  validateHourlyRate(rate: number): boolean {
    return rate > 0 && rate <= 1000; // Reasonable range
  }

  validateCommissionRate(rate: number): boolean {
    return rate >= 0 && rate <= 100; // Percentage
  }

  // Filter methods
  applyFilters(staff: Staff[], filters: StaffFilters): Staff[] {
    return staff.filter(staffMember => {
      // Search term filter
      if (filters.searchTerm) {
        const searchLower = filters.searchTerm.toLowerCase();
        const matchesSearch = 
          staffMember.firstName.toLowerCase().includes(searchLower) ||
          staffMember.lastName.toLowerCase().includes(searchLower) ||
          staffMember.email.toLowerCase().includes(searchLower) ||
          staffMember.title.toLowerCase().includes(searchLower);
        if (!matchesSearch) return false;
      }

      // Role/Title filter
      if (filters.role && filters.role !== 'all') {
        if (!staffMember.title.toLowerCase().includes(filters.role.toLowerCase())) {
          return false;
        }
      }

      // Active status filter
      if (filters.isActive !== null) {
        if (staffMember.isActive !== filters.isActive) return false;
      }

      // Specialties filter
      if (filters.specialties.length > 0) {
        let staffSpecialties: string[] = [];
        try {
          staffSpecialties = JSON.parse(staffMember.specialties || '[]');
        } catch {
          staffSpecialties = [];
        }
        
        const hasMatchingSpecialty = filters.specialties.some(specialty =>
          staffSpecialties.some(staffSpecialty => 
            staffSpecialty.toLowerCase().includes(specialty.toLowerCase())
          )
        );
        if (!hasMatchingSpecialty) return false;
      }

      return true;
    });
  }

  // Sort methods
  sortStaff(staff: Staff[], field: string, direction: 'asc' | 'desc'): Staff[] {
    return [...staff].sort((a, b) => {
      let aValue: any;
      let bValue: any;

      switch (field) {
        case 'name':
          aValue = `${a.firstName} ${a.lastName}`.toLowerCase();
          bValue = `${b.firstName} ${b.lastName}`.toLowerCase();
          break;
        case 'title':
          aValue = a.title.toLowerCase();
          bValue = b.title.toLowerCase();
          break;
        case 'hireDate':
          aValue = new Date(a.hireDate).getTime();
          bValue = new Date(b.hireDate).getTime();
          break;
        case 'hourlyRate':
          aValue = a.hourlyRate;
          bValue = b.hourlyRate;
          break;
        default:
          return 0;
      }

      if (aValue < bValue) return direction === 'asc' ? -1 : 1;
      if (aValue > bValue) return direction === 'asc' ? 1 : -1;
      return 0;
    });
  }
}