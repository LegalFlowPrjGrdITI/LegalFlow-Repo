import { inject, Injectable } from "@angular/core";
import { environment } from "../../environments/environment";
import { Observable } from "rxjs";
import { HttpClient } from "@angular/common/http";
import { LawyersListResponse } from "../models/Lawyer/GetLawyerListResAndReq";



@Injectable({
  providedIn: 'root'
})
export class LawyerService {

  private http = inject(HttpClient);
  private lawyerUrl = `${environment.BACK_API_URL}Lawyer`;

  // ...existing methods...

  GetLawyersList(): Observable<LawyersListResponse> {
    return this.http.post<LawyersListResponse>(
      `${this.lawyerUrl}/LawyersList?id=null`,
      null
    );
  }
}