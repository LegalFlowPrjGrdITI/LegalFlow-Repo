import { SearchClientResponse } from './../models/Client/SearchClientRes';

import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AddClientRequest, AddClientResponse } from '../models/Client/AddClientReqAndResp';

@Injectable({
  providedIn: 'root'
})
export class ClientService {

    http =inject( HttpClient);
  // ...existing properties...
  private clientUrl = `${environment.BACK_API_URL}client`;

  // ...existing methods...

  AddClient(payload: AddClientRequest): Observable<AddClientResponse> {
    return this.http.post<AddClientResponse>(
      `${this.clientUrl}/add`,
      payload
    );
  }


  SearchClient(searchTerm: string): Observable<SearchClientResponse> {

    const params = new HttpParams().set('SearchTerm', searchTerm);

    return this.http.get<SearchClientResponse>(
      `${this.clientUrl}/search`,
      { params }
    );
  }
}