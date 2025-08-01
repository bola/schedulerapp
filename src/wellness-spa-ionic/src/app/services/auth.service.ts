import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { map, tap } from 'rxjs/operators';
import { ApiService } from './api.service';
import { CurrencyService } from './currency.service';
import { LoginRequest, LoginResponse, User } from '../interfaces/auth.interface';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  private isAuthenticatedSubject = new BehaviorSubject<boolean>(false);
  
  public currentUser$ = this.currentUserSubject.asObservable();
  public isAuthenticated$ = this.isAuthenticatedSubject.asObservable();

  constructor(
    private apiService: ApiService,
    private currencyService: CurrencyService
  ) {
    this.initializeAuth();
  }

  private initializeAuth(): void {
    const token = localStorage.getItem('jwt_token');
    const userData = localStorage.getItem('user_data');
    const tenantCurrency = localStorage.getItem('tenant_currency');
    
    if (token && userData) {
      try {
        const user = JSON.parse(userData);
        this.currentUserSubject.next(user);
        this.isAuthenticatedSubject.next(true);
        
        // Restore tenant currency if available
        if (tenantCurrency) {
          this.currencyService.setCurrency(tenantCurrency);
        }
      } catch (error) {
        console.error('Error parsing stored user data:', error);
        this.logout();
      }
    }
  }

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this.apiService.post<any>('/auth/login', credentials, false)
      .pipe(
        map(response => {
          // API returns {success: true, data: {token, user, tenantId, tenantSubdomain, currency, timeZone}}
          // Convert to LoginResponse format
          if (response.success && response.data) {
            return {
              success: response.success,
              token: response.data.token,
              user: response.data.user,
              tenantId: response.data.tenantId,
              tenantSubdomain: response.data.tenantSubdomain,
              currency: response.data.currency,
              timeZone: response.data.timeZone,
              message: response.message
            } as LoginResponse;
          }
          return response as LoginResponse;
        }),
        tap(response => {
          if (response.success && response.token && response.user) {
            this.setSession(response.token, response.user);
            
            // Set tenant currency if provided
            if (response.currency) {
              this.currencyService.setCurrency(response.currency);
              localStorage.setItem('tenant_currency', response.currency);
            }
            
            // Store tenant timezone if provided
            if (response.timeZone) {
              localStorage.setItem('tenant_timezone', response.timeZone);
            }
          }
        })
      );
  }

  private setSession(token: string, user: User): void {
    localStorage.setItem('jwt_token', token);
    localStorage.setItem('user_data', JSON.stringify(user));
    this.currentUserSubject.next(user);
    this.isAuthenticatedSubject.next(true);
  }

  logout(): void {
    localStorage.removeItem('jwt_token');
    localStorage.removeItem('user_data');
    localStorage.removeItem('tenant_currency');
    localStorage.removeItem('tenant_timezone');
    this.currentUserSubject.next(null);
    this.isAuthenticatedSubject.next(false);
  }

  getCurrentUser(): User | null {
    return this.currentUserSubject.value;
  }

  isAuthenticated(): boolean {
    return this.isAuthenticatedSubject.value;
  }

  getToken(): string | null {
    return localStorage.getItem('jwt_token');
  }

  // Check if token is expired (basic check)
  isTokenExpired(): boolean {
    const token = this.getToken();
    if (!token) return true;

    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      const exp = payload.exp * 1000; // Convert to milliseconds
      return Date.now() >= exp;
    } catch (error) {
      console.error('Error checking token expiration:', error);
      return true;
    }
  }

  // Refresh authentication state
  refreshAuthState(): void {
    if (this.isTokenExpired()) {
      this.logout();
    }
  }
}