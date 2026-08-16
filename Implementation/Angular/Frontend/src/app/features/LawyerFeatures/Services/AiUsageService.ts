import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { UserUsageStatus } from '../Models/UserUsageStatus.AI';


@Injectable({ providedIn: 'root' })
export class AiUsageService {
  private apiUrl = environment.BACK_API_URL + 'AIUsage';
// https://localhost:7081/api/V1/AIUsage/status
  constructor(private http: HttpClient) {}

  getUsageStatus(): Observable<UserUsageStatus> {
    return this.http.get<UserUsageStatus>(`${this.apiUrl}/status`);
  }
}
