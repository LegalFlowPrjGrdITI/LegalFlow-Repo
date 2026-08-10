import { environment } from './../../../environments/environment';
// import { environment } from './../../../environments/environment.prod';
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { JwtAuthResult } from '../models/JwtAuthResult';
import { RegisterDto } from '../models/register.dto';
import { JwtService } from './Decode.service';
import { TokenStorageService } from './token-storage.service';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly jwtService = inject(JwtService);
  private readonly router = inject(Router);
  private readonly store = inject(TokenStorageService);

  private readonly baseUrl = `${environment.BACK_API_URL}Authentication`;
  // private readonly baseUrl = `${environment.BACK_API_URL}`;

  register(dto: RegisterDto) {
    return this.http.post(`${this.baseUrl}User/Create`, dto);
  }

  login(credentials: { email: string; password: string }): Observable<JwtAuthResult> {
    return this.http.post<JwtAuthResult>(`${this.baseUrl}/SignIn`, credentials).pipe(
      tap((res) => {
        this.store.set(res.accessToken);
      }),
    );
  }
  refresh() {
    // console.log(`enter in refresh api : ${this.baseUrl}/refresh-token`);
    return this.http
      .post<{ accessToken: string }>(`${this.baseUrl}/refresh-token`, {}, { withCredentials: true })
      .pipe(
        tap((r) => {
          this.store.set(r.accessToken);
          // console.log('new access token : ', r.accessToken);
        }),
      );
  }

  logout() {
    return this.http.post(`${this.baseUrl}/Logout`, {}, { withCredentials: true }).pipe(
      tap(() => {
        this.store.clear();
        this.router.navigate(['/auth/login']);
      }),
    );
  }

  sendResetPasswordCode(email: string) {
    return this.http.post(`${this.baseUrl}/SendResetPasswordCode?Email=${email}`, {});
  }

  confirmResetPasswordCode(email: string, code: string) {
    return this.http.get(`${this.baseUrl}/ConfirmResetPasswordCode?Email=${email}&Code=${code}`);
  }

  resetPassword(data: any) {
    return this.http.post(`${this.baseUrl}/ResetPassword`, data);
  }
getUserId(): string {
  const token = this.store.get();
  if (!token) return '';

  // استخدام any أو Cast للحصول على الـ claims بدون اعتراض من TypeScript
  const decoded = this.jwtService.decodeToken() as any;
  if (!decoded) return '';

  // ASP.NET Core عادةً بيخزن الـ UserId تحت الـ Claim بتاع Microsoft أو sub أو uid
  return (
    decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] ||
    decoded['nameidentifier'] ||
    decoded['sub'] ||
    decoded['uid'] ||
    ''
  );
}
}
