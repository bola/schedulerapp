import { Component, OnInit, Input } from '@angular/core';
import { ModalController, ToastController, AlertController } from '@ionic/angular';
import { Subject, takeUntil, forkJoin } from 'rxjs';
import { StaffService } from '../../services/staff.service';
import { ServiceService } from '../../services/service.service';
import { 
  Staff, 
  StaffService as StaffServiceEntity,
  StaffAvailability,
  StaffStats
} from '../../interfaces/staff.interface';
import { Service } from '../../interfaces/service.interface';

@Component({
  selector: 'app-staff-detail-modal',
  templateUrl: './staff-detail-modal.component.html',
  styleUrls: ['./staff-detail-modal.component.scss'],
  standalone: false
})
export class StaffDetailModalComponent implements OnInit {
  @Input() staffMember!: Staff;
  @Input() staffId?: number;

  private destroy$ = new Subject<void>();
  
  // Data
  staff?: Staff;
  assignedServices: StaffServiceEntity[] = [];
  staffSchedule?: StaffAvailability[];
  staffStats?: StaffStats;
  
  // UI State
  loading = false;
  selectedTab = 'overview';
  
  // Tab options
  tabs = [
    { value: 'overview', label: 'Overview', icon: 'person-outline' },
    { value: 'services', label: 'Services', icon: 'flower-outline' },
    { value: 'schedule', label: 'Schedule', icon: 'time-outline' },
    { value: 'performance', label: 'Performance', icon: 'bar-chart-outline' }
  ];

  constructor(
    private modalController: ModalController,
    private toastController: ToastController,
    private alertController: AlertController,
    private staffService: StaffService,
    private serviceService: ServiceService
  ) {}

  ngOnInit() {
    this.staff = this.staffMember;
    this.loadData();
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private async loadData() {
    this.loading = true;
    try {
      const staffIdToUse = this.staff?.staffId || this.staffId;
      if (!staffIdToUse) {
        throw new Error('No staff ID provided');
      }

      // Load comprehensive staff data
      forkJoin({
        services: this.staffService.getStaffServices(staffIdToUse),
        schedule: this.staffService.getStaffSchedule(staffIdToUse),
        stats: this.staffService.getStaffStats()
      }).pipe(
        takeUntil(this.destroy$)
      ).subscribe({
        next: (data) => {
          this.assignedServices = data.services || [];
          this.staffSchedule = data.schedule;
          this.staffStats = data.stats;
        },
        error: (error) => {
          console.error('Error loading staff details:', error);
          this.showToast('Error loading staff details', 'danger');
        },
        complete: () => {
          this.loading = false;
        }
      });
    } catch (error) {
      console.error('Error in loadData:', error);
      this.loading = false;
      this.showToast('Error loading data', 'danger');
    }
  }

  // Tab navigation
  onTabChange(event: any) {
    this.selectedTab = event.detail.value;
  }

  // Staff information methods
  getStaffSpecialties(): string[] {
    if (!this.staff?.specialties) return [];
    
    try {
      return JSON.parse(this.staff.specialties);
    } catch {
      return [];
    }
  }

  getStaffAvailability(): string {
    if (!this.staff?.isActive) return 'Inactive';
    
    // This would typically check current schedule and availability
    // For now, return a simple status
    return 'Available';
  }

  getExperienceYears(): number {
    if (!this.staff?.hireDate) return 0;
    
    const hireDate = new Date(this.staff.hireDate);
    const today = new Date();
    const diffTime = Math.abs(today.getTime() - hireDate.getTime());
    const diffYears = Math.ceil(diffTime / (1000 * 60 * 60 * 24 * 365));
    
    return diffYears;
  }

  // Service methods
  getServiceCategories(): string[] {
    const categories = this.assignedServices
      .map(service => service.serviceName)
      .filter((category, index, array) => category && array.indexOf(category) === index)
      .filter(category => category !== undefined) as string[];
    
    return categories;
  }

  getServiceCount(): number {
    return this.assignedServices.length;
  }

  // Schedule methods
  getWorkingDays(): string[] {
    if (!this.staffSchedule || this.staffSchedule.length === 0) return [];
    
    const dayNames = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];
    const workingDays = this.staffSchedule
      .filter(availability => availability.isAvailable)
      .map(availability => dayNames[availability.dayOfWeek])
      .filter(day => day);
    
    return workingDays;
  }

