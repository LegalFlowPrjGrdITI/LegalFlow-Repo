import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class Auth {

  constructor(private http: HttpClient) {}

  login(data: any): Observable<any> {
    const url = `${environment.apiUrl}/auth/login`;
    return this.http.post(url, data);
  }

}
