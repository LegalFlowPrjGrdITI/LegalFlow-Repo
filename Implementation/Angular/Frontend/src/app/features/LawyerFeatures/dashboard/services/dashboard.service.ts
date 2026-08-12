import { environment } from '../../../../environments/environment';
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';


export interface LawyerDashboardStatistics {
  activeCasesCount: number;
  wonCasesCount: number;
  upcomingSessionsCount: number;
  newDocumentsCount: number;
}


@Injectable({
  providedIn: 'root'
})
export class DashboardService {


  private http = inject(HttpClient);


  private apiUrl =
    `${environment.BACK_API_URL}LawyerDashboard`;


  GetStatistics(): Observable<LawyerDashboardStatistics> {

    return this.http.get<LawyerDashboardStatistics>(
      `${this.apiUrl}/statistics`
    );

  }

  GetCases(): Observable<any> {
  return this.http.get(
    `${this.apiUrl}/cases`
  );
}

GetUpcomingSessions(): Observable<any> {

 return this.http.get(
   `${this.apiUrl}/upcoming-sessions`
 );

}


}