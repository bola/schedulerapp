import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { IonicModule, ModalController, AlertController, ToastController } from '@ionic/angular';
import { AuthService } from '../services/auth.service';
import { ServiceService } from '../services/service.service';
import { ServiceFormModalComponent } from '../components/service-form-modal/service-form-modal.component';
import { MainLayoutComponent } from '../components/main-layout/main-layout.component';

interface User {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  tenantId: number;
}

interface ServiceCategory {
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

interface ServiceType {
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

interface BusinessSettings {
  currency: string;
  timeZone: string;
}

@Component({
  selector: 'app-settings',
  templateUrl: './settings.page.html',
  styleUrls: ['./settings.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    IonicModule,
    MainLayoutComponent
  ]
})
export class SettingsPage implements OnInit {
  selectedTab: string = 'profile';
  currentUser: User | null = null;
  categories: ServiceCategory[] = [];
  serviceTypes: ServiceType[] = [];
  businessSettings: BusinessSettings = {
    currency: 'NGN',
    timeZone: 'UTC'
  };
  loading = false;

  constructor(
    private authService: AuthService,
    private serviceService: ServiceService,
    private modalController: ModalController,
    private alertController: AlertController,
    private toastController: ToastController
  ) { }

  ngOnInit() {
    this.loadUserData();
    this.loadCategories();
    this.loadServiceTypes();
  }

  onTabChange(event: any) {
    this.selectedTab = event.detail.value;
    if (this.selectedTab === 'categories') {
      this.loadCategories();
    } else if (this.selectedTab === 'service-types') {
      this.loadServiceTypes();
    }
  }

  loadUserData() {
    const userData = localStorage.getItem('user_data');
    if (userData) {
      this.currentUser = JSON.parse(userData);
    }
  }

  loadCategories() {
    this.loading = true;
    this.serviceService.getServiceCategories().subscribe({
      next: (categories) => {
        this.categories = categories || [];
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading categories:', error);
        this.showToast('Error loading categories', 'danger');
        this.loading = false;
      }
    });
  }

  loadServiceTypes() {
    this.loading = true;
    this.serviceService.getServiceTypes().subscribe({
      next: (serviceTypes) => {
        this.serviceTypes = serviceTypes || [];
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading service types:', error);
        this.showToast('Error loading service types', 'danger');
        this.loading = false;
      }
    });
  }

  async openCategoryModal(category?: ServiceCategory) {
    const modal = await this.modalController.create({
      component: ServiceFormModalComponent,
      initialBreakpoint: 0.75,
      breakpoints: [0, 0.5, 0.75, 1],
      componentProps: {
        mode: 'category',
        category: category || null
      }
    });

    modal.onDidDismiss().then((result) => {
      if (result.data && result.data.saved) {
        this.loadCategories();
        this.showToast(category ? 'Category updated successfully' : 'Category created successfully', 'success');
      }
    });

    return await modal.present();
  }

  editCategory(category: ServiceCategory) {
    this.openCategoryModal(category);
  }

  async deleteCategory(category: ServiceCategory) {
    const alert = await this.alertController.create({
      header: 'Confirm Delete',
      message: `Are you sure you want to delete the category "${category.name}"? This action cannot be undone.`,
      buttons: [
        {
          text: 'Cancel',
          role: 'cancel'
        },
        {
          text: 'Delete',
          role: 'destructive',
          handler: () => {
            this.performDeleteCategory(category);
          }
        }
      ]
    });

    await alert.present();
  }

  performDeleteCategory(category: ServiceCategory) {
    this.serviceService.deleteServiceCategory(category.serviceCategoryId).subscribe({
      next: () => {
        this.loadCategories();
        this.showToast('Category deleted successfully', 'success');
      },
      error: (error) => {
        console.error('Error deleting category:', error);
        this.showToast('Error deleting category', 'danger');
      }
    });
  }

  async openServiceTypeModal(serviceType?: ServiceType) {
    const modal = await this.modalController.create({
      component: ServiceFormModalComponent,
      initialBreakpoint: 0.75,
      breakpoints: [0, 0.5, 0.75, 1],
      componentProps: {
        mode: 'service-type',
        serviceType: serviceType || null
      }
    });

    modal.onDidDismiss().then((result) => {
      if (result.data && result.data.saved) {
        this.loadServiceTypes();
        this.showToast(serviceType ? 'Service type updated successfully' : 'Service type created successfully', 'success');
      }
    });

    return await modal.present();
  }

  editServiceType(serviceType: ServiceType) {
    this.openServiceTypeModal(serviceType);
  }

  async deleteServiceType(serviceType: ServiceType) {
    const alert = await this.alertController.create({
      header: 'Confirm Delete',
      message: `Are you sure you want to delete the service type "${serviceType.name}"? This action cannot be undone.`,
      buttons: [
        {
          text: 'Cancel',
          role: 'cancel'
        },
        {
          text: 'Delete',
          role: 'destructive',
          handler: () => {
            this.performDeleteServiceType(serviceType);
          }
        }
      ]
    });

    await alert.present();
  }

  performDeleteServiceType(serviceType: ServiceType) {
    this.serviceService.deleteServiceType(serviceType.serviceTypeId).subscribe({
      next: () => {
        this.loadServiceTypes();
        this.showToast('Service type deleted successfully', 'success');
      },
      error: (error) => {
        console.error('Error deleting service type:', error);
        this.showToast('Error deleting service type', 'danger');
      }
    });
  }

  async showToast(message: string, color: 'success' | 'danger' | 'warning' | 'primary' = 'primary') {
    const toast = await this.toastController.create({
      message,
      duration: 3000,
      color,
      position: 'top'
    });
    toast.present();
  }
}
