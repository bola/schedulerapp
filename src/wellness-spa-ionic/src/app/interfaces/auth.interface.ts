export interface LoginRequest {
  Email: string;
  Password: string;
  TenantDomain: string;
}

export interface LoginResponse {
  success: boolean;
  token?: string;
  user?: User;
  tenantId?: string;
  tenantSubdomain?: string;
  currency?: string;
  timeZone?: string;
  message?: string;
}

export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  tenantId: string;
}

export interface ApiResponse<T = any> {
  success: boolean;
  data?: T;
  message?: string;
  errors?: string[];
}