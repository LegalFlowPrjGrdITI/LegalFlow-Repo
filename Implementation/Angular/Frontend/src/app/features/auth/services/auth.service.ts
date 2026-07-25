import { environment } from './../../../environments/environment';
// import { environment } from './../../../environments/environment.prod';
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { RegisterDto } from '../models/register.dto';
import { Observable } from 'rxjs';


@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly http = inject(HttpClient);

  // private readonly baseUrl = `${environment.apiUrl}/Authentication`;
  private readonly baseUrl = `${environment.BACK_API_URL}`;

  register(dto: RegisterDto) {

    return this.http.post(
      `${this.baseUrl}User/Create`,
      dto
    );

  }


  login(data: any): Observable<any> {
    console.log(data)

    return this.http.post("https://localhost:7081/api/V1/Authentication/SignIn", data);

    return this.http.post(`${this.baseUrl}Authentication/SignIn`, data);
    return this.http.post('https://localhost:7081/api/V1/Authentication/SignIn', data);

    return this.http.post(`https://localhost:7081/api/V1/Authentication/SignIn`, data);
    // return this.http.post('https://localhost:7081/api/V1/Authentication/SignIn', data);

  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('refreshToken');

    window.location.href = '/login';
  }

  sendResetPasswordCode(email: string) {

    return this.http.post(
      `${this.baseUrl}Authentication/SendResetPasswordCode?Email=${email}`,
      {}
    );

  }

  confirmResetPasswordCode(email: string, code: string) {

    return this.http.get(
      `${this.baseUrl}Authentication/ConfirmResetPasswordCode?Email=${email}&Code=${code}`
    );

  }



  resetPassword(data: any) {

    return this.http.post(
      `${this.baseUrl}Authentication/ResetPassword`,
      data
    );

  }


}
