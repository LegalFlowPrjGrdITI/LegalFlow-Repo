import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  LawyerProfileResponse
} from '../models/model';

@Injectable({
  providedIn: 'root'
})
export class LawyerProfileService {

  private readonly apiUrl =
    'https://localhost:7081/api/V1/Lawyer';

  constructor(
    private readonly http: HttpClient
  ) {}

  getLawyerById(
    id: string
  ): Observable<LawyerProfileResponse> {

    return this.http.get<LawyerProfileResponse>(
      `${this.apiUrl}/GetById/${id}`
    );

}


createReview(request: {
  lawyerId: string;
  clientId:string;
  rating: number;
  comment: string;
}) {

  return this.http.post(
    'https://localhost:7081/api/Review/Create',
    request
  );
}
}
