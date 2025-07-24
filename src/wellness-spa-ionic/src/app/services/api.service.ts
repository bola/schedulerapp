import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map, tap } from 'rxjs/operators';
import { environment } from '../../environments/environment';
import { ApiResponse } from '../interfaces/auth.interface';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private baseUrl = environment.apiUrl;
  private apiVersion = environment.apiVersion;

  constructor(private http: HttpClient) {}

  private getUrl(endpoint: string): string {
    return `${this.baseUrl}${this.apiVersion}${endpoint}`;
  }

  private getHeaders(includeAuth: boolean = true): HttpHeaders {
    let headers = new HttpHeaders({
      'Content-Type': 'application/json'
    });

    // Add JWT token if available and requested
    if (includeAuth) {
      const token = localStorage.getItem('jwt_token');
      if (token) {
        headers = headers.set('Authorization', `Bearer ${token}`);
      }
    }

    return headers;
  }


  private handleError(error: HttpErrorResponse): Observable<never> {
    console.error('API Error:', error);
    console.error('Error Status:', error.status);
    console.error('Error URL:', error.url);
    console.error('Error Body:', error.error);
    
    let errorMessage = 'An unknown error occurred';
    
    if (error.error instanceof ErrorEvent) {
      // Client-side error
      errorMessage = error.error.message;
    } else {
      // Server-side error
      errorMessage = error.error?.message || `Error Code: ${error.status}`;
    }
    
    return throwError(() => new Error(errorMessage));
  }

  get<T>(endpoint: string, includeAuth: boolean = true): Observable<ApiResponse<T>> {
    const url = this.getUrl(endpoint);
    const headers = this.getHeaders(includeAuth);
    
    return this.http.get<ApiResponse<T>>(url, { headers })
      .pipe(
        catchError(this.handleError)
      );
  }

  post<T>(endpoint: string, data: any, includeAuth: boolean = true): Observable<ApiResponse<T>> {
    const url = this.getUrl(endpoint);
    const headers = this.getHeaders(includeAuth);
    
    console.log('API POST Request:', url);
    console.log('Request Headers:', headers.keys().map((key: string) => `${key}: ${headers.get(key)}`));
    console.log('Request Body:', data);
    
    return this.http.post<ApiResponse<T>>(url, data, { headers })
      .pipe(
        tap(response => {
          console.log('API POST Response:', response);
        }),
        catchError(this.handleError)
      );
  }

  put<T>(endpoint: string, data: any, includeAuth: boolean = true): Observable<ApiResponse<T>> {
    const url = this.getUrl(endpoint);
    const headers = this.getHeaders(includeAuth);
    
    return this.http.put<ApiResponse<T>>(url, data, { headers })
      .pipe(
        catchError(this.handleError)
      );
  }

  delete<T>(endpoint: string, includeAuth: boolean = true): Observable<ApiResponse<T>> {
    const url = this.getUrl(endpoint);
    const headers = this.getHeaders(includeAuth);
    
    return this.http.delete<ApiResponse<T>>(url, { headers })
      .pipe(
        catchError(this.handleError)
      );
  }
}