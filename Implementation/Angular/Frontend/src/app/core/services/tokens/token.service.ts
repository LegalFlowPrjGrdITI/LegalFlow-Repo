// import { CurrentUser,JwtPayload } from './../models/auth-model';
import { Injectable } from '@angular/core';
import { jwtDecode } from 'jwt-decode';

@Injectable({
  providedIn: 'root',
})
export class TokenService {
  private readonly TOKEN_KEY = 'refreshToken';

  
  saveToken(token: string): void {
    localStorage.setItem(this.TOKEN_KEY, token);
  }

  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  removeToken(): void {
    localStorage.removeItem(this.TOKEN_KEY);
  }
  getRole(): string | null {
    const token = this.getToken();
    if (!token) return null;
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return (
        payload.role || payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
      );
    } catch {
      return null;
    }
  }
  private decodeToken(): AppJwtPayload | null {
    // JwtPayload

    const token = this.getToken();

    if (!token) return null;

    try {
      return jwtDecode<AppJwtPayload>(token);
    } catch {
      return null;
    }
  }

  getCurrentUser(): CurrentUser | null {
    const payload = this.decodeToken();

    if (!payload) return null;

    return {
      id: payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'],
      email: payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'],
      role: payload[
        'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
      ] as CurrentUser['role'],
    };
  }

  isTokenExpired(): boolean {
    const payload = this.decodeToken();

    if (!payload) return true;

    const currentTime = Math.floor(Date.now() / 1000);

    return payload.exp < currentTime;
  }

  isAuthenticated(): boolean {
    const token = this.getToken();

    if (!token) return false;

    if (this.isTokenExpired()) {
      this.removeToken();

      return false;
    }

    return true;
  }
}

export interface AppJwtPayload {
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier': string;
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress': string;
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role': string;
  exp: number;
}

export interface CurrentUser {
  id: string;
  email: string;
  role: string;
}
