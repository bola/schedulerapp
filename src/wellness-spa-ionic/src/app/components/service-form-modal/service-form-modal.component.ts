import { Component, OnInit, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { IonicModule, ModalController, LoadingController, ToastController } from '@ionic/angular';
import { ServiceService } from '../../services/service.service';
import { CurrencyService } from '../../services/currency.service';
import { 
  Service, 
  ServiceCategory, 
  ServiceType,
  ServiceCreateRequest, 
  ServiceUpdateRequest
} from '../../interfaces/service.interface';

@Component({
  selector: 'app-service-form-modal',
  templateUrl: './service-form-modal.component.html',
  styleUrls: ['./service-form-modal.component.scss'],
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    IonicModule
  ]
})
export class ServiceFormModalComponent implements OnInit {
  @Input() service?: Service;
  @Input() category?: ServiceCategory;
  @Input() serviceType?: ServiceType;
  @Input() isEditMode: boolean = false;
  @Input() mode: 'service' | 'category' | 'service-type' = 'service';

  serviceForm: FormGroup;
  categoryForm: FormGroup;
  serviceTypeForm: FormGroup;
  categories: ServiceCategory[] = [];
  serviceTypes: ServiceType[] = [];
  loading = false;
  
  constructor(
    private formBuilder: FormBuilder,
    private modalController: ModalController,
    private loadingController: LoadingController,
    private toastController: ToastController,
    private serviceService: ServiceService,
    public currencyService: CurrencyService
  ) {
    this.serviceForm = this.createServiceForm();
    this.categoryForm = this.createCategoryForm();
    this.serviceTypeForm = this.createServiceTypeForm();
  }

  ngOnInit() {
    if (this.mode === 'service') {
      this.loadCategories();
      this.loadServiceTypes();
      if (this.isEditMode && this.service) {
        this.populateServiceForm();
      }
    } else if (this.mode === 'category') {
      if (this.category) {
        this.populateCategoryForm();
      }
    } else if (this.mode === 'service-type') {
      if (this.serviceType) {
        this.populateServiceTypeForm();
      }
    }
  }

  private createServiceForm(): FormGroup {
    return this.formBuilder.group({
      name: ['', [Validators.required, Validators.maxLength(100)]],
      description: ['', [Validators.required, Validators.maxLength(500)]],
      serviceCategoryId: ['', [Validators.required]],
      serviceType: ['', [Validators.required]],
      duration: ['', [Validators.required, Validators.min(15), Validators.max(480)]],
      price: ['', [Validators.required, Validators.min(0)]],
      imageUrl: [''],
      isActive: [true],
      requiresResource: [false]
    });
  }

  private createCategoryForm(): FormGroup {
    return this.formBuilder.group({
      name: ['', [Validators.required, Validators.maxLength(100)]],
      description: ['', [Validators.required, Validators.maxLength(500)]],
      displayOrder: ['', [Validators.required, Validators.min(1)]],
      imageUrl: [''],
      isActive: [true]
    });
  }

  private createServiceTypeForm(): FormGroup {
    return this.formBuilder.group({
      name: ['', [Validators.required, Validators.maxLength(100)]],
      description: ['', [Validators.required, Validators.maxLength(500)]],
      displayOrder: ['', [Validators.required, Validators.min(1)]],
      isActive: [true]
    });
  }

  private populateServiceForm() {
    if (this.service) {
      this.serviceForm.patchValue({
        name: this.service.name,
        description: this.service.description,
        serviceCategoryId: this.service.serviceCategoryId,
        serviceType: this.service.serviceType,
        duration: this.service.duration,
        price: this.service.price,
        imageUrl: this.service.imageUrl,
        isActive: this.service.isActive,
        requiresResource: this.service.requiresResource
      });
    }
  }

  private populateCategoryForm() {
    if (this.category) {
      this.categoryForm.patchValue({
        name: this.category.name,
        description: this.category.description,
        displayOrder: this.category.displayOrder,
        imageUrl: this.category.imageUrl,
        isActive: this.category.isActive
      });
    }
  }

