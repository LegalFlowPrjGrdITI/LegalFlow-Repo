import { Injectable } from '@angular/core';
import { jwtDecode } from 'jwt-decode';

export interface JwtPayload {
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name': string;
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier': string;
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress': string;

  PhoneNumber: string;
  Id: string;

  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role': string;

  exp: number;
  iss: string;
  aud: string;
}

@Injectable({
  providedIn: 'root'
})
export class JwtService {

  private readonly TOKEN_KEY = 'token';

  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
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
      this.decodeToken()?.[
        'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'
      ] ?? null
    );
  }

  getUserName(): string | null {
    return (
      this.decodeToken()?.[
        'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'
      ] ?? null
    );
  }

  getRole(): string | null {
    return (
      this.decodeToken()?.[
        'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
      ] ?? null
    );
  }

  getPhoneNumber(): string | null {
    return this.decodeToken()?.PhoneNumber ?? null;
  }

  isTokenExpired(): boolean {
    const payload = this.decodeToken();

    if (!payload) {
      return true;
    }

    return payload.exp * 1000 < Date.now();
  }

  isLoggedIn(): boolean {
    return !!this.getToken() && !this.isTokenExpired();
  }
}