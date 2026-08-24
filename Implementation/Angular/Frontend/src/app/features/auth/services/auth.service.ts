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


  // api/V1/Authentication
  private readonly authUrl = `${environment.BACK_API_URL}Authentication`;

  // api/V1/User
  private readonly userUrl = `${environment.BACK_API_URL}User`;


  register(dto: RegisterDto) {

    return this.http.post(
      `${this.userUrl}/Create`,
      dto
    );

  }


  login(credentials: { email: string; password: string }): Observable<JwtAuthResult> {

    return this.http.post<JwtAuthResult>(
      `${this.authUrl}/SignIn`,
      credentials
    ).pipe(

      tap((res) => {

        this.store.set(res.accessToken);

      }),

    );

  }


  refresh() {

    console.log('REFRESH CALLED');


    return this.http
      .post<{ accessToken: string }>(
        `${this.authUrl}/refresh-token`,
        {},
        {
          withCredentials: true
        }
      )
      .pipe(

        tap((r) => {

          this.store.set(r.accessToken);

        }),

      );

  }


  logout() {

    // التنظيف المحلي لازم يحصل حتى لو نداء السيرفر فشل،
    // وإلا المستخدم بيفضل داخل بحالة قديمة.
    const cleanUp = () => {

      this.store.clear();

      this.router.navigate(['/auth/login']);

    };

    return this.http.post(
      `${this.authUrl}/Logout`,
      {},
      {
        withCredentials: true
      }
    )
    .pipe(

      tap({
        next: cleanUp,
        error: cleanUp
      })

    );

  }


  sendResetPasswordCode(email: string) {

    return this.http.post(
      `${this.authUrl}/SendResetPasswordCode?Email=${email}`,
      {}
    );

  }


  confirmResetPasswordCode(email: string, code: string) {

    return this.http.get(
      `${this.authUrl}/ConfirmResetPasswordCode?Email=${email}&Code=${code}`
    );

  }


  resetPassword(data: any) {

    return this.http.post(
      `${this.authUrl}/ResetPassword`,
      data
    );

  }
}