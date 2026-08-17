import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Response } from '../../../../core/models/Response/response-result';
import { environment } from '../../../../environments/environment';
import { ExportSection } from '../../../legal-copilot/models/document-export';
import {
  DocumentImprovementResponseDTO,
  ImproveDocuemntSectionsRequestDTO,
} from '../../../legal-copilot/models/employee-contract-dto';

export interface DocumentListItem {
  id: string;
  fileName: string;
}

export interface DocumentJsonResponse {
  documentTitle: string | null;
  sections: ExportSection[];
}

@Injectable({ providedIn: 'root' })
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

  getMyDocuments(catId: string): Observable<Response<DocumentListItem[]>> {
    return this._httpClient.get<Response<DocumentListItem[]>>(
      `${this.baswUrl}/get-by-lawyer/${catId}`,
    );
  }

  getDocumentJson(documentId: string): Observable<Response<DocumentJsonResponse>> {
    return this._httpClient.get<Response<DocumentJsonResponse>>(
      `${this.baswUrl}/get-document-json-by-id`,
      { params: { Id: documentId } },
    );
  }

  extractDocument(file: File): Observable<Response<DocumentJsonResponse>> {
    const formData = new FormData();
    formData.append('file', file);

    return this._httpClient.post<Response<DocumentJsonResponse>>(
      // ` ${environment.BACK_API}DocumentExtraction/ocr-to-document`,
      `https://localhost:7081/api/DocumentExtraction/ocr-to-document`,
      formData,
    );
  }
}