  private populateServiceTypeForm() {
    if (this.serviceType) {
      this.serviceTypeForm.patchValue({
        name: this.serviceType.name,
        description: this.serviceType.description,
        displayOrder: this.serviceType.displayOrder,
        isActive: this.serviceType.isActive
      });
    }
  }

  async loadCategories() {
    try {
      this.categories = await this.serviceService.getServiceCategories().toPromise() || [];
    } catch (error) {
      console.error('Error loading categories:', error);
      this.showToast('Failed to load service categories', 'danger');
    }
  }

  async loadServiceTypes() {
    try {
      this.serviceTypes = await this.serviceService.getServiceTypes().toPromise() || [];
      console.log('Loaded service types:', this.serviceTypes);
    } catch (error) {
      console.error('Error loading service types:', error);
      this.showToast('Failed to load service types', 'danger');
      // Fallback to static types if API fails
      this.serviceTypes = [
        { serviceTypeId: 0, tenantId: 0, name: 'Massage', description: 'Massage therapy services', displayOrder: 1, isActive: true, status: 1, createdOn: '', createdBy: '', modifiedOn: '', modifiedBy: '' },
        { serviceTypeId: 0, tenantId: 0, name: 'Facial', description: 'Facial treatment services', displayOrder: 2, isActive: true, status: 1, createdOn: '', createdBy: '', modifiedOn: '', modifiedBy: '' },
        { serviceTypeId: 0, tenantId: 0, name: 'Body Treatment', description: 'Body treatment services', displayOrder: 3, isActive: true, status: 1, createdOn: '', createdBy: '', modifiedOn: '', modifiedBy: '' },
        { serviceTypeId: 0, tenantId: 0, name: 'Therapy', description: 'Therapeutic services', displayOrder: 4, isActive: true, status: 1, createdOn: '', createdBy: '', modifiedOn: '', modifiedBy: '' }
      ];
    }
  }

  async onSubmit() {
    if (this.mode === 'service') {
      await this.submitService();
    } else if (this.mode === 'category') {
      await this.submitCategory();
    } else if (this.mode === 'service-type') {
      await this.submitServiceType();
    }
  }

  private async submitService() {
    if (this.serviceForm.valid) {
      const loading = await this.loadingController.create({
        message: this.isEditMode ? 'Updating service...' : 'Creating service...'
      });
      await loading.present();

      try {
        const formData = this.serviceForm.value;
        
        if (this.isEditMode && this.service) {
          const updateRequest: ServiceUpdateRequest = {
            serviceId: this.service.serviceId,
            ...formData
          };
          await this.serviceService.updateService(this.service.serviceId, updateRequest).toPromise();
          this.showToast('Service updated successfully', 'success');
        } else {
          const createRequest: ServiceCreateRequest = formData;
          await this.serviceService.createService(createRequest).toPromise();
          this.showToast('Service created successfully', 'success');
        }

        this.modalController.dismiss({ success: true, saved: true });
      } catch (error) {
        console.error('Error saving service:', error);
        this.showToast(
          this.isEditMode ? 'Failed to update service' : 'Failed to create service', 
          'danger'
        );
      } finally {
        loading.dismiss();
      }
    } else {
      this.markFormGroupTouched();
      this.showToast('Please correct the errors in the form', 'warning');
    }
  }

  private async submitCategory() {
    if (this.categoryForm.valid) {
      const loading = await this.loadingController.create({
        message: this.category ? 'Updating category...' : 'Creating category...'
      });
      await loading.present();

      try {
        const formData = this.categoryForm.value;
        
        if (this.category) {
          // Update existing category
          await this.serviceService.updateServiceCategory(this.category.serviceCategoryId, formData).toPromise();
          this.showToast('Category updated successfully', 'success');
        } else {
          // Create new category
          await this.serviceService.createServiceCategory(formData).toPromise();
          this.showToast('Category created successfully', 'success');
        }

        this.modalController.dismiss({ success: true, saved: true });
      } catch (error) {
        console.error('Error saving category:', error);
        this.showToast(
          this.category ? 'Failed to update category' : 'Failed to create category', 
          'danger'
        );
      } finally {
        loading.dismiss();
      }
    } else {
      this.markCategoryFormTouched();
      this.showToast('Please correct the errors in the form', 'warning');
    }
  }

