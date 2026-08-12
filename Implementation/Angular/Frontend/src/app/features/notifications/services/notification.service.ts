import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';
import { NotificationModel } from '../models/notification.model';


@Injectable({
  providedIn:'root'
})
export class NotificationService {


private readonly http = inject(HttpClient);


private readonly baseUrl =
`${environment.BACK_API_URL}Notification`;



getMyNotifications(): Observable<any>{

 return this.http.get<any>(
   `${this.baseUrl}/mine`
 );

}



markAsRead(id:string): Observable<any>{

 return this.http.put<any>(
   `${this.baseUrl}/mark-read/${id}`,
   {}
 );

}


}