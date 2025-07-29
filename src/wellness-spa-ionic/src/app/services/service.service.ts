import { Injectable } from '@angular/core';
import { Observable, map, BehaviorSubject } from 'rxjs';
import { ApiService } from './api.service';
import { CurrencyService } from './currency.service';
import { 
  Service, 
  ServiceCategory,
  ServiceType,
  ServiceCreateRequest, 
  ServiceUpdateRequest,
  ServiceCategoryCreateRequest,
  ServiceCategoryUpdateRequest,
  ServiceSearchParams,
  PaginatedServiceResponse,
  PaginatedServiceCategoryResponse,
  ServiceStats,
  ServiceListItem,
  ServiceDetailView,
  ServiceCategoryView
} from '../interfaces/service.interface';

@Injectable({
  providedIn: 'root'
})
export class ServiceService {
  private servicesSubject = new BehaviorSubject<Service[]>([]);
  public services$ = this.servicesSubject.asObservable();

  private categoriesSubject = new BehaviorSubject<ServiceCategory[]>([]);
  public categories$ = this.categoriesSubject.asObservable();

  constructor(
    private apiService: ApiService,
    private currencyService: CurrencyService
  ) {}

  // Core Service CRUD Operations
  getServices(page: number = 1, size: number = 10): Observable<PaginatedServiceResponse> {
    return this.apiService.get<any>(`/services?page=${page}&size=${size}`)
      .pipe(
        map(response => response as PaginatedServiceResponse)
      );
  }

  getActiveServices(): Observable<Service[]> {
    return this.apiService.get<any>('/services/active')
      .pipe(
        map(response => response.data as Service[])
      );
  }

  getService(id: number): Observable<Service> {
    return this.apiService.get<any>(`/services/${id}`)
      .pipe(
        map(response => response.data as Service)
      );
  }

  createService(serviceData: ServiceCreateRequest): Observable<Service> {
    return this.apiService.post<any>('/services', serviceData)
      .pipe(
        map(response => response.data as Service)
      );
  }

  updateService(id: number, serviceData: ServiceUpdateRequest): Observable<Service> {
    return this.apiService.put<any>(`/services/${id}`, serviceData)
      .pipe(
        map(response => response.data as Service)
      );
  }

  deleteService(id: number): Observable<any> {
    return this.apiService.delete(`/services/${id}`);
  }

  toggleServiceActive(id: number): Observable<Service> {
    return this.apiService.post<any>(`/services/${id}/toggle-active`, {})
      .pipe(
        map(response => response.data as Service)
      );
  }

  // Service Category CRUD Operations
  getServiceCategories(): Observable<ServiceCategory[]> {
    return this.apiService.get<any>('/services/categories')
      .pipe(
        map(response => response.data as ServiceCategory[])
      );
  }

  createServiceCategory(categoryData: ServiceCategoryCreateRequest): Observable<ServiceCategory> {
    return this.apiService.post<any>('/services/categories', categoryData)
      .pipe(
        map(response => response.data as ServiceCategory)
      );
  }

  updateServiceCategory(categoryId: number, categoryData: ServiceCategoryUpdateRequest): Observable<ServiceCategory> {
    return this.apiService.put<any>(`/services/categories/${categoryId}`, categoryData)
      .pipe(
        map(response => response.data as ServiceCategory)
      );
  }

  deleteServiceCategory(categoryId: number): Observable<void> {
    return this.apiService.delete<any>(`/services/categories/${categoryId}`)
      .pipe(
        map(() => void 0)
      );
  }

  // Convenience aliases for component usage
  createCategory(categoryData: ServiceCategoryCreateRequest): Observable<ServiceCategory> {
    return this.createServiceCategory(categoryData);
  }

  updateCategory(categoryId: number, categoryData: ServiceCategoryUpdateRequest): Observable<ServiceCategory> {
    return this.updateServiceCategory(categoryId, categoryData);
  }

  deleteCategory(categoryId: number): Observable<void> {
    return this.deleteServiceCategory(categoryId);
  }

  // Service Type methods
  getServiceTypes(): Observable<ServiceType[]> {
    return this.apiService.get<any>('/services/service-types')
      .pipe(
        map(response => response.data || [])
      );
  }

