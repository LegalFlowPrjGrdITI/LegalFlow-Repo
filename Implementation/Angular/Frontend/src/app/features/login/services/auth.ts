import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment.prod';
@Injectable({
  providedIn: 'root',
})
export class Auth {

private api = `${environment.apiUrl}/V1/Authentication`;

  constructor(private http: HttpClient) {}

  login(data: any): Observable<any> {

    return this.http.post(`${this.api}/login`, data);

  }


}
