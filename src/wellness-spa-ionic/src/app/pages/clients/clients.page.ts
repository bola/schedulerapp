import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { IonicModule, ModalController, ToastController } from '@ionic/angular';
import { Subject, takeUntil, debounceTime, distinctUntilChanged } from 'rxjs';
import { MainLayoutComponent } from '../../components/main-layout/main-layout.component';
import { ClientService } from '../../services/client.service';
import { 
  Client,
  ClientListItem, 
  ClientStats, 
  ClientSearchParams,
  ClientCreateRequest,
  ClientUpdateRequest
} from '../../interfaces/client.interface';

@Component({
  selector: 'app-clients',
  templateUrl: './clients.page.html',
  styleUrls: ['./clients.page.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, IonicModule, MainLayoutComponent]
})
export class ClientsPage implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<string>();

  // Data properties
  clients: ClientListItem[] = [];
  clientStats: ClientStats = {
    totalClients: 0,
    vipClients: 0,
    newClients: 0,
    activeClients: 0,
    totalRevenue: 0,
    averageSpentPerClient: 0
  };

  // UI state properties
  isLoading = true;
  errorMessage = '';
  searchTerm = '';
  activeFilter: 'all' | 'vip' | 'new' = 'all';

  // Pagination properties
  currentPage = 1;
  pageSize = 10;
  totalPages = 1;
  totalClients = 0;

  // Modal and Form properties
  isCreateModalOpen = false;
  isEditModalOpen = false;
  clientForm: FormGroup;
  editingClient: Client | null = null;
  isSubmitting = false;

  constructor(
    private clientService: ClientService,
    private router: Router,
    private formBuilder: FormBuilder,
    private modalController: ModalController,
    private toastController: ToastController
  ) {
    // Initialize the form
    this.clientForm = this.formBuilder.group({
      firstName: ['', [Validators.required, Validators.minLength(2)]],
      lastName: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      phone: ['', [Validators.required, Validators.pattern(/^[\+]?[1-9][\d]{0,15}$/)]],
      vipStatus: ['Regular', Validators.required]
    });

    // Setup debounced search
    this.searchSubject.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      takeUntil(this.destroy$)
    ).subscribe(searchTerm => {
      this.performSearch(searchTerm);
    });
  }

  ngOnInit() {
    this.loadInitialData();
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }

  // Data Loading Methods
  loadInitialData() {
    this.isLoading = true;
    this.errorMessage = '';

    // Load client statistics
    this.clientService.getClientStats()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (stats) => {
          this.clientStats = stats;
        },
        error: (error) => {
          console.error('Error loading client stats:', error);
        }
      });

    // Load clients list
    this.loadClients();
  }

  loadClients() {
    this.isLoading = true;
    this.errorMessage = '';

    const searchParams: ClientSearchParams = {
      page: this.currentPage,
      size: this.pageSize,
      searchTerm: this.searchTerm || undefined,
      vipOnly: this.activeFilter === 'vip',
      newClientsOnly: this.activeFilter === 'new'
    };

    if (this.activeFilter === 'all' && !this.searchTerm) {
      // Use paginated response for general client list
      this.clientService.getClients(this.currentPage, this.pageSize)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (response: any) => {
            this.clients = response.data.map((client: any) => 
              this.clientService.transformToListItem(client)
            );
            this.totalClients = response.totalCount;
            this.totalPages = response.totalPages;
            this.currentPage = response.currentPage;
            this.isLoading = false;
          },
          error: (error: any) => {
            this.handleError(error);
          }
        });
    } else {
      // Use direct array response for filtered/searched results
      const searchObservable = this.activeFilter === 'vip' 
        ? this.clientService.getVipClients()
        : this.activeFilter === 'new'
        ? this.clientService.getNewClients()
        : this.clientService.searchClients(searchParams);

      searchObservable.pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (clientsArray: any) => {
            this.clients = clientsArray.map((client: any) => 
              this.clientService.transformToListItem(client)
            );
            this.totalClients = clientsArray.length;
            this.totalPages = 1;
            this.currentPage = 1;
            this.isLoading = false;
          },
          error: (error: any) => {
            this.handleError(error);
          }
        });
    }
  }

  // Search and Filter Methods
  onSearchChange(event: any) {
    const searchTerm = event.target.value.toLowerCase();
    this.searchTerm = searchTerm;
    this.searchSubject.next(searchTerm);
  }

  performSearch(searchTerm: string) {
    this.currentPage = 1;
    this.loadClients();
  }

  setFilter(filter: 'all' | 'vip' | 'new') {
    if (this.activeFilter !== filter) {
      this.activeFilter = filter;
      this.currentPage = 1;
      this.searchTerm = '';
      this.loadClients();
    }
  }

  // Pagination Methods
  previousPage() {
    if (this.currentPage > 1) {
      this.currentPage--;
      this.loadClients();
    }
  }

  nextPage() {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
      this.loadClients();
    }
  }

  // Client Action Methods
  viewClientDetail(client: ClientListItem) {
    this.router.navigate(['/clients', client.clientId]);
  }

  editClient(client: ClientListItem, event: Event) {
    event.stopPropagation();
    this.router.navigate(['/clients', client.clientId, 'edit']);
  }

  openAddClientModal() {
    this.router.navigate(['/clients', 'add']);
  }

  // Utility Methods
  getClientInitials(client: ClientListItem): string {
    const names = client.fullName.split(' ');
    const firstInitial = names[0]?.charAt(0).toUpperCase() || '';
    const lastInitial = names[names.length - 1]?.charAt(0).toUpperCase() || '';
    return firstInitial + lastInitial;
  }

  trackByClientId(index: number, client: ClientListItem): number {
    return client.clientId;
  }

  // Error Handling
  handleError(error: any) {
    this.isLoading = false;
    this.errorMessage = this.clientService.handleClientError(error);
    console.error('Client page error:', error);
  }

  retry() {
    this.loadInitialData();
  }

  // Client CRUD Operations
  openCreateModal() {
    this.editingClient = null;
    this.clientForm.reset({
      firstName: '',
      lastName: '',
      email: '',
      phone: '',
      vipStatus: 'Regular'
    });
    this.isCreateModalOpen = true;
  }

  openEditModal(client: ClientListItem) {
    // Load full client details for editing
    this.clientService.getClient(client.clientId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (fullClient: Client) => {
          this.editingClient = fullClient;
          this.clientForm.patchValue({
            firstName: fullClient.firstName,
            lastName: fullClient.lastName,
            email: fullClient.email,
            phone: fullClient.phone,
            vipStatus: fullClient.vipStatus
          });
          this.isEditModalOpen = true;
        },
        error: (error) => {
          this.showToast('Error loading client details', 'danger');
        }
      });
  }

  closeModal() {
    this.isCreateModalOpen = false;
    this.isEditModalOpen = false;
    this.editingClient = null;
    this.clientForm.reset();
  }

  async saveClient() {
    if (this.clientForm.invalid || this.isSubmitting) {
      this.markFormGroupTouched();
      return;
    }

    this.isSubmitting = true;
    const formData = this.clientForm.value;

    const clientData: ClientCreateRequest = {
      firstName: formData.firstName,
      lastName: formData.lastName,
      email: formData.email,
      phone: formData.phone,
      vipStatus: formData.vipStatus
    };

    if (this.editingClient) {
      // Update existing client
      const updateData: ClientUpdateRequest = {
        ...clientData,
        clientId: this.editingClient.clientId,
        isActive: this.editingClient.isActive
      };

      this.clientService.updateClient(this.editingClient.clientId, updateData)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (updatedClient: Client) => {
            this.showToast('Client updated successfully', 'success');
            this.closeModal();
            this.loadClients();
            this.isSubmitting = false;
          },
          error: (error) => {
            this.showToast('Error updating client', 'danger');
            this.isSubmitting = false;
          }
        });
    } else {
      // Create new client
      this.clientService.createClient(clientData)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (newClient: Client) => {
            this.showToast('Client created successfully', 'success');
            this.closeModal();
            this.loadClients();
            this.loadInitialData(); // Refresh stats
            this.isSubmitting = false;
          },
          error: (error) => {
            this.showToast('Error creating client', 'danger');
            this.isSubmitting = false;
          }
        });
    }
  }

  async deleteClient(client: ClientListItem) {
    // You might want to add a confirmation dialog here
    this.clientService.deleteClient(client.clientId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (success: boolean) => {
          if (success) {
            this.showToast('Client deleted successfully', 'success');
            this.loadClients();
            this.loadInitialData(); // Refresh stats
          } else {
            this.showToast('Error deleting client', 'danger');
          }
        },
        error: (error) => {
          this.showToast('Error deleting client', 'danger');
        }
      });
  }

  // Form Validation Helper
  markFormGroupTouched() {
    Object.keys(this.clientForm.controls).forEach(key => {
      const control = this.clientForm.get(key);
      if (control) {
        control.markAsTouched();
      }
    });
  }

  getFieldError(fieldName: string): string {
    const control = this.clientForm.get(fieldName);
    if (control && control.errors && control.touched) {
      if (control.errors['required']) {
        return `${fieldName.charAt(0).toUpperCase() + fieldName.slice(1)} is required`;
      }
      if (control.errors['email']) {
        return 'Please enter a valid email address';
      }
      if (control.errors['minlength']) {
        return `${fieldName.charAt(0).toUpperCase() + fieldName.slice(1)} must be at least ${control.errors['minlength'].requiredLength} characters`;
      }
      if (control.errors['pattern']) {
        return 'Please enter a valid phone number';
      }
    }
    return '';
  }

  // Toast Helper
  async showToast(message: string, color: 'success' | 'danger' | 'warning' = 'success') {
    const toast = await this.toastController.create({
      message,
      duration: 3000,
      color,
      position: 'bottom',
      buttons: [
        {
          text: 'Dismiss',
          role: 'cancel'
        }
      ]
    });
    await toast.present();
  }

  // Refresh method for pull-to-refresh (if needed)
  refresh(event?: any) {
    this.loadInitialData();
    if (event) {
      event.target.complete();
    }
  }
}