import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface LoginRequest { email: string; password: string; }
export interface AuthResponse { token: string; refreshToken: string; expiration: string; user: UserInfo; }
export interface UserInfo { id: number; email: string; firstName: string; lastName: string; role: string; departmentName?: string; departmentId?: number; }

@Injectable({ providedIn: 'root' })
export class AuthService {
  private url = `${environment.apiUrl}/auth`;

  constructor(private http: HttpClient) {}

  login(req: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.url}/login`, req);
  }

  refresh(token: string, refreshToken: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.url}/refresh`, { token, refreshToken });
  }

  getToken(): string | null { return localStorage.getItem('token'); }
  setSession(res: AuthResponse): void {
    localStorage.setItem('token', res.token);
    localStorage.setItem('refreshToken', res.refreshToken);
    localStorage.setItem('user', JSON.stringify(res.user));
  }
  clearSession(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('user');
  }
  getUser(): UserInfo | null {
    const u = localStorage.getItem('user');
    if (!u) return null;
    try { return JSON.parse(u) as UserInfo; } catch { this.clearSession(); return null; }
  }
  isLoggedIn(): boolean {
    const token = this.getToken();
    if (!token) return false;
    try {
      const payload = JSON.parse(atob(token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')));
      if (typeof payload.exp === 'number' && payload.exp * 1000 <= Date.now()) {
        this.clearSession();
        return false;
      }
    } catch {
      this.clearSession();
      return false;
    }
    return true;
  }
}
