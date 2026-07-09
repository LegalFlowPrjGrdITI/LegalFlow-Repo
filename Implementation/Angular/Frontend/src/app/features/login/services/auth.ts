import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
@Injectable({
  providedIn: 'root',
})
export class Auth {

private api = 'https://localhost:5001/api/Auth';

  constructor(private http: HttpClient) {}

  login(data: any): Observable<any> {

    return this.http.post(`${this.api}/login`, data);

  }


}
