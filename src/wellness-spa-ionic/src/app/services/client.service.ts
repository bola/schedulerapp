import { Injectable } from '@angular/core';
import { Observable, map, BehaviorSubject } from 'rxjs';
import { ApiService } from './api.service';
import { 
  Client, 
  ClientProfile, 
  ClientNote, 
  ClientConsent,
  ClientCreateRequest, 
  ClientUpdateRequest,
  ClientProfileUpdateRequest,
  ClientNoteCreateRequest,
  ClientSearchParams,
  PaginatedClientResponse,
  ClientStats,
  ClientListItem,
  ClientDetailView
} from '../interfaces/client.interface';

@Injectable({
  providedIn: 'root'
})
export class ClientService {
  private clientsSubject = new BehaviorSubject<Client[]>([]);
  public clients$ = this.clientsSubject.asObservable();

  constructor(private apiService: ApiService) {}

  // Core CRUD Operations
  getClients(page: number = 1, size: number = 10): Observable<PaginatedClientResponse> {
    return this.apiService.get<any>(`/clients?page=${page}&size=${size}`)
      .pipe(
        map(response => response as PaginatedClientResponse)
      );
  }

  getClient(id: number): Observable<Client> {
    return this.apiService.get<any>(`/clients/${id}`)
      .pipe(
        map(response => response.data as Client)
      );
  }

  createClient(clientData: ClientCreateRequest): Observable<Client> {
    return this.apiService.post<any>('/clients', clientData)
      .pipe(
        map(response => response.data as Client)
      );
  }

  updateClient(id: number, clientData: ClientUpdateRequest): Observable<Client> {
    return this.apiService.put<any>(`/clients/${id}`, clientData)
      .pipe(
        map(response => response.data as Client)
      );
  }

  deleteClient(id: number): Observable<boolean> {
    return this.apiService.delete<any>(`/clients/${id}`)
      .pipe(
        map(response => response.success)
      );
  }

  // Search and Filtering
  searchClients(params: ClientSearchParams): Observable<Client[]> {
    const queryParams = new URLSearchParams();
    
    if (params.searchTerm) queryParams.append('searchTerm', params.searchTerm);
    if (params.page) queryParams.append('page', params.page.toString());
    if (params.size) queryParams.append('size', params.size.toString());
    
    const endpoint = params.vipOnly 
      ? '/clients/vip' 
      : params.newClientsOnly 
        ? `/clients/new${params.days ? `?days=${params.days}` : ''}` 
        : `/clients/search?${queryParams.toString()}`;

    return this.apiService.get<any>(endpoint)
      .pipe(
        map(response => response.data as Client[])
      );
  }

  getVipClients(): Observable<Client[]> {
    return this.apiService.get<any>('/clients/vip')
      .pipe(
        map(response => response.data as Client[])
      );
  }

  getNewClients(days: number = 30): Observable<Client[]> {
    return this.apiService.get<any>(`/clients/new?days=${days}`)
      .pipe(
        map(response => response.data as Client[])
      );
  }

  // Client Profile Management
  getClientProfile(clientId: number): Observable<ClientProfile> {
    return this.apiService.get<any>(`/clients/${clientId}/profile`)
      .pipe(
        map(response => response.data as ClientProfile)
      );
  }

  updateClientProfile(clientId: number, profileData: ClientProfileUpdateRequest): Observable<ClientProfile> {
    return this.apiService.put<any>(`/clients/${clientId}/profile`, profileData)
      .pipe(
        map(response => response.data as ClientProfile)
      );
  }

  // Client Notes Management
  getClientNotes(clientId: number): Observable<ClientNote[]> {
    return this.apiService.get<any>(`/clients/${clientId}/notes`)
      .pipe(
        map(response => response.data as ClientNote[])
      );
  }

  addClientNote(clientId: number, noteData: ClientNoteCreateRequest): Observable<ClientNote> {
    return this.apiService.post<any>(`/clients/${clientId}/notes`, noteData)
      .pipe(
        map(response => response.data as ClientNote)
      );
  }

