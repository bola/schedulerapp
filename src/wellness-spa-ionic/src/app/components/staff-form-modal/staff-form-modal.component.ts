import { Component, OnInit, Input } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ModalController, ToastController } from '@ionic/angular';
import { StaffService } from '../../services/staff.service';
import { CurrencyService } from '../../services/currency.service';
import { 
  Staff, 
  CreateStaffRequest, 
  UpdateStaffRequest,
  StaffFormData 
} from '../../interfaces/staff.interface';

@Component({
  selector: 'app-staff-form-modal',
  templateUrl: './staff-form-modal.component.html',
  styleUrls: ['./staff-form-modal.component.scss'],
  standalone: false
})
export class StaffFormModalComponent implements OnInit {
  @Input() staff?: Staff;
  @Input() mode: 'create' | 'edit' = 'create';

  staffForm!: FormGroup;
  specialties: string[] = [];
  isSubmitting = false;
  showDebugInfo = false; // Set to true for debugging

  constructor(
    private formBuilder: FormBuilder,
    private modalController: ModalController,
    private toastController: ToastController,
    private staffService: StaffService,
    private currencyService: CurrencyService
  ) {}

  ngOnInit() {
    this.initializeForm();
    if (this.staff) {
      this.populateForm();
    }
  }

  get isEditMode(): boolean {
    return this.mode === 'edit' || !!this.staff;
  }

  private initializeForm() {
    this.staffForm = this.formBuilder.group({
      firstName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
      lastName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
      email: ['', [Validators.required, Validators.email]],
      phone: ['', [Validators.required, Validators.pattern(/^(\+234|0)[789]\d{9}$/)]],
      title: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
      bio: ['', [Validators.maxLength(500)]],
      hireDate: [new Date().toISOString(), [Validators.required]],
      hourlyRate: [0, [Validators.required, Validators.min(0), Validators.max(1000)]],
      commissionRate: [0, [Validators.min(0), Validators.max(100)]],
      imageUrl: ['', [this.urlValidator]],
      isActive: [true]
    });
  }

  private populateForm() {
    if (!this.staff) return;

    // Parse specialties from JSON string
    try {
      this.specialties = JSON.parse(this.staff.specialties || '[]');
    } catch {
      this.specialties = [];
    }

    this.staffForm.patchValue({
      firstName: this.staff.firstName,
      lastName: this.staff.lastName,
      email: this.staff.email,
      phone: this.staff.phone,
      title: this.staff.title,
      bio: this.staff.bio,
      hireDate: this.staff.hireDate,
      hourlyRate: this.staff.hourlyRate,
      commissionRate: this.staff.commissionRate,
      imageUrl: this.staff.imageUrl,
      isActive: this.staff.isActive
    });
  }

  // Custom URL validator
  private urlValidator(control: any) {
    if (!control.value) return null;
    
    const urlPattern = /^(https?:\/\/)?([\da-z\.-]+)\.([a-z\.]{2,6})([\/\w \.-]*)*\/?$/;
    return urlPattern.test(control.value) ? null : { invalidUrl: true };
  }

  // Specialty management
  addSpecialty(specialty: string) {
    if (!specialty || !specialty.trim()) return;
    
    const trimmedSpecialty = specialty.trim();
    if (!this.specialties.includes(trimmedSpecialty)) {
      this.specialties.push(trimmedSpecialty);
    }
  }

  removeSpecialty(index: number) {
    this.specialties.splice(index, 1);
  }

