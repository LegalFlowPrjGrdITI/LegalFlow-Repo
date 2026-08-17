import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedResult, Response } from '../../../core/models/Response/response-result';
import { environment } from '../../../environments/environment';
import { ExportSection } from '../../legal-copilot/models/document-export';
import {
  DocumentImprovementResponseDTO,
  ImproveDocuemntSectionsRequestDTO,
} from '../../legal-copilot/models/employee-contract-dto';
import {
  CaseDocumentResponse,
  DocumentFilterParams,
} from '../CaseManagement/Models/case-documents.model';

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

  getMyCaseDocuments(
    params: DocumentFilterParams,
  ): Observable<Response<PagedResult<CaseDocumentResponse>>> {
    let httpParams = new HttpParams();

    if (params.pageIndex) httpParams = httpParams.set('pageIndex', params.pageIndex.toString());
    if (params.pageSize) httpParams = httpParams.set('pageSize', params.pageSize.toString());
    if (params.selectedDate) httpParams = httpParams.set('selectedDate', params.selectedDate);
    if (params.categoryName && params.categoryName !== 'جميع الأنواع') {
      httpParams = httpParams.set('categoryName', params.categoryName);
    }
    if (params.sortOrder) httpParams = httpParams.set('sortOrder', params.sortOrder);

    if (params.selectedTypes && params.selectedTypes.length > 0) {
      params.selectedTypes.forEach((type) => {
        httpParams = httpParams.append('selectedTypes', type);
      });
    }

    return this._httpClient.get<Response<PagedResult<CaseDocumentResponse>>>(
      `${this.baswUrl}/get-lawyer-case-document-list`,
      { params: httpParams },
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
      `${environment.BACK_API}/api/DocumentExtraction/ocr-to-document`,
      formData,
    );
  }

  // ---------------------------------- Download
  // جلب الملف كـ Blob للتنزيل أو المعاينة
  getDocumentFile(documentId: string): Observable<Blob> {
    return this._httpClient.get(`${this.baswUrl}/${documentId}/file`, {
      responseType: 'blob',
    });
  }

  //----------------------------------- Delete
  deleteCaseDocument(documentId: string): Observable<Response<boolean>> {
    return this._httpClient.delete<Response<boolean>>(`${this.baswUrl}/${documentId}/case-doc`);
  }
}
