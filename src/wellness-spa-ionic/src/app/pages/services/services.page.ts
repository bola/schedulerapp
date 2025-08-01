import { Component, OnInit, OnDestroy } from '@angular/core';
import { LoadingController, ToastController, ModalController, AlertController } from '@ionic/angular';
import { Subject, takeUntil, debounceTime, distinctUntilChanged, BehaviorSubject, Observable } from 'rxjs';
import { ServiceService } from '../../services/service.service';
import { ServiceFormModalComponent } from '../../components/service-form-modal/service-form-modal.component';
import { 
  Service, 
  ServiceCategory,
  ServiceType,
  ServiceListItem, 
  ServiceSearchParams,
  SERVICE_SORT_OPTIONS,
  PRICE_RANGES,
  ServiceFormErrors 
} from '../../interfaces/service.interface';

@Component({
  selector: 'app-services',
  templateUrl: './services.page.html',
  styleUrls: ['./services.page.scss'],
  standalone: false
})
export class ServicesPage implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  // Data properties
  private servicesSubject = new BehaviorSubject<ServiceListItem[]>([]);
  private categoriesSubject = new BehaviorSubject<ServiceCategory[]>([]);
  
  services$ = this.servicesSubject.asObservable();
  categories$ = this.categoriesSubject.asObservable();
  
  services: ServiceListItem[] = [];
  categories: ServiceCategory[] = [];
  totalCount = 0;
  totalServices = 0;
  totalPages = 0;
  currentPage = 1;
  pageSize = 10;
  loading = false;

  // Search and filter properties
  searchQuery = '';
  searchTerm = '';
  selectedCategory: number | null = null;
  selectedServiceType = '';
  selectedPriceRange: any = null;
  activeOnly = true;
  sortBy = 'name_asc';
  sortOption = 'name_asc';

  // Stats
  serviceStats = {
    totalServices: 0,
    activeServices: 0,
    totalCategories: 0,
    avgPrice: 0
  };

  // UI state properties
  showFilters = false;
  isSearchVisible = false;
  isFilterVisible = false;
  selectedServices: number[] = [];
  viewMode: 'list' | 'grid' = 'list';
  
  // Filter properties for template
  filters = {
    categoryId: '',
    serviceType: '',
    priceRange: ''
  };

  // Constants for template
  serviceTypes: ServiceType[] = [];
  sortOptions = SERVICE_SORT_OPTIONS;
  priceRanges = PRICE_RANGES;

  // Search subject for debounced search
  private searchSubject = new Subject<string>();

  constructor(
    private serviceService: ServiceService,
    private loadingController: LoadingController,
    private toastController: ToastController,
    private modalController: ModalController,
    private alertController: AlertController
  ) {
    // Setup debounced search
    this.searchSubject.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      takeUntil(this.destroy$)
    ).subscribe(searchTerm => {
      this.searchTerm = searchTerm;
      this.loadServices();
    });
  }

  ngOnInit() {
    this.loadInitialData();
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }

  // Data loading methods
  async loadInitialData() {
    await this.loadCategories();
    await this.loadServiceTypes();
    await this.loadServices();
  }

  async loadCategories() {
    try {
      this.categories = await this.serviceService.getServiceCategories().toPromise() || [];
      this.categoriesSubject.next(this.categories);
    } catch (error) {
      console.error('Error loading categories:', error);
      this.showToast('Failed to load service categories', 'danger');
    }
  }

  async loadServiceTypes() {
    try {
      this.serviceTypes = await this.serviceService.getServiceTypes().toPromise() || [];
    } catch (error) {
      console.error('Error loading service types:', error);
      this.showToast('Failed to load service types', 'danger');
    }
  }

  async loadServices(showLoading = true) {
    if (showLoading) {
      this.loading = true;
    }

    try {
      let response;
      
      // If we have a search term, use the search endpoint
      if (this.searchTerm && this.searchTerm.trim()) {
        const searchParams: ServiceSearchParams = {
          searchTerm: this.searchTerm,
          page: this.currentPage,
          size: this.pageSize,
          categoryId: this.selectedCategory || undefined,
          serviceType: this.selectedServiceType || undefined,
          activeOnly: this.activeOnly,
          minPrice: this.selectedPriceRange?.min,
          maxPrice: this.selectedPriceRange?.max === Infinity ? undefined : this.selectedPriceRange?.max
        };
        response = await this.serviceService.searchServices(searchParams).toPromise();
      } else {
        // Otherwise, use the basic services endpoint
        response = await this.serviceService.getServices(this.currentPage, this.pageSize).toPromise();
      }
      
      if (response) {
        this.services = this.serviceService.transformToListItems(response.data);
        this.totalCount = response.totalCount;
        this.totalServices = response.totalCount;
        this.totalPages = Math.ceil(this.totalCount / this.pageSize);
        this.servicesSubject.next(this.services);
        
        // Update stats
        this.updateStats();
      }
    } catch (error) {
      console.error('Error loading services:', error);
      this.showToast('Failed to load services', 'danger');
    } finally {
      this.loading = false;
    }
  }

  private updateStats() {
    const activeServices = this.services.filter(s => s.isActive).length;
    const totalPrice = this.services.reduce((sum, s) => sum + s.price, 0);
    const avgPrice = this.services.length > 0 ? totalPrice / this.services.length : 0;

    this.serviceStats = {
      totalServices: this.totalServices,
      activeServices: activeServices,
      totalCategories: this.categories.length,
      avgPrice: avgPrice
    };
  }

  // Search and filter methods
  onSearchInput(event: any) {
    const searchTerm = event.target.value;
    this.searchSubject.next(searchTerm);
  }

  clearSearch() {
    this.searchTerm = '';
    this.searchSubject.next('');
  }

  onCategoryChange(event: any) {
    this.selectedCategory = event.detail.value === 'all' ? null : parseInt(event.detail.value);
    this.currentPage = 1;
    this.loadServices();
  }

  onServiceTypeChange(event: any) {
    this.selectedServiceType = event.detail.value === 'all' ? '' : event.detail.value;
    this.currentPage = 1;
    this.loadServices();
  }

  onPriceRangeChange(event: any) {
    const selectedRange = event.detail.value;
    this.selectedPriceRange = selectedRange === 'all' ? null : 
      this.priceRanges.find(range => range.label === selectedRange);
    this.currentPage = 1;
    this.loadServices();
  }

  onSortChange(event: any) {
    this.sortOption = event.detail.value;
    this.loadServices();
  }

  toggleActiveOnly() {
    this.activeOnly = !this.activeOnly;
    this.currentPage = 1;
    this.loadServices();
  }

  clearFilters() {
    this.selectedCategory = null;
    this.selectedServiceType = '';
    this.selectedPriceRange = null;
    this.activeOnly = true;
    this.sortOption = 'name_asc';
    this.searchTerm = '';
    this.currentPage = 1;
    this.loadServices();
  }

  // UI toggle methods
  toggleSearch() {
    this.isSearchVisible = !this.isSearchVisible;
    if (!this.isSearchVisible) {
      this.clearSearch();
    }
  }

  toggleFilter() {
    this.isFilterVisible = !this.isFilterVisible;
  }

  toggleViewMode() {
    this.viewMode = this.viewMode === 'list' ? 'grid' : 'list';
  }

  // Pagination methods
  loadMore(event: any) {
    this.currentPage++;
    // Note: This would need to be modified to append results for infinite scroll
    // For now, it just loads the next page
    this.loadServices(false).then(() => {
      event.target.complete();
    });
  }

  goToPage(page: number) {
    this.currentPage = page;
    this.loadServices();
  }

  // Service action methods
  async viewService(service: ServiceListItem) {
    // For now, this opens the edit modal in view-only mode
    // In the future, this could be a dedicated detail view
    const modal = await this.modalController.create({
      component: ServiceFormModalComponent,
      componentProps: {
        service: service,
        isEditMode: false,
        isViewMode: true
      }
    });

    return await modal.present();
  }

  async editService(service: ServiceListItem) {
    const modal = await this.modalController.create({
      component: ServiceFormModalComponent,
      componentProps: {
        service: service,
        isEditMode: true
      }
    });

    modal.onDidDismiss().then((result) => {
      if (result.data && result.data.success && result.data.refresh) {
        this.loadServices();
      }
    });

    return await modal.present();
  }

  async deleteService(service: ServiceListItem) {
    const alert = await this.alertController.create({
      header: 'Confirm Delete',
      message: `Are you sure you want to delete "${service.name}"?`,
      buttons: [
        {
          text: 'Cancel',
          role: 'cancel'
        },
        {
          text: 'Delete',
          role: 'destructive',
          handler: async () => {
            await this.performDeleteService(service.serviceId);
          }
        }
      ]
    });

    await alert.present();
  }

  private async performDeleteService(serviceId: number) {
    const loading = await this.loadingController.create({
      message: 'Deleting service...'
    });
    await loading.present();

    try {
      await this.serviceService.deleteService(serviceId).toPromise();
      this.showToast('Service deleted successfully', 'success');
      this.loadServices();
    } catch (error) {
      console.error('Error deleting service:', error);
      this.showToast('Failed to delete service', 'danger');
    } finally {
      loading.dismiss();
    }
  }

  async toggleServiceStatus(service: ServiceListItem) {
    const loading = await this.loadingController.create({
      message: `${service.isActive ? 'Deactivating' : 'Activating'} service...`
    });
    await loading.present();

    try {
      await this.serviceService.toggleServiceActive(service.serviceId).toPromise();
      const action = service.isActive ? 'deactivated' : 'activated';
      this.showToast(`Service ${action} successfully`, 'success');
      this.loadServices();
    } catch (error) {
      console.error('Error toggling service status:', error);
      this.showToast('Failed to update service status', 'danger');
    } finally {
      loading.dismiss();
    }
  }

  async createNewService() {
    const modal = await this.modalController.create({
      component: ServiceFormModalComponent,
      componentProps: {
        isEditMode: false
      }
    });

    modal.onDidDismiss().then((result) => {
      if (result.data && result.data.success && result.data.refresh) {
        this.loadServices();
      }
    });

    return await modal.present();
  }

  // Selection methods for bulk actions
  toggleServiceSelection(serviceId: number) {
    const index = this.selectedServices.indexOf(serviceId);
    if (index > -1) {
      this.selectedServices.splice(index, 1);
    } else {
      this.selectedServices.push(serviceId);
    }
  }

  selectAllServices() {
    this.selectedServices = this.services.map(s => s.serviceId);
  }

  clearSelection() {
    this.selectedServices = [];
  }

  isServiceSelected(serviceId: number): boolean {
    return this.selectedServices.includes(serviceId);
  }

  // Bulk actions
  async bulkActivateServices() {
    if (this.selectedServices.length === 0) return;
    
    const loading = await this.loadingController.create({
      message: 'Activating services...'
    });
    await loading.present();

    try {
      // Note: This would need a bulk update API endpoint
      // For now, we'll update them one by one
      for (const serviceId of this.selectedServices) {
        await this.serviceService.toggleServiceActive(serviceId).toPromise();
      }
      
      this.showToast(`${this.selectedServices.length} services activated`, 'success');
      this.clearSelection();
      this.loadServices();
    } catch (error) {
      console.error('Error bulk activating services:', error);
      this.showToast('Failed to activate some services', 'danger');
    } finally {
      loading.dismiss();
    }
  }

  async bulkDeleteServices() {
    if (this.selectedServices.length === 0) return;
    
    const alert = await this.alertController.create({
      header: 'Confirm Bulk Delete',
      message: `Are you sure you want to delete ${this.selectedServices.length} services?`,
      buttons: [
        {
          text: 'Cancel',
          role: 'cancel'
        },
        {
          text: 'Delete All',
          role: 'destructive',
          handler: async () => {
            await this.performBulkDelete();
          }
        }
      ]
    });

    await alert.present();
  }

  private async performBulkDelete() {
    const loading = await this.loadingController.create({
      message: 'Deleting services...'
    });
    await loading.present();

    try {
      for (const serviceId of this.selectedServices) {
        await this.serviceService.deleteService(serviceId).toPromise();
      }
      
      this.showToast(`${this.selectedServices.length} services deleted`, 'success');
      this.clearSelection();
      this.loadServices();
    } catch (error) {
      console.error('Error bulk deleting services:', error);
      this.showToast('Failed to delete some services', 'danger');
    } finally {
      loading.dismiss();
    }
  }

  // Utility methods
  private async showToast(message: string, color: 'success' | 'danger' | 'warning' = 'success') {
    const toast = await this.toastController.create({
      message,
      duration: 2000,
      color,
      position: 'top'
    });
    toast.present();
  }

  // Template helper methods
  getCategoryName(categoryId: number): string {
    const category = this.categories.find(c => c.serviceCategoryId === categoryId);
    return category?.name || 'Uncategorized';
  }

  getStatusColor(isActive: boolean): string {
    return isActive ? 'success' : 'medium';
  }

  getStatusText(isActive: boolean): string {
    return isActive ? 'Active' : 'Inactive';
  }

  getTotalPages(): number {
    return Math.ceil(this.totalCount / this.pageSize);
  }

  getPaginationArray(): number[] {
    const totalPages = this.getTotalPages();
    return Array.from({ length: totalPages }, (_, i) => i + 1);
  }

  // Additional methods needed by template
  toggleFilters() {
    this.showFilters = !this.showFilters;
  }

  applyFilters() {
    this.selectedCategory = this.filters.categoryId ? parseInt(this.filters.categoryId) : null;
    this.selectedServiceType = this.filters.serviceType;
    this.selectedPriceRange = this.filters.priceRange ? 
      this.priceRanges.find(range => range.label === this.filters.priceRange) : null;
    this.sortOption = this.sortBy;
    this.currentPage = 1;
    this.loadServices();
  }

  onViewModeChange(event: any) {
    this.viewMode = event.detail.value;
  }

  hasSelectedServices(): boolean {
    return this.selectedServices.length > 0;
  }

  getSelectedCount(): number {
    return this.selectedServices.length;
  }

  deleteSelected() {
    this.bulkDeleteServices();
  }

  isSelected(serviceId: number): boolean {
    return this.selectedServices.includes(serviceId);
  }

  onServiceSelectionChange(service: ServiceListItem) {
    this.toggleServiceSelection(service.serviceId);
  }

  trackByServiceId(index: number, service: ServiceListItem): number {
    return service.serviceId;
  }

  formatDuration(duration: number): string {
    return this.serviceService.formatDuration(duration);
  }

  formatPrice(price: number): string {
    return this.serviceService.formatPrice(price);
  }

  hasActiveFilters(): boolean {
    return !!(this.searchQuery || this.filters.categoryId || this.filters.serviceType || this.filters.priceRange);
  }


  createService() {
    this.createNewService();
  }
}