  createServiceType(serviceType: Partial<ServiceType>): Observable<ServiceType> {
    return this.apiService.post<any>('/services/service-types', serviceType)
      .pipe(
        map(response => response.data as ServiceType)
      );
  }

  updateServiceType(serviceTypeId: number, serviceType: Partial<ServiceType>): Observable<ServiceType> {
    return this.apiService.put<any>(`/services/service-types/${serviceTypeId}`, serviceType)
      .pipe(
        map(response => response.data as ServiceType)
      );
  }

  deleteServiceType(serviceTypeId: number): Observable<void> {
    return this.apiService.delete<any>(`/services/service-types/${serviceTypeId}`)
      .pipe(
        map(() => void 0)
      );
  }

  getServiceType(serviceTypeId: number): Observable<ServiceType> {
    return this.apiService.get<any>(`/services/service-types/${serviceTypeId}`)
      .pipe(
        map(response => response.data as ServiceType)
      );
  }

  getServicesByCategory(categoryId: number): Observable<Service[]> {
    return this.apiService.get<any>(`/services/category/${categoryId}`)
      .pipe(
        map(response => response.data as Service[])
      );
  }

  // Search and Filter Operations
  searchServices(params: ServiceSearchParams): Observable<PaginatedServiceResponse> {
    const queryParams = new URLSearchParams();
    
    if (params.searchTerm) queryParams.append('searchTerm', params.searchTerm);
    if (params.page) queryParams.append('page', params.page.toString());
    if (params.size) queryParams.append('size', params.size.toString());
    if (params.categoryId) queryParams.append('categoryId', params.categoryId.toString());
    if (params.serviceType) queryParams.append('serviceType', params.serviceType);
    if (params.activeOnly !== undefined) queryParams.append('activeOnly', params.activeOnly.toString());
    if (params.minPrice) queryParams.append('minPrice', params.minPrice.toString());
    if (params.maxPrice) queryParams.append('maxPrice', params.maxPrice.toString());
    if (params.maxDuration) queryParams.append('maxDuration', params.maxDuration.toString());

    const url = `/services/search${queryParams.toString() ? '?' + queryParams.toString() : ''}`;
    
    return this.apiService.get<any>(url)
      .pipe(
        map(response => response as PaginatedServiceResponse)
      );
  }

  getPopularServices(limit: number = 10): Observable<Service[]> {
    return this.apiService.get<any>(`/services/popular?limit=${limit}`)
      .pipe(
        map(response => response.data as Service[])
      );
  }

  // UI Helper Methods
  getServiceListItems(page: number = 1, size: number = 10): Observable<ServiceListItem[]> {
    return this.getServices(page, size).pipe(
      map(response => this.transformToListItems(response.data))
    );
  }

  getServiceDetailView(id: number): Observable<ServiceDetailView> {
    return this.getService(id).pipe(
      map(service => this.transformToDetailView(service))
    );
  }

  getCategoryView(categoryId: number): Observable<ServiceCategoryView> {
    return this.getServicesByCategory(categoryId).pipe(
      map(services => this.transformToCategoryView(services, categoryId))
    );
  }

  // Statistics and Analytics
  getServiceStats(): Observable<ServiceStats> {
    // This would typically come from a dedicated analytics endpoint
    // For now, we'll calculate from existing data
    return this.getActiveServices().pipe(
      map(services => this.calculateServiceStats(services))
    );
  }

  // State Management
  refreshServices(): void {
    this.getActiveServices().subscribe(
      services => this.servicesSubject.next(services)
    );
  }

  refreshCategories(): void {
    this.getServiceCategories().subscribe(
      categories => this.categoriesSubject.next(categories)
    );
  }

  // Private transformation methods
  transformToListItems(services: Service[]): ServiceListItem[] {
    return services.map(service => ({
      serviceId: service.serviceId,
      name: service.name,
      description: service.description,
      categoryName: service.category?.name || 'Uncategorized',
      price: service.price,
      duration: service.duration,
      formattedPrice: this.formatPrice(service.price),
      formattedDuration: this.formatDuration(service.duration),
      serviceType: service.serviceType,
      isActive: service.isActive,
      statusBadgeColor: service.isActive ? 'success' : 'medium',
      imageUrl: service.imageUrl,
      requiresResource: service.requiresResource,
      displayOrder: service.displayOrder
    }));
  }

