import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { IonicModule, ModalController, AlertController, ToastController, LoadingController } from '@ionic/angular';
import { ServiceService } from '../../services/service.service';
import { ServiceType } from '../../interfaces/service.interface';
import { ServiceFormModalComponent } from '../../components/service-form-modal/service-form-modal.component';

@Component({
  selector: 'app-service-types',
  templateUrl: './service-types.page.html',
  styleUrls: ['./service-types.page.scss'],
  standalone: true,
  imports: [IonicModule, CommonModule, FormsModule]
})
export class ServiceTypesPage implements OnInit {

  serviceTypes: ServiceType[] = [];
  loading = false;
  searchTerm = '';

  constructor(
    private serviceService: ServiceService,
    private modalController: ModalController,
    private alertController: AlertController,
    private toastController: ToastController,
    private loadingController: LoadingController
  ) { }

  ngOnInit() {
    this.loadServiceTypes();
  }

  async loadServiceTypes() {
    this.loading = true;
    try {
      this.serviceTypes = await this.serviceService.getServiceTypes().toPromise() || [];
      console.log('Loaded service types:', this.serviceTypes);
    } catch (error) {
      console.error('Error loading service types:', error);
      this.showToast('Failed to load service types', 'danger');
    } finally {
      this.loading = false;
    }
  }

  get filteredServiceTypes() {
    if (!this.searchTerm.trim()) {
      return this.serviceTypes;
    }
    return this.serviceTypes.filter(type => 
      type.name.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
      type.description.toLowerCase().includes(this.searchTerm.toLowerCase())
    );
  }

  async createServiceType() {
    const modal = await this.modalController.create({
      component: ServiceFormModalComponent,
      componentProps: {
        mode: 'service-type',
        isEditMode: false
      }
    });

    modal.onDidDismiss().then((result) => {
      if (result.data?.success) {
        this.loadServiceTypes();
        this.showToast('Service type created successfully', 'success');
      }
    });

    return await modal.present();
  }

  async editServiceType(serviceType: ServiceType) {
    const modal = await this.modalController.create({
      component: ServiceFormModalComponent,
      componentProps: {
        mode: 'service-type',
        isEditMode: true,
        serviceType: serviceType
      }
    });

    modal.onDidDismiss().then((result) => {
      if (result.data?.success) {
        this.loadServiceTypes();
        this.showToast('Service type updated successfully', 'success');
      }
    });

    return await modal.present();
  }

  async deleteServiceType(serviceType: ServiceType) {
    const alert = await this.alertController.create({
      header: 'Confirm Delete',
      message: `Are you sure you want to delete "${serviceType.name}"? This action cannot be undone.`,
      buttons: [
        {
          text: 'Cancel',
          role: 'cancel',
          cssClass: 'secondary'
        },
        {
          text: 'Delete',
          cssClass: 'danger',
          handler: async () => {
            await this.performDelete(serviceType);
          }
        }
      ]
    });

    await alert.present();
  }

  private async performDelete(serviceType: ServiceType) {
    const loading = await this.loadingController.create({
      message: 'Deleting service type...'
    });
    await loading.present();

    try {
      await this.serviceService.deleteServiceType(serviceType.serviceTypeId).toPromise();
      this.loadServiceTypes();
      this.showToast('Service type deleted successfully', 'success');
    } catch (error) {
      console.error('Error deleting service type:', error);
      this.showToast('Failed to delete service type', 'danger');
    } finally {
      await loading.dismiss();
    }
  }

  async toggleServiceTypeStatus(serviceType: ServiceType) {
    const loading = await this.loadingController.create({
      message: serviceType.isActive ? 'Deactivating...' : 'Activating...'
    });
    await loading.present();

    try {
      const updatedServiceType = {
        ...serviceType,
        isActive: !serviceType.isActive
      };

      await this.serviceService.updateServiceType(serviceType.serviceTypeId, updatedServiceType).toPromise();
      this.loadServiceTypes();
      this.showToast(
        `Service type ${updatedServiceType.isActive ? 'activated' : 'deactivated'} successfully`, 
        'success'
      );
    } catch (error) {
      console.error('Error updating service type status:', error);
      this.showToast('Failed to update service type status', 'danger');
    } finally {
      await loading.dismiss();
    }
  }

  private async showToast(message: string, color: string) {
    const toast = await this.toastController.create({
      message,
      duration: 3000,
      position: 'top',
      color
    });
    toast.present();
  }

  onRefresh(event: any) {
    this.loadServiceTypes().finally(() => {
      event.target.complete();
    });
  }
}