  // Statistics and Analytics
  getClientStats(): Observable<ClientStats> {
    // This would typically be a dedicated endpoint, but we can calculate from existing data
    return this.getClients(1, 1000).pipe(
      map(response => {
        const clients = response.data;
        return {
          totalClients: response.totalCount,
          vipClients: clients.filter(c => c.vipStatus === 'VIP').length,
          newClients: clients.filter(c => c.vipStatus === 'New').length,
          activeClients: clients.filter(c => c.isActive).length,
          totalRevenue: clients.reduce((sum, c) => sum + c.totalSpent, 0),
          averageSpentPerClient: clients.length > 0 
            ? clients.reduce((sum, c) => sum + c.totalSpent, 0) / clients.length 
            : 0
        } as ClientStats;
      })
    );
  }

  // UI Helper Methods
  transformToListItem(client: Client): ClientListItem {
    return {
      clientId: client.clientId,
      fullName: `${client.firstName} ${client.lastName}`,
      email: client.email,
      phone: client.phone,
      vipStatus: client.vipStatus,
      lastVisit: client.lastVisitDate ? new Date(client.lastVisitDate).toLocaleDateString() : 'Never',
      totalVisits: client.totalVisits,
      totalSpent: client.totalSpent,
      statusBadgeColor: this.getStatusBadgeColor(client.vipStatus),
      isActive: client.isActive
    };
  }

  transformToDetailView(client: Client): ClientDetailView {
    return {
      ...client,
      fullName: `${client.firstName} ${client.lastName}`,
      formattedLastVisit: client.lastVisitDate 
        ? new Date(client.lastVisitDate).toLocaleDateString('en-US', {
            year: 'numeric',
            month: 'long',
            day: 'numeric'
          })
        : 'Never visited',
      formattedCreatedDate: new Date(client.createdOn).toLocaleDateString('en-US', {
        year: 'numeric',
        month: 'long',
        day: 'numeric'
      }),
      recentNotes: client.notes?.slice(0, 5) || []
    };
  }

  private getStatusBadgeColor(vipStatus: string): string {
    switch (vipStatus) {
      case 'VIP': return 'primary';
      case 'New': return 'success';
      case 'Regular': return 'medium';
      default: return 'medium';
    }
  }

  // Form Validation Helpers
  validateClientForm(clientData: ClientCreateRequest): { [key: string]: string } {
    const errors: { [key: string]: string } = {};

    if (!clientData.firstName?.trim()) {
      errors['firstName'] = 'First name is required';
    }

    if (!clientData.lastName?.trim()) {
      errors['lastName'] = 'Last name is required';
    }

    if (!clientData.email?.trim()) {
      errors['email'] = 'Email is required';
    } else if (!this.isValidEmail(clientData.email)) {
      errors['email'] = 'Please enter a valid email address';
    }

    if (!clientData.phone?.trim()) {
      errors['phone'] = 'Phone number is required';
    } else if (!this.isValidPhone(clientData.phone)) {
      errors['phone'] = 'Please enter a valid phone number';
    }

    return errors;
  }

  private isValidEmail(email: string): boolean {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
  }

  private isValidPhone(phone: string): boolean {
    // Basic phone validation - can be enhanced based on requirements
    const phoneRegex = /^[\+]?[1-9][\d]{0,15}$/;
    return phoneRegex.test(phone.replace(/[\s\-\(\)]/g, ''));
  }

  // Cache Management
  refreshClients(): void {
    this.getClients(1, 100).subscribe(response => {
      this.clientsSubject.next(response.data);
    });
  }

  // Error Handling Helper
  handleClientError(error: any): string {
    if (error?.error?.errors && Array.isArray(error.error.errors)) {
      return error.error.errors.join(', ');
    } else if (error?.error?.message) {
      return error.error.message;
    } else {
      return 'An unexpected error occurred. Please try again.';
    }
  }
}