import { environment } from './../../../environments/environment';
import { LawyersListResponse } from './../../models/Lawyer/GetLawyerListResAndReq';
import { inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { HttpClient } from "@angular/common/http";



@Injectable({
  providedIn: 'root'
})
export class LawyerService {

  private http = inject(HttpClient);
  private lawyerUrl = `${environment.BACK_API_URL}Lawyer`;


  GetLawyersList(): Observable<LawyersListResponse> {
    return this.http.post<LawyersListResponse>(
      `${this.lawyerUrl}/LawyersList?id=null`,
      null
    );
  }
}