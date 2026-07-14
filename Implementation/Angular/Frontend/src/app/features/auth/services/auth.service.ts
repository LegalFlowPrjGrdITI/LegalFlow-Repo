import { environment } from './../../../environments/environment.prod';
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { RegisterDto } from '../models/register.dto';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly http = inject(HttpClient);

  private readonly baseUrl = `${environment.apiUrl}/auth`;

  register(dto: RegisterDto) {

    return this.http.post(
      `${this.baseUrl}/register`,
      dto
    );

  }


  login(data: any): Observable<any> {
    console.log(data)

    return this.http.post('https://localhost:7081/api/V1/Authentication/SignIn', data);

  }


}
