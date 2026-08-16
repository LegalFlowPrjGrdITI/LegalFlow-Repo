import { SearchClientResponse } from './../models/Client/SearchClientRes';

import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AddClientRequest, AddClientResponse } from '../models/Client/AddClientReqAndResp';

export interface ClientProfileResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: {
    id: string;
    name: string;
    email: string | null;
    phoneNumber: string | null;
    nationalId: string;
    address: string | null;
    city: string | null;
    dateOfBirth: string | null;
    gender: string | null;
    occupation: string | null;
    employer: string | null;
    maritalStatus: string | null;
    notes: string | null;
    preferredContact: string | null;
    status: number;
    emailConfirmed: boolean;
    imageUrl: string | null;
    createdByUserId: string;
    createdAt: string;
  };
}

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

  GetClientById(clientId: string): Observable<ClientProfileResponse> {
    return this.http.get<ClientProfileResponse>(
      `${this.clientUrl}/get-by-id/${clientId}`
    );
  }
}