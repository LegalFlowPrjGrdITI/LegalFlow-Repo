import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Response } from '../../../../core/models/Response/response-result';
import { environment } from '../../../../environments/environment';
import { DocumentCategoryDTO } from '../../DocumentLibarary/Models/documentCategory.dto';

@Injectable({ providedIn: 'root' })
export class DocumentCategoryService {
  baseUrl = environment.BACK_API_URL + 'DocumentCategory';
  private readonly _httpClient = inject(HttpClient);

  getAllDocumentCategory(): Observable<Response<DocumentCategoryDTO[]>> {
    return this._httpClient.get<Response<DocumentCategoryDTO[]>>(`${this.baseUrl}/get-all`);
  }
}