  private transformToDetailView(service: Service): ServiceDetailView {
    return {
      ...service,
      categoryName: service.category?.name || 'Uncategorized',
      formattedPrice: this.formatPrice(service.price),
      formattedDuration: this.formatDuration(service.duration),
      formattedCreatedDate: this.formatDate(service.createdOn),
      formattedModifiedDate: this.formatDate(service.modifiedOn),
      assignedStaff: service.staffServices || [],
      requiredResources: service.serviceResources || []
    };
  }

  private transformToCategoryView(services: Service[], categoryId: number): ServiceCategoryView {
    const category = this.categoriesSubject.value.find(c => c.serviceCategoryId === categoryId);
    const activeServices = services.filter(s => s.isActive);
    const averagePrice = services.length > 0 
      ? services.reduce((sum, s) => sum + s.price, 0) / services.length 
      : 0;

    return {
      ...(category || {} as ServiceCategory),
      formattedCreatedDate: category ? this.formatDate(category.createdOn) : '',
      serviceCount: services.length,
      activeServiceCount: activeServices.length,
      services: services,
      averageServicePrice: averagePrice
    };
  }

  private calculateServiceStats(services: Service[]): ServiceStats {
    const activeServices = services.filter(s => s.isActive);
    const categories = [...new Set(services.map(s => s.serviceCategoryId))];
    const averagePrice = services.length > 0 
      ? services.reduce((sum, s) => sum + s.price, 0) / services.length 
      : 0;
    const averageDuration = services.length > 0 
      ? services.reduce((sum, s) => sum + s.duration, 0) / services.length 
      : 0;

    // Sort by some popularity metric (for now, just by creation date)
    const sortedServices = [...services].sort((a, b) => 
      new Date(b.createdOn).getTime() - new Date(a.createdOn).getTime()
    );

    return {
      totalServices: services.length,
      activeServices: activeServices.length,
      totalCategories: categories.length,
      popularServices: sortedServices.slice(0, 5),
      averagePrice: averagePrice,
      averageDuration: averageDuration,
      mostBookedService: sortedServices[0] || null,
      leastBookedService: sortedServices[sortedServices.length - 1] || null
    };
  }

  // Utility formatting methods
  public formatPrice(price: number): string {
    return this.currencyService.formatPrice(price);
  }

  public formatDuration(minutes: number): string {
    if (minutes < 60) {
      return `${minutes} min`;
    } else if (minutes === 60) {
      return '1 hour';
    } else if (minutes % 60 === 0) {
      return `${minutes / 60} hours`;
    } else {
      const hours = Math.floor(minutes / 60);
      const remainingMinutes = minutes % 60;
      return `${hours}h ${remainingMinutes}m`;
    }
  }

  private formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric'
    });
  }

  // Validation helpers
  validateServiceData(serviceData: ServiceCreateRequest | ServiceUpdateRequest): string[] {
    const errors: string[] = [];

    if (!serviceData.name || serviceData.name.trim().length < 2) {
      errors.push('Service name must be at least 2 characters long');
    }

    if (!serviceData.description || serviceData.description.trim().length < 10) {
      errors.push('Service description must be at least 10 characters long');
    }

    if (!serviceData.categoryId || serviceData.categoryId <= 0) {
      errors.push('Please select a valid service category');
    }

    if (!serviceData.duration || serviceData.duration <= 0) {
      errors.push('Service duration must be greater than 0 minutes');
    }

    if (!serviceData.price || serviceData.price <= 0) {
      errors.push('Service price must be greater than $0');
    }

    if (!serviceData.serviceType || serviceData.serviceType.trim().length === 0) {
      errors.push('Please specify a service type');
    }

    return errors;
  }

  validateCategoryData(categoryData: ServiceCategoryCreateRequest | ServiceCategoryUpdateRequest): string[] {
    const errors: string[] = [];

    if (!categoryData.name || categoryData.name.trim().length < 2) {
      errors.push('Category name must be at least 2 characters long');
    }

    if (!categoryData.description || categoryData.description.trim().length < 5) {
      errors.push('Category description must be at least 5 characters long');
    }

    return errors;
  }
}