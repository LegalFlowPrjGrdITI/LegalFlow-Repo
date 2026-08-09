import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Response } from '../../../../core/models/Response/response-result';
import { environment } from '../../../../environments/environment';
import { LawyerCaseDTO } from '../models/lawyer.case.dto';

@Injectable({ providedIn: 'root' })
export class CasesService {
  baseUrl = environment.BACK_API_URL + 'Case';
  private readonly _httpClient = inject(HttpClient);

  getAllCasesForLawyer(): Observable<Response<LawyerCaseDTO[]>> {
    return this._httpClient.get<Response<LawyerCaseDTO[]>>(
      `${this.baseUrl}/get-all-cases-for-lawyer`,
    );
  }
}