  private async submitServiceType() {
    if (this.serviceTypeForm.valid) {
      const loading = await this.loadingController.create({
        message: this.serviceType ? 'Updating service type...' : 'Creating service type...'
      });
      await loading.present();

      try {
        const formData = this.serviceTypeForm.value;
        
        if (this.serviceType) {
          // Update existing service type
          await this.serviceService.updateServiceType(this.serviceType.serviceTypeId, formData).toPromise();
          this.showToast('Service type updated successfully', 'success');
        } else {
          // Create new service type
          await this.serviceService.createServiceType(formData).toPromise();
          this.showToast('Service type created successfully', 'success');
        }

        this.modalController.dismiss({ success: true, saved: true });
      } catch (error) {
        console.error('Error saving service type:', error);
        this.showToast(
          this.serviceType ? 'Failed to update service type' : 'Failed to create service type', 
          'danger'
        );
      } finally {
        loading.dismiss();
      }
    } else {
      this.markServiceTypeFormTouched();
      this.showToast('Please correct the errors in the form', 'warning');
    }
  }

  private markFormGroupTouched() {
    Object.keys(this.serviceForm.controls).forEach(key => {
      const control = this.serviceForm.get(key);
      control?.markAsTouched();
    });
  }

  private markCategoryFormTouched() {
    Object.keys(this.categoryForm.controls).forEach(key => {
      const control = this.categoryForm.get(key);
      control?.markAsTouched();
    });
  }

  private markServiceTypeFormTouched() {
    Object.keys(this.serviceTypeForm.controls).forEach(key => {
      const control = this.serviceTypeForm.get(key);
      control?.markAsTouched();
    });
  }

  async dismiss() {
    await this.modalController.dismiss({ success: false });
  }

  private async showToast(message: string, color: 'success' | 'danger' | 'warning' = 'success') {
    const toast = await this.toastController.create({
      message,
      duration: 2000,
      color,
      position: 'top'
    });
    toast.present();
  }

  // Form validation helpers
  isFieldInvalid(fieldName: string): boolean {
    let form;
    if (this.mode === 'category') {
      form = this.categoryForm;
    } else if (this.mode === 'service-type') {
      form = this.serviceTypeForm;
    } else {
      form = this.serviceForm;
    }
    const field = form.get(fieldName);
    return !!(field && field.invalid && field.touched);
  }

  getFieldError(fieldName: string): string {
    let form;
    if (this.mode === 'category') {
      form = this.categoryForm;
    } else if (this.mode === 'service-type') {
      form = this.serviceTypeForm;
    } else {
      form = this.serviceForm;
    }
    const field = form.get(fieldName);
    if (field && field.errors && field.touched) {
      if (field.errors['required']) return `${fieldName} is required`;
      if (field.errors['maxlength']) return `${fieldName} is too long`;
      if (field.errors['min']) return `${fieldName} is too small`;
      if (field.errors['max']) return `${fieldName} is too large`;
    }
    return '';
  }

  // Get current form based on mode
  get currentForm() {
    if (this.mode === 'category') {
      return this.categoryForm;
    } else if (this.mode === 'service-type') {
      return this.serviceTypeForm;
    } else {
      return this.serviceForm;
    }
  }

  // Duration formatting helper
  formatDurationDisplay(minutes: number): string {
    if (!minutes) return '';
    const hours = Math.floor(minutes / 60);
    const mins = minutes % 60;
    if (hours > 0) {
      return `${hours}h ${mins > 0 ? mins + 'm' : ''}`.trim();
    }
    return `${mins}m`;
  }
}
