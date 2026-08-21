import { inject, Injectable } from '@angular/core';
import { jwtDecode } from 'jwt-decode';
import { TokenStorageService } from './token-storage.service';

export interface JwtPayload {
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name': string;
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier': string;
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress': string;

  PhoneNumber: string;
  Id: string;
  IsSupervisor: string;
  SupervisorLawyerId: string;
  SupervisorName: string;

  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role': string;

  exp: number;
  iss: string;
  aud: string;
}

@Injectable({
  providedIn: 'root',
})
export class JwtService {
  private readonly ACCESS_TOKEN_KEY = 'token';
  private readonly REFRESH_TOKEN_KEY = 'refreshToken';
  private readonly store = inject(TokenStorageService);

  getToken(): string | null {
    return this.store.get();
  }

  saveTokens(accessToken: string): void {
    this.store.set(accessToken);
  }
  clearTokens(): void {
    this.store.clear();
  }

  decodeToken(): JwtPayload | null {
    const token = this.getToken();

    if (!token) {
      return null;
    }

    try {
      return jwtDecode<JwtPayload>(token);
    } catch (error) {
      console.error('Invalid JWT Token', error);
      return null;
    }
  }

  getUserId(): string | null {
    return this.decodeToken()?.Id ?? null;
  }

  getEmail(): string | null {
    return (
      this.decodeToken()?.['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'] ??
      null
    );
  }

  getUserName(): string | null {
    return (
      this.decodeToken()?.['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] ?? null
    );
  }

  getRole(): string | null {
    return (
      this.decodeToken()?.['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ?? null
    );
  }

  getIsSupervisor(): boolean {
    const val = this.decodeToken()?.IsSupervisor;
    // If claim is missing (old token), default to true (assume supervisor)
    return val === undefined || val === null || val === '' ? true : val.toLowerCase() === 'true';
  }

  getSupervisorLawyerId(): string | null {
    const id = this.decodeToken()?.SupervisorLawyerId;
    return id && id !== '' ? id : null;
  }

  getSupervisorName(): string | null {
    const name = this.decodeToken()?.SupervisorName;
    return name && name !== '' ? name : null;
  }

  getPhoneNumbera(): string | null {
    return this.decodeToken()?.PhoneNumber ?? null;
  }

  private isTokenExpired(token: string): boolean {
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      const exp = payload.exp * 1000;
      return Date.now() >= exp;
    } catch {
      return true;
    }
  }
  isLoggedIn(): boolean {
    const token = this.getToken();
    if (!token) return false;
    return !this.isTokenExpired(token);
  }
}
