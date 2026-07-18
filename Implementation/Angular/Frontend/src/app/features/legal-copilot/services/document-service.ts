import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Response } from '../../../core/models/Response/response-result';
import { environment } from '../../../environments/environment';
import { ExportSection } from '../models/document-export';
import {
  DocumentImprovementResponseDTO,
  ImproveDocuemntSectionsRequestDTO,
} from '../models/employee-contract-dto';
@Injectable({
  providedIn: 'root',
})
export class DocumentService {
  baswUrl = environment.BACK_API_URL + 'Document';

  private readonly _httpClient = inject(HttpClient);

  improveDocumentSections(
    data: ImproveDocuemntSectionsRequestDTO,
  ): Observable<Response<DocumentImprovementResponseDTO>> {
    return this._httpClient.post<Response<DocumentImprovementResponseDTO>>(
      `${this.baswUrl}/improve-sections`,
      data,
    );
  }

  generateDocument(documentTitle: string, sections: ExportSection[]): Observable<Response<string>> {
    console.log({
      generateDocumentRequest: {
        documentTitle,
        sections,
      },
    });
    return this._httpClient.post<Response<string>>(`${this.baswUrl}/generate-document`, {
      generateDocumentRequest: { documentTitle, sections },
    });
  }
  export(documentId: string, format: 'pdf' | 'docx'): Observable<Blob> {
    return this._httpClient.post(
      `${this.baswUrl}/export`,
      { documentId, format },
      { responseType: 'blob' },
    );
  }

  uploadToCase(file: File, caseId: string, documentCategoryId?: string): Observable<Response<any>> {
    const formData = new FormData();
    formData.append('File', file);
    formData.append('CaseId', caseId);
    if (documentCategoryId) formData.append('DocumentCategoryId', documentCategoryId);
    formData.append('IsConfidential', 'false');

    return this._httpClient.post<Response<any>>(`${this.baswUrl}/upload`, formData);
  }
}