  getWorkingHours(): string {
    if (!this.staffSchedule || this.staffSchedule.length === 0) return 'Not set';
    
    // Find the most common working hours pattern
    const workingAvailability = this.staffSchedule.filter(availability => availability.isAvailable);
    if (workingAvailability.length === 0) return 'Not set';
    
    // Get the first available pattern as an example
    const firstAvailability = workingAvailability[0];
    return `${firstAvailability.startTime} - ${firstAvailability.endTime}`;
  }

  // Performance methods
  getPerformanceMetrics() {
    return {
      totalBookings: this.staffStats?.totalBookings || 0,
      totalRevenue: this.staffStats?.totalRevenue || 0,
      averageRating: this.staffStats?.averageRating || 0,
      completionRate: this.staffStats?.completionRate || 0
    };
  }

  // Utility methods
  formatHourlyRate(rate: number): string {
    return `$${rate.toFixed(2)}/hr`;
  }

  formatCurrency(amount: number): string {
    return `$${amount.toLocaleString('en-US', { minimumFractionDigits: 2 })}`;
  }

  formatDate(dateString: string): string {
    try {
      return new Date(dateString).toLocaleDateString('en-US', {
        year: 'numeric',
        month: 'long',
        day: 'numeric'
      });
    } catch {
      return dateString;
    }
  }

  formatPercentage(value: number): string {
    return `${Math.round(value)}%`;
  }

  getStatusColor(isActive: boolean): string {
    return isActive ? 'success' : 'medium';
  }

  getStatusText(isActive: boolean): string {
    return isActive ? 'Active' : 'Inactive';
  }

  getDayName(dayOfWeek: number): string {
    const dayNames = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];
    return dayNames[dayOfWeek] || 'Unknown';
  }

  getRatingStars(rating: number): string[] {
    const stars = [];
    const fullStars = Math.floor(rating);
    const hasHalfStar = rating % 1 >= 0.5;
    
    for (let i = 0; i < fullStars; i++) {
      stars.push('star');
    }
    
    if (hasHalfStar) {
      stars.push('star-half');
    }
    
    while (stars.length < 5) {
      stars.push('star-outline');
    }
    
    return stars;
  }

  // Action methods
  async editStaff() {
    // Close this modal and trigger edit in parent
    await this.modalController.dismiss({ action: 'edit', staff: this.staff }, 'action');
  }

  async manageServices() {
    // Close this modal and trigger service management in parent
    await this.modalController.dismiss({ action: 'services', staff: this.staff }, 'action');
  }

  async manageSchedule() {
    // Close this modal and trigger schedule management in parent
    await this.modalController.dismiss({ action: 'schedule', staff: this.staff }, 'action');
  }

  async toggleStatus() {
    const action = this.staff?.isActive ? 'deactivate' : 'activate';
    const alert = await this.alertController.create({
      header: `${action.charAt(0).toUpperCase() + action.slice(1)} Staff Member`,
      message: `Are you sure you want to ${action} ${this.staff?.fullName}?`,
      buttons: [
        {
          text: 'Cancel',
          role: 'cancel'
        },
        {
          text: action.charAt(0).toUpperCase() + action.slice(1),
          handler: async () => {
            await this.performToggleStatus();
          }
        }
      ]
    });

    await alert.present();
  }

  private async performToggleStatus() {
    if (!this.staff) return;

    try {
      this.staffService.toggleStaffActive(this.staff.staffId)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (updatedStaff) => {
            this.staff = updatedStaff;
            const action = updatedStaff.isActive ? 'activated' : 'deactivated';
            this.showToast(`Staff member ${action} successfully`, 'success');
          },
          error: (error) => {
            console.error('Error toggling staff status:', error);
            this.showToast('Error updating staff status', 'danger');
          }
        });
    } catch (error) {
      console.error('Error in performToggleStatus:', error);
      this.showToast('Error updating staff status', 'danger');
    }
  }

  // Modal actions
  async dismiss() {
    await this.modalController.dismiss(null, 'cancel');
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