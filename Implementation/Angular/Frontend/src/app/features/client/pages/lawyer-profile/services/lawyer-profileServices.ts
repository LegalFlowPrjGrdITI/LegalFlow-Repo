import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { LawyerProfileResponse } from '../models/model';
import { environment } from '../../../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class LawyerProfileService {
  private readonly apiUrl = ` ${environment.BACK_API_URL}Lawyer`;

  constructor(private readonly http: HttpClient) {}

  getLawyerById(id: string): Observable<LawyerProfileResponse> {
    return this.http.get<LawyerProfileResponse>(`${this.apiUrl}/GetById/${id}`);
  }

  createReview(request: { lawyerId: string; clientId: string; rating: number; comment: string }) {
    return this.http.post(` ${environment.BACK_API_URL}Review/Create`, request);
  }
}


//https://localhost:7081/api/V1/Review/create
