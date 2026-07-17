import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Response } from '../../../core/models/Response/response-result';
import { environment } from '../../../environments/environment';
import {
  DocumentImprovementResponseDTO,
  ImproveDocuemntSectionsRequestDTO
} from '../models/employee-contract-dto';
@Injectable({
  providedIn: 'root',
})
export class RagService {
  baswUrl = environment.BACK_API_URL + 'Document';

  private readonly _httpClient = inject(HttpClient);

  improveDocumentSections(data: ImproveDocuemntSectionsRequestDTO): Observable<Response<DocumentImprovementResponseDTO>> {
    return this._httpClient.post<Response<DocumentImprovementResponseDTO>>(
      `${this.baswUrl}/improve-sections`,
      // `https://localhost:7081/improve-sections`,
      data,
    );
  }
}
