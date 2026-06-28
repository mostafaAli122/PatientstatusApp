import { inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from '../../../environments/environment';
import { firstValueFrom } from 'rxjs';

export interface LoginRequest {
  userId: string;
  password: string;
  projectId: number;
}

export interface LoginResponse {
  isAuthenticated: boolean;
  token: string;
  userId: string;
  doctorId: number;
  fullName: string;
  projectId: number;
  projectName: string;
  sourceId: number;
}

export interface AdminLoginResponse {
  isAuthenticated: boolean;
  userId: string;
  userName: string;
  name: string;
  adminId: number;
  roles: { roleID: number; roleName: string }[];
}

export interface AdminSession {
  userId: string;
  userName: string;
  name: string;
  adminId: number;
  roles: { roleID: number; roleName: string }[];
  // Role IDs: 1=Dashboard, 5=Dispatcher, 7=SuperAdmin
  isDispatcher: boolean;
  isSuperAdmin: boolean;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  readonly #http   = inject(HttpClient);
  readonly #router = inject(Router);

  readonly currentUser = signal<LoginResponse | null>(null);
  readonly isLoggedIn  = () => this.currentUser() !== null;

  readonly currentAdmin = signal<AdminSession | null>(null);
  readonly isAdminLoggedIn = () => this.currentAdmin() !== null;

  async login(request: LoginRequest): Promise<LoginResponse> {
    const response = await firstValueFrom(
      this.#http.post<LoginResponse>(`${environment.apiUrl}/auth/login`, request)
    );
    if (response.isAuthenticated) {
      localStorage.setItem('access_token', response.token);
      this.currentUser.set(response);
    }
    return response;
  }

  async adminLogin(userId: string, password: string): Promise<AdminLoginResponse> {
    const response = await firstValueFrom(
      this.#http.post<AdminLoginResponse>(`${environment.apiUrl}/auth/admin-login`, { userId, password })
    );
    if (response.isAuthenticated) {
      const session: AdminSession = {
        userId: response.userId,
        userName: response.userName,
        name: response.name,
        adminId: response.adminId,
        roles: response.roles,
        isDispatcher: response.roles.some(r => r.roleID === 5),
        isSuperAdmin: response.roles.some(r => r.roleID === 7)
      };
      localStorage.setItem('admin_session', JSON.stringify(session));
      this.currentAdmin.set(session);
    }
    return response;
  }

  restoreAdminSession(): void {
    const raw = localStorage.getItem('admin_session');
    if (raw) {
      try { this.currentAdmin.set(JSON.parse(raw)); } catch { /* ignore */ }
    }
  }

  logout(): void {
    localStorage.removeItem('access_token');
    localStorage.removeItem('admin_session');
    this.currentUser.set(null);
    this.currentAdmin.set(null);
    this.#router.navigate(['/login']);
  }

  restoreSession(): void {
    const token = localStorage.getItem('access_token');
    if (!token) return;
    // TODO: Validate and decode the JWT to restore currentUser signal without a full re-login.
  }

  getToken(): string | null {
    return localStorage.getItem('access_token');
  }
}
