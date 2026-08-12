import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  LawyerProfileResponse,
  Specialization
} from '../models/model';

@Injectable({
  providedIn: 'root'
})
export class LawyerProfileService {

  private readonly apiUrl =
    'https://localhost:7081/api/V1/Lawyer';

  constructor(private http: HttpClient) {}

  getLawyerById(id: string): Observable<LawyerProfileResponse> {

    return this.http.get<LawyerProfileResponse>(
      `https://localhost:7081/api/V1/Lawyer/GetById/${id}`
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
  /*
   * Add this later when you have the
   * Specialization API endpoint.
   *
   * Example:
   *
   * getSpecializations(): Observable<Specialization[]> {
   *   return this.http.get<Specialization[]>(
   *     'https://localhost:7081/api/V1/Specialization/GetAll'
   *   );
   * }
   */
}
