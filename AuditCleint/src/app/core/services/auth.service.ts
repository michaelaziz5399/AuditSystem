import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { LoginCredentials, LoginResponse, ChangePasswordRequest } from '../models/auth.models';

export interface UserInfo {
  usernameOrEmployeeCode: string;
  name?: string;
  role?: string;
  email?: string;
  [key: string]: any;
}

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  private readonly API_URL = 'https://localhost:7206/api/Auth/login';
  private readonly CHANGE_PASSWORD_URL = 'https://localhost:7206/api/Auth/change-password';
  private readonly TOKEN_KEY = 'token';
  private readonly USER_KEY = 'audit_user_info';
  private readonly REMEMBER_KEY = 'audit_remember_me';

  // Reactive state signals
  private readonly _token = signal<string | null>(this.getStoredToken());
  private readonly _user = signal<UserInfo | null>(this.getStoredUser());

  readonly token = this._token.asReadonly();
  readonly user = this._user.asReadonly();
  readonly isAuthenticated = computed(() => !!this._token());

  // Friendly computed signals for UI
  readonly userName = computed(() => {
    const u = this._user();
    if (!u) return 'ميكي';
    return (
      u.name ||
      u['fullName'] ||
      u['unique_name'] ||
      u['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] ||
      u['given_name'] ||
      u.usernameOrEmployeeCode ||
      'ميكي'
    );
  });

  readonly userRole = computed(() => {
    const u = this._user();
    if (!u) return 'System Admin';
    return (
      u.role ||
      u['roles'] ||
      u['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ||
      'System Admin'
    );
  });

  /**
   * Log in user with credentials and store token on success
   */
  login(credentials: LoginCredentials): Observable<LoginResponse | string> {
    return this.http.post<LoginResponse | string>(this.API_URL, credentials).pipe(
      tap((response) => {
        const token = this.extractToken(response);
        if (token) {
          this.setToken(token);
        }

        const userInfo = this.extractUserInfo(response, credentials.usernameOrEmployeeCode);
        this.setUser(userInfo);
      })
    );
  }

  /**
   * Change the current user's password via the API.
   * Sends the Bearer token for authenticated access.
   */
  // changePassword(payload: ChangePasswordRequest): Observable<any> {
  //   const token = this.getToken();
  //   const headers = new HttpHeaders({
  //     'Authorization': 'Bearer ' + token,
  //     'Content-Type': 'application/json',
  //   });
  //   return this.http.post<any>('https://localhost:7206/api/Auth/change-password', payload, { headers });
  // }

  changePassword(payload: ChangePasswordRequest): Observable<any> {
    const token = this.getToken();
    console.log('>>> Token inside AuthService:', token); // شوف دي هتطبع إيه؟
    
    const headers = new HttpHeaders({
      'Authorization': 'Bearer ' + token,
      'Content-Type': 'application/json',
    });
    return this.http.post<any>('https://localhost:7206/api/Auth/change-password', payload, { headers });
  }

  isLoggedIn(): boolean {
    const token = this.getToken();
    if (!token || token.trim().length === 0) {
      return false;
    }

    if (this.isTokenExpired(token)) {
      // لو التوكن خلصت صلاحيته، نعمل تسجيل خروج تلقائي ونطرد المستخدم
      this.logout();
      return false;
    }

    return true;
  }

  private isTokenExpired(token: string): boolean {
    try {
      const parts = token.split('.');
      if (parts.length !== 3) return true;

      // فك الـ Payload وجلب تاريخ الانتهاء
      const payload = JSON.parse(atob(parts[1]));
      if (!payload.exp) return false; // لو مفيش exp مفترض إنه صالح أو دائم

      const expirationDate = payload.exp * 1000; // تحويله لمللي ثانية
      return Date.now() >= expirationDate; // هل الوقت الحالي عدى وقت الانتهاء؟
    } catch {
      return true; // لو حصل خطأ في القراءة نعتبره غير صالح لالأمان
    }
  }

  /**
   * Get JWT token from localStorage
   */
  getToken(): string | null {
    const raw =
      localStorage.getItem(this.TOKEN_KEY) ||
      localStorage.getItem('token') ||
      sessionStorage.getItem(this.TOKEN_KEY) ||
      this._token();
    if (!raw) return null;
    return raw.replace(/^"(.*)"$/, '$1').trim();
  }

  /**
   * Set JWT token in localStorage and signal
   */
  setToken(token: string): void {
    localStorage.setItem(this.TOKEN_KEY, token);
    this._token.set(token);
  }

  /**
   * Log out user: remove token, clear state, and redirect to login
   */
  logout(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.USER_KEY);
    this._token.set(null);
    this._user.set(null);
    this.router.navigate(['/login']);
  }

  /**
   * Save remember me preference
   */
  setRememberedIdentifier(identifier: string, remember: boolean): void {
    if (remember) {
      localStorage.setItem(this.REMEMBER_KEY, identifier);
    } else {
      localStorage.removeItem(this.REMEMBER_KEY);
    }
  }

  /**
   * Get remembered username or employee code if previously saved
   */
  getRememberedIdentifier(): string {
    return localStorage.getItem(this.REMEMBER_KEY) || '';
  }

  private getStoredToken(): string | null {
    try {
      return localStorage.getItem(this.TOKEN_KEY);
    } catch {
      return null;
    }
  }

  private getStoredUser(): UserInfo | null {
    try {
      const stored = localStorage.getItem(this.USER_KEY);
      return stored ? JSON.parse(stored) : null;
    } catch {
      return null;
    }
  }

  private setUser(user: UserInfo): void {
    try {
      localStorage.setItem(this.USER_KEY, JSON.stringify(user));
    } catch {
      // ignore storage error
    }
    this._user.set(user);
  }

  private extractToken(response: any): string | null {
    if (!response) return null;
    if (typeof response === 'string') return response;
    if (response.token) return response.token;
    if (response.accessToken) return response.accessToken;
    if (response.jwt) return response.jwt;
    if (response.data?.token) return response.data.token;
    if (response.data?.accessToken) return response.data.accessToken;
    return null;
  }

  private extractUserInfo(response: any, fallbackUsername: string): UserInfo {
    let payloadUser: any = {};
    const token = this.extractToken(response);

    if (token) {
      try {
        const parts = token.split('.');
        if (parts.length === 3) {
          const payload = JSON.parse(atob(parts[1]));
          payloadUser = payload;
        }
      } catch {
        // non-standard or unpadded token payload
      }
    }

    if (response && typeof response === 'object' && response.user) {
      return {
        usernameOrEmployeeCode: response.user.usernameOrEmployeeCode || fallbackUsername,
        ...payloadUser,
        ...response.user,
      };
    }

    return {
      usernameOrEmployeeCode: fallbackUsername,
      name: fallbackUsername,
      role: 'System Admin',
      ...payloadUser,
    };
  }
}
