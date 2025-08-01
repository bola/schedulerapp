import { Component, OnInit, Input } from '@angular/core';
import { ModalController, ToastController, AlertController } from '@ionic/angular';
import { Subject, takeUntil, forkJoin } from 'rxjs';
import { StaffService } from '../../services/staff.service';
import { ServiceService } from '../../services/service.service';
import { 
  Staff, 
  StaffService as StaffServiceEntity
} from '../../interfaces/staff.interface';
import { Service } from '../../interfaces/service.interface';

@Component({
  selector: 'app-staff-services-modal',
  templateUrl: './staff-services-modal.component.html',
  styleUrls: ['./staff-services-modal.component.scss'],
  standalone: false
})
export class StaffServicesModalComponent implements OnInit {
  @Input() staffMember?: Staff;
  @Input() staffId?: number;

  private destroy$ = new Subject<void>();
  
  // Data
  allServices: Service[] = [];
  assignedServices: StaffServiceEntity[] = [];
  originalAssignedServices: StaffServiceEntity[] = [];
  
  // UI State
  loading = false;
  isProcessing = false;
  searchQuery = '';
  filterMode: 'all' | 'assigned' | 'available' = 'all';
  
  // Track individual service operations
  assigningServices = new Set<number>();
  removingServices = new Set<number>();
  
  constructor(
    private modalController: ModalController,
    private toastController: ToastController,
    private alertController: AlertController,
    private staffService: StaffService,
    private serviceService: ServiceService
  ) {}