  // Form validation helpers
  isFieldInvalid(fieldName: string): boolean {
    const field = this.staffForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  getFieldError(fieldName: string): string {
    const field = this.staffForm.get(fieldName);
    if (!field || !field.errors) return '';

    const errors = field.errors;
    
    if (errors['required']) return `${this.getFieldLabel(fieldName)} is required`;
    if (errors['email']) return 'Please enter a valid email address';
    if (errors['minlength']) return `${this.getFieldLabel(fieldName)} must be at least ${errors['minlength'].requiredLength} characters`;
    if (errors['maxlength']) return `${this.getFieldLabel(fieldName)} must not exceed ${errors['maxlength'].requiredLength} characters`;
    if (errors['min']) return `Value must be at least ${errors['min'].min}`;
    if (errors['max']) return `Value must not exceed ${errors['max'].max}`;
    if (errors['pattern']) {
      if (fieldName === 'phone') return 'Please enter a valid Nigerian phone number (e.g., +2348012345678 or 08012345678)';
      return 'Please enter a valid format';
    }
    if (errors['invalidUrl']) return 'Please enter a valid URL';

    return 'Invalid input';
  }

  private getFieldLabel(fieldName: string): string {
    const labels: { [key: string]: string } = {
      firstName: 'First Name',
      lastName: 'Last Name',
      email: 'Email',
      phone: 'Phone',
      title: 'Job Title',
      bio: 'Bio',
      hireDate: 'Hire Date',
      hourlyRate: 'Hourly Rate',
      commissionRate: 'Commission Rate',
      imageUrl: 'Image URL'
    };
    return labels[fieldName] || fieldName;
  }

  getFormErrors(): any {
    let formErrors: any = {};
    
    Object.keys(this.staffForm.controls).forEach(key => {
      const controlErrors = this.staffForm.get(key)?.errors;
      if (controlErrors) {
        formErrors[key] = controlErrors;
      }
    });
    
    return formErrors;
  }

  // Utility methods
  getFullName(): string {
    const firstName = this.staffForm.get('firstName')?.value || '';
    const lastName = this.staffForm.get('lastName')?.value || '';
    return `${firstName} ${lastName}`.trim();
  }

  onImageError(event: any) {
    console.log('Image load error:', event);
    // Could show a toast or handle image errors here
  }

  getCurrencySymbol(): string {
    return this.currencyService.getCurrencySymbol();
  }

  // Form submission
  async onSubmit() {
    if (!this.staffForm.valid) {
      this.markFormGroupTouched();
      await this.showToast('Please fix the form errors before submitting', 'warning');
      return;
    }

    this.isSubmitting = true;

    try {
      const formValue = this.staffForm.value;
      
      // Prepare the request data
      const staffData = {
        firstName: formValue.firstName,
        lastName: formValue.lastName,
        email: formValue.email,
        phone: formValue.phone,
        title: formValue.title,
        bio: formValue.bio || '',
        specialties: JSON.stringify(this.specialties),
        imageUrl: formValue.imageUrl || '',
        hourlyRate: Number(formValue.hourlyRate),
        commissionRate: Number(formValue.commissionRate),
        hireDate: formValue.hireDate
      };

      let result: Staff | undefined;

      if (this.isEditMode && this.staff) {
        // Update existing staff
        const updateData: UpdateStaffRequest = {
          ...staffData,
          staffId: this.staff.staffId,
          isActive: formValue.isActive
        };
        result = await this.staffService.updateStaff(this.staff.staffId, updateData).toPromise();
        await this.showToast('Staff member updated successfully', 'success');
      } else {
        // Create new staff
        const createData: CreateStaffRequest = staffData;
        result = await this.staffService.createStaff(createData).toPromise();
        await this.showToast('Staff member created successfully', 'success');
      }

      // Close modal and return the result
      await this.modalController.dismiss(result, 'save');

    } catch (error) {
      console.error('Error saving staff:', error);
      await this.showToast('Error saving staff member. Please try again.', 'danger');
    } finally {
      this.isSubmitting = false;
    }
  }

  private markFormGroupTouched() {
    Object.keys(this.staffForm.controls).forEach(key => {
      const control = this.staffForm.get(key);
      control?.markAsTouched();
    });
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

  // Development helpers
  fillSampleData() {
    if (!this.showDebugInfo) return;
    
    this.staffForm.patchValue({
      firstName: 'Sarah',
      lastName: 'Johnson',
      email: 'sarah.johnson@example.com',
      phone: '+1 (555) 123-4567',
      title: 'Senior Massage Therapist',
      bio: 'Experienced massage therapist specializing in deep tissue and Swedish massage.',
      hourlyRate: 85,
      commissionRate: 15,
      imageUrl: 'https://example.com/sarah.jpg',
      isActive: true
    });
    
    this.specialties = ['Deep Tissue Massage', 'Swedish Massage', 'Hot Stone Therapy'];
  }
}