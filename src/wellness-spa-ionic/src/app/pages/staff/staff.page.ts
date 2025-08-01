import { Component, OnInit, OnDestroy } from '@angular/core';
import { LoadingController, ToastController, ModalController, AlertController } from '@ionic/angular';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject, takeUntil, debounceTime, distinctUntilChanged, BehaviorSubject } from 'rxjs';
import { StaffService } from '../../services/staff.service';
import { ServiceService } from '../../services/service.service';
import { CurrencyService } from '../../services/currency.service';
import { StaffFormModalComponent } from '../../components/staff-form-modal/staff-form-modal.component';
import { StaffScheduleModalComponent } from '../../components/staff-schedule-modal/staff-schedule-modal.component';
import { StaffServicesModalComponent } from '../../components/staff-services-modal/staff-services-modal.component';
import { StaffDetailModalComponent } from '../../components/staff-detail-modal/staff-detail-modal.component';
import { 
  Staff, 
  StaffListItem, 
  StaffStats,
  StaffFilters,
  StaffFormData
} from '../../interfaces/staff.interface';
import { Service } from '../../interfaces/service.interface';

@Component({
  selector: 'app-staff',
  templateUrl: './staff.page.html',
  styleUrls: ['./staff.page.scss'],
  standalone: false
})
export class StaffPage implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  // Data properties
  private staffSubject = new BehaviorSubject<Staff[]>([]);
  staff$ = this.staffSubject.asObservable();
  
  staff: Staff[] = [];
  availableServices: Service[] = [];
  totalCount = 0;
  totalStaff = 0;
  totalPages = 0;
  currentPage = 1;
  pageSize = 10;
  loading = false;

  // Stats
  staffStats: StaffStats = {
    totalStaff: 0,
    activeStaff: 0,
    availableNow: 0,
    averageRating: 0,
    totalRevenue: 0,
    averageHourlyRate: 0
  };

  // Search and filter properties
  searchQuery = '';
  showFilters = false;
  selectedStaff: number[] = [];
  viewMode: 'list' | 'grid' = 'list';
  
  // Filters
  filters: StaffFilters = {
    searchTerm: '',
    role: '',
    serviceId: null,
    availability: 'all',
    specialties: [],
    isActive: null
  };

  // Constants for template
  staffRoles = [
    { value: 'therapist', label: 'Therapist' },
    { value: 'esthetician', label: 'Esthetician' },
    { value: 'masseuse', label: 'Masseuse' },
    { value: 'manager', label: 'Manager' },
    { value: 'receptionist', label: 'Receptionist' },
    { value: 'trainer', label: 'Trainer' }
  ];

  sortOptions = [
    { value: 'name_asc', label: 'Name (A-Z)' },
    { value: 'name_desc', label: 'Name (Z-A)' },
    { value: 'title_asc', label: 'Title (A-Z)' },
    { value: 'hireDate_desc', label: 'Newest First' },
    { value: 'hireDate_asc', label: 'Oldest First' },
    { value: 'hourlyRate_desc', label: 'Highest Rate' },
    { value: 'hourlyRate_asc', label: 'Lowest Rate' }
  ];

  sortBy = 'name_asc';

  // Search subject for debounced search
  private searchSubject = new Subject<string>();

  constructor(
    private staffService: StaffService,
    private serviceService: ServiceService,
    private loadingController: LoadingController,
    private toastController: ToastController,
    private modalController: ModalController,
    private alertController: AlertController,
    private currencyService: CurrencyService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    // Setup debounced search
    this.searchSubject.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      takeUntil(this.destroy$)
    ).subscribe(searchTerm => {
      this.filters.searchTerm = searchTerm;
      this.performSearch();
    });
  }

  ngOnInit() {
    this.loadInitialData();
    this.handleUrlParams();
  }

  private handleUrlParams() {
    // Handle URL-based modal opening for deep linking
    this.route.queryParams.subscribe(params => {
      if (params['action'] && params['staffId']) {
        const staffId = parseInt(params['staffId']);
        
        // Find the staff member
        this.staff$.subscribe((staffList: Staff[]) => {
          const staff = staffList.find((s: Staff) => s.staffId === staffId);
          if (staff) {
            switch (params['action']) {
              case 'schedule':
                this.manageSchedule(staff);
                break;
              case 'edit':
                this.editStaff(staff);
                break;
              case 'services':
                this.manageServices(staff);
                break;
              case 'view':
                this.viewStaff(staff);
                break;
            }
          }
        });
      }
    });
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }

  // Data loading methods
  async loadInitialData() {
    this.loading = true;
    try {
      await Promise.all([
        this.loadStaff(),
        this.loadServices(),
        this.loadStats()
      ]);
    } catch (error) {
      console.error('Error loading initial data:', error);
      this.showToast('Error loading staff data', 'danger');
    } finally {
      this.loading = false;
    }
  }

  private async loadStaff() {
    try {
      this.staffService.getStaff(this.currentPage, this.pageSize)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (response) => {
            this.staff = response.data || [];
            this.totalCount = response.totalCount || 0;
            this.totalStaff = response.totalCount || 0;
            this.totalPages = response.totalPages || 1;
            this.staffSubject.next(this.staff);
          },
          error: (error) => {
            console.error('Error loading staff:', error);
            this.showToast('Error loading staff members', 'danger');
          }
        });
    } catch (error) {
      console.error('Error in loadStaff:', error);
    }
  }

  private async loadServices() {
    try {
      this.serviceService.getActiveServices()
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (services) => {
            this.availableServices = services || [];
          },
          error: (error) => {
            console.error('Error loading services:', error);
          }
        });
    } catch (error) {
      console.error('Error in loadServices:', error);
    }
  }

  private async loadStats() {
    try {
      this.staffService.getStaffStats()
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (stats) => {
            this.staffStats = stats;
          },
          error: (error) => {
            console.error('Error loading stats:', error);
          }
        });
    } catch (error) {
      console.error('Error in loadStats:', error);
    }
  }

  // Search and filter methods
  onSearchInput(event: any) {
    const searchTerm = event.target.value || '';
    this.searchQuery = searchTerm;
    this.searchSubject.next(searchTerm);
  }

  private performSearch() {
    if (this.filters.searchTerm.trim()) {
      this.staffService.searchStaff(this.filters.searchTerm)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (results) => {
            this.staff = results || [];
            this.staffSubject.next(this.staff);
          },
          error: (error) => {
            console.error('Error searching staff:', error);
            this.showToast('Error searching staff members', 'danger');
          }
        });
    } else {
      this.loadStaff();
    }
  }

  toggleFilters() {
    this.showFilters = !this.showFilters;
  }

  applyFilters() {
    const filteredStaff = this.staffService.applyFilters(this.staff, this.filters);
    
    // Apply sorting
    const [field, direction] = this.sortBy.split('_');
    const sortedStaff = this.staffService.sortStaff(filteredStaff, field, direction as 'asc' | 'desc');
    
    this.staffSubject.next(sortedStaff);
  }

  clearFilters() {
    this.filters = {
      searchTerm: '',
      role: '',
      serviceId: null,
      availability: 'all',
      specialties: [],
      isActive: null
    };
    this.searchQuery = '';
    this.sortBy = 'name_asc';
    this.loadStaff();
  }

  hasActiveFilters(): boolean {
    return !!(
      this.filters.searchTerm ||
      this.filters.role ||
      this.filters.serviceId ||
      this.filters.availability !== 'all' ||
      this.filters.specialties.length > 0 ||
      this.filters.isActive !== null
    );
  }

  // View mode methods
  onViewModeChange(event: any) {
    this.viewMode = event.detail.value;
  }

  // Selection methods
  onStaffSelectionChange(staff: Staff) {
    if (staff.selected) {
      if (!this.selectedStaff.includes(staff.staffId)) {
        this.selectedStaff.push(staff.staffId);
      }
    } else {
      this.selectedStaff = this.selectedStaff.filter(id => id !== staff.staffId);
    }
  }

  isSelected(staffId: number): boolean {
    return this.selectedStaff.includes(staffId);
  }

  hasSelectedStaff(): boolean {
    return this.selectedStaff.length > 0;
  }

  getSelectedCount(): number {
    return this.selectedStaff.length;
  }

  // CRUD operations
  async createStaff() {
    const modal = await this.modalController.create({
      component: StaffFormModalComponent,
      componentProps: {
        mode: 'create'
      },
      cssClass: 'staff-form-modal'
    });

    await modal.present();

    const { data, role } = await modal.onWillDismiss();
    
    if (role === 'save' && data) {
      this.showToast('Staff member created successfully', 'success');
      this.loadStaff(); // Refresh the staff list
    }
  }

  async editStaff(staff: Staff) {
    const modal = await this.modalController.create({
      component: StaffFormModalComponent,
      componentProps: {
        staff: staff,
        mode: 'edit'
      },
      cssClass: 'staff-form-modal'
    });

    await modal.present();

    const { data, role } = await modal.onWillDismiss();
    
    if (role === 'save' && data) {
      this.showToast('Staff member updated successfully', 'success');
      this.loadStaff(); // Refresh the staff list
    }
  }

  async viewStaff(staff: Staff) {
    const modal = await this.modalController.create({
      component: StaffDetailModalComponent,
      componentProps: {
        staffMember: staff
      },
      cssClass: 'staff-detail-modal'
    });

    await modal.present();

    const { data, role } = await modal.onWillDismiss();
    
    if (role === 'action' && data) {
      // Handle actions triggered from the detail modal
      switch (data.action) {
        case 'edit':
          await this.editStaff(data.staff);
          break;
        case 'services':
          await this.manageServices(data.staff);
          break;
        case 'schedule':
          await this.manageSchedule(data.staff);
          break;
      }
    }
  }

  async deleteStaff(staff: Staff) {
    const alert = await this.alertController.create({
      header: 'Confirm Delete',
      message: `Are you sure you want to delete ${staff.fullName}?`,
      buttons: [
        {
          text: 'Cancel',
          role: 'cancel'
        },
        {
          text: 'Delete',
          role: 'destructive',
          handler: () => {
            this.performDeleteStaff(staff.staffId);
          }
        }
      ]
    });

    await alert.present();
  }

  private async performDeleteStaff(staffId: number) {
    const loading = await this.loadingController.create({
      message: 'Deleting staff member...'
    });
    await loading.present();

    try {
      this.staffService.deleteStaff(staffId)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (success) => {
            if (success) {
              this.showToast('Staff member deleted successfully', 'success');
              this.loadStaff();
            } else {
              this.showToast('Failed to delete staff member', 'danger');
            }
          },
          error: (error) => {
            console.error('Error deleting staff:', error);
            this.showToast('Error deleting staff member', 'danger');
          },
          complete: () => {
            loading.dismiss();
          }
        });
    } catch (error) {
      console.error('Error in deleteStaff:', error);
      loading.dismiss();
      this.showToast('Error deleting staff member', 'danger');
    }
  }

  async deleteSelected() {
    const alert = await this.alertController.create({
      header: 'Confirm Delete',
      message: `Are you sure you want to delete ${this.selectedStaff.length} staff members?`,
      buttons: [
        {
          text: 'Cancel',
          role: 'cancel'
        },
        {
          text: 'Delete All',
          role: 'destructive',
          handler: () => {
            this.performBulkDelete();
          }
        }
      ]
    });

    await alert.present();
  }

  private async performBulkDelete() {
    const loading = await this.loadingController.create({
      message: 'Deleting staff members...'
    });
    await loading.present();

    try {
      const deletePromises = this.selectedStaff.map(staffId => 
        this.staffService.deleteStaff(staffId).toPromise()
      );

      await Promise.all(deletePromises);
      
      this.selectedStaff = [];
      this.showToast('Staff members deleted successfully', 'success');
      this.loadStaff();
    } catch (error) {
      console.error('Error in bulk delete:', error);
      this.showToast('Error deleting some staff members', 'danger');
    } finally {
      loading.dismiss();
    }
  }

  async toggleStaffStatus(staff: Staff) {
    const loading = await this.loadingController.create({
      message: `${staff.isActive ? 'Deactivating' : 'Activating'} staff member...`
    });
    await loading.present();

    try {
      this.staffService.toggleStaffActive(staff.staffId)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (updatedStaff) => {
            const action = updatedStaff.isActive ? 'activated' : 'deactivated';
            this.showToast(`Staff member ${action} successfully`, 'success');
            this.loadStaff();
          },
          error: (error) => {
            console.error('Error toggling staff status:', error);
            this.showToast('Error updating staff status', 'danger');
          },
          complete: () => {
            loading.dismiss();
          }
        });
    } catch (error) {
      console.error('Error in toggleStaffStatus:', error);
      loading.dismiss();
      this.showToast('Error updating staff status', 'danger');
    }
  }

  // Staff-specific actions
  async manageSchedule(staff: Staff) {
    const modal = await this.modalController.create({
      component: StaffScheduleModalComponent,
      componentProps: {
        staffMember: staff
      },
      cssClass: 'staff-schedule-modal'
    });

    await modal.present();

    const { data, role } = await modal.onWillDismiss();
    
    if (role === 'save' && data) {
      this.showToast(`Schedule updated for ${staff.fullName}`, 'success');
    }
  }

  async manageServices(staff: Staff) {
    const modal = await this.modalController.create({
      component: StaffServicesModalComponent,
      componentProps: {
        staffMember: staff
      },
      cssClass: 'staff-services-modal'
    });

    await modal.present();

    const { data, role } = await modal.onWillDismiss();
    
    if (role === 'save' && data) {
      this.showToast(`Services updated for ${staff.fullName}`, 'success');
      // Optionally refresh staff data if needed
      // this.loadStaff();
    }
  }

  // Pagination methods
  goToPage(page: number) {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
      this.loadStaff();
    }
  }

  // Utility methods
  trackByStaffId(index: number, staff: Staff): number {
    return staff.staffId;
  }

  getSpecialties(staff: Staff): string[] {
    try {
      return JSON.parse(staff.specialties || '[]');
    } catch {
      return [];
    }
  }

  formatHourlyRate(rate: number): string {
    return this.currencyService.formatPrice(rate);
  }

  formatHireDate(dateString: string): string {
    try {
      return new Date(dateString).toLocaleDateString();
    } catch {
      return dateString;
    }
  }

  isStaffAvailable(staff: Staff): boolean {
    // TODO: Implement real availability check
    // For now, return true if staff is active
    return staff.isActive;
  }

  private async showToast(message: string, color: string = 'primary') {
    const toast = await this.toastController.create({
      message,
      duration: 3000,
      color,
      position: 'bottom'
    });
    await toast.present();
  }
}