  ngOnInit() {
    this.loadData();
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private async loadData() {
    this.loading = true;
    try {
      const staffIdToUse = this.staffMember?.staffId || this.staffId;
      if (!staffIdToUse) {
        throw new Error('No staff ID provided');
      }

      // Load both services and staff assignments in parallel
      forkJoin({
        services: this.serviceService.getActiveServices(),
        assignments: this.staffService.getStaffServices(staffIdToUse)
      }).pipe(
        takeUntil(this.destroy$)
      ).subscribe({
        next: (data) => {
          this.allServices = data.services || [];
          this.assignedServices = data.assignments || [];
          this.originalAssignedServices = [...this.assignedServices];
        },
        error: (error) => {
          console.error('Error loading services data:', error);
          this.showToast('Error loading services data', 'danger');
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

  // Service assignment methods
  async assignService(service: Service) {
    const staffIdToUse = this.staffMember?.staffId || this.staffId;
    if (!staffIdToUse) return;

    this.assigningServices.add(service.serviceId);

    try {
      const success = await this.staffService.assignServiceToStaff(staffIdToUse, service.serviceId).toPromise();
      
      if (success) {
        // Add to assigned services locally
        const newAssignment: StaffServiceEntity = {
          staffServiceId: 0, // Will be set by backend
          staffId: staffIdToUse,
          serviceId: service.serviceId,
          serviceName: service.name,
          tenantId: 0, // Will be set by backend
          status: 1,
          createdOn: new Date().toISOString(),
          createdBy: '',
          modifiedOn: new Date().toISOString(),
          modifiedBy: ''
        };
        
        this.assignedServices.push(newAssignment);
        this.showToast(`${service.name} assigned successfully`, 'success');
      } else {
        this.showToast(`Failed to assign ${service.name}`, 'danger');
      }
    } catch (error) {
      console.error('Error assigning service:', error);
      this.showToast(`Error assigning ${service.name}`, 'danger');
    } finally {
      this.assigningServices.delete(service.serviceId);
    }
  }

  async removeService(service: Service) {
    const staffIdToUse = this.staffMember?.staffId || this.staffId;
    if (!staffIdToUse) return;

    this.removingServices.add(service.serviceId);

    try {
      const success = await this.staffService.removeServiceFromStaff(staffIdToUse, service.serviceId).toPromise();
      
      if (success) {
        // Remove from assigned services locally
        this.assignedServices = this.assignedServices.filter(
          assignment => assignment.serviceId !== service.serviceId
        );
        this.showToast(`${service.name} removed successfully`, 'success');
      } else {
        this.showToast(`Failed to remove ${service.name}`, 'danger');
      }
    } catch (error) {
      console.error('Error removing service:', error);
      this.showToast(`Error removing ${service.name}`, 'danger');
    } finally {
      this.removingServices.delete(service.serviceId);
    }
  }

  // Quick action methods
  async assignAllInCategory() {
    // This would need category selection logic - simplified for now
    this.showToast('Assign all in category - feature coming soon', 'medium');
  }

  async removeAllServices() {
    const alert = await this.alertController.create({
      header: 'Remove All Services',
      message: `Are you sure you want to remove all ${this.assignedServices.length} assigned services from ${this.staffMember?.fullName}?`,
      buttons: [
        {
          text: 'Cancel',
          role: 'cancel'
        },
        {
          text: 'Remove All',
          role: 'destructive',
          handler: async () => {
            await this.performRemoveAll();
          }
        }
      ]
    });

    await alert.present();
  }

  private async performRemoveAll() {
    this.isProcessing = true;
    const staffIdToUse = this.staffMember?.staffId || this.staffId;
    if (!staffIdToUse) return;

    try {
      const removePromises = this.assignedServices.map(assignment =>
        this.staffService.removeServiceFromStaff(staffIdToUse, assignment.serviceId).toPromise()
      );

      await Promise.all(removePromises);
      
      this.assignedServices = [];
      this.showToast('All services removed successfully', 'success');
    } catch (error) {
      console.error('Error removing all services:', error);
      this.showToast('Error removing some services', 'danger');
    } finally {
      this.isProcessing = false;
    }
  }

  async copyFromAnotherStaff() {
    // This would need staff selection logic - simplified for now
    this.showToast('Copy from another staff - feature coming soon', 'medium');
  }

  // Filter and search methods
  onSearchInput(event: any) {
    this.searchQuery = event.target.value?.toLowerCase() || '';
  }

  onFilterChange(event: any) {
    this.filterMode = event.detail.value;
  }

  getFilteredServices(): Service[] {
    let services = this.allServices;

    // Apply search filter
    if (this.searchQuery) {
      services = services.filter(service =>
        service.name.toLowerCase().includes(this.searchQuery) ||
        service.description?.toLowerCase().includes(this.searchQuery) ||
        service.category?.name?.toLowerCase().includes(this.searchQuery)
      );
    }

    // Apply assignment filter
    switch (this.filterMode) {
      case 'assigned':
        services = services.filter(service => this.isServiceAssigned(service.serviceId));
        break;
      case 'available':
        services = services.filter(service => !this.isServiceAssigned(service.serviceId));
        break;
      // 'all' shows everything
    }

    return services;
  }

  getAvailableServices(): Service[] {
    return this.allServices.filter(service => !this.isServiceAssigned(service.serviceId));
  }

  // Utility methods
  isServiceAssigned(serviceId: number): boolean {
    return this.assignedServices.some(assignment => assignment.serviceId === serviceId);
  }

  isAssigning(serviceId: number): boolean {
    return this.assigningServices.has(serviceId);
  }

  isRemoving(serviceId: number): boolean {
    return this.removingServices.has(serviceId);
  }

  get hasChanges(): boolean {
    // Compare current assigned services with original
    if (this.assignedServices.length !== this.originalAssignedServices.length) {
      return true;
    }

    const currentServiceIds = this.assignedServices.map(a => a.serviceId).sort();
    const originalServiceIds = this.originalAssignedServices.map(a => a.serviceId).sort();
    
    return !currentServiceIds.every((id, index) => id === originalServiceIds[index]);
  }

  getStaffSpecialties(): string[] {
    if (!this.staffMember?.specialties) return [];
    
    try {
      return JSON.parse(this.staffMember.specialties);
    } catch {
      return [];
    }
  }

  getAssignmentPercentage(): number {
    if (this.allServices.length === 0) return 0;
    return Math.round((this.assignedServices.length / this.allServices.length) * 100);
  }

  formatDuration(duration: number): string {
    if (duration < 60) {
      return `${duration} min`;
    } else {
      const hours = Math.floor(duration / 60);
      const minutes = duration % 60;
      return minutes > 0 ? `${hours}h ${minutes}m` : `${hours}h`;
    }
  }

  formatPrice(price: number): string {
    return `$${price.toFixed(2)}`;
  }

  trackByServiceId(index: number, service: Service): number {
    return service.serviceId;
  }

  // Modal actions
  async saveChanges() {
    // Changes are already saved in real-time, so we just close
    await this.modalController.dismiss(this.assignedServices, 'save');
  }

  async dismiss() {
    if (this.hasChanges) {
      const alert = await this.alertController.create({
        header: 'Unsaved Changes',
        message: 'You have unsaved changes. Are you sure you want to close?',
        buttons: [
          {
            text: 'Stay',
            role: 'cancel'
          },
          {
            text: 'Close',
            handler: async () => {
              await this.modalController.dismiss(null, 'cancel');
            }
          }
        ]
      });

      await alert.present();
    } else {
      await this.modalController.dismiss(null, 'cancel');
    }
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