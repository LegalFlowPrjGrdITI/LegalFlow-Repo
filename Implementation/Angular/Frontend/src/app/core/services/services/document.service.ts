import { environment } from './../../../environments/environment';
// import { HttpClient } from "@angular/common/http";
// import { Injectable } from "@angular/core";
// import { environment } from "../../environments/environment";
// import { AddDocumentResponse, AddDocumentRequest } from "../models/Document/AddDocumentResAndReq";
// import { Observable } from "rxjs";

// @Injectable({
//   providedIn: "root"
// })
// export class DocumentService {
//   private documentUrl = `${environment.BACK_API_URL}document`;

//   constructor(private http: HttpClient) {}

//   AddDocument(payload: AddDocumentRequest): Observable<AddDocumentResponse> {
//     const formData = new FormData();

//     if (payload.categoryId) {
//       formData.append("CategoryId", payload.categoryId);
//     }

//     formData.append("CaseId", payload.caseId);

//     if (payload.sessionId) {
//       formData.append("SessionId", payload.sessionId);
//     }

//     if (payload.consultationId) {
//       formData.append("ConsultationId", payload.consultationId);
//     }

//     formData.append("FormFile", payload.file);

//     return this.http.post<AddDocumentResponse>(
//       `${this.documentUrl}/add`,
//       formData
//     );
//   }




//     UploadDocument(payload: AddDocumentRequest): Observable<UploadDocumentResponse> {

//     const formData = new FormData();

//     formData.append('CaseId', payload.caseId);
//     formData.append('File', payload.file, payload.file.name);
//     // formData.append('IsConfidential', String(payload.isConfidential));

//     return this.http.post<UploadDocumentResponse>(
//       `${this.documentUrl}/upload`,
//       formData
//     );
//   }



// }




// export interface UploadDocumentRequest {
//   caseId: string;
//   file: File;
//   isConfidential: boolean;
// }

// export interface UploadDocumentResponse {
//   statusCode: number;
//   meta: any;
//   succeeded: boolean;
//   message: string;
//   errors: any;
//   errorsBag: any;
//   data: string;
// }


import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { Observable } from "rxjs";
import { AddDocumentResponse, AddDocumentRequest, AddDocumentRequestWithConfidential } from "./../../models/Document/AddDocumentResAndReq";

// ---------------- Get documents by case id ----------------

export interface CaseDocumentDto {
  id: string;
  caseId: string;
  fileName: string;
  filePath: string;
  fileType: string;
  size: number;
  documentCategoryId: string | null;
  documentCategoryName: string | null;
  isConfidential: boolean;
  uploadedByUserId: string;
  createdAt: string;
}

export interface CaseDocumentListResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: CaseDocumentDto[];
}

// ---------------- Upload document ----------------

export interface UploadDocumentResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}

// ---------------- Delete document ----------------

export interface DeleteDocumentResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string | null; // TODO: confirm exact shape on success — retest with a real document id
}

// ---------------- Export document ----------------

export interface ExportDocumentRequest {
  documentId: string;
  format: string; // e.g. 'docx' — TODO: confirm full set of supported formats
}

export interface ExportDocumentResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: any; // TODO: no response sample yet — likely a file URL or base64 blob, confirm
}

// ---------------- Helper: build a viewable/downloadable URL from filePath ----------------

// TODO: confirm this is correct — filePath (e.g. "/uploads/{caseId}/{guid}_name.docx")
// looks like a static file path, not an API route. Assuming it's served directly from
// the backend host root, not under /api/V1. If wrong, ask backend for a dedicated
// GET download endpoint instead, and replace this helper accordingly.
export function buildDocumentUrl(filePath: string): string {
  const backendHost = environment.BACK_API_URL.replace(/\/api\/V1\/?$/, '');
  return `${backendHost}${filePath}`;
}

@Injectable({
  providedIn: "root"
})
export class DocumentService {

  private http = inject(HttpClient);
  private documentUrl = `${environment.BACK_API_URL}document`;

  AddDocument(payload: AddDocumentRequest): Observable<AddDocumentResponse> {

    const formData = new FormData();

    if (payload.categoryId) {
      formData.append("CategoryId", payload.categoryId);
    }

    formData.append("CaseId", payload.caseId);

    if (payload.sessionId) {
      formData.append("SessionId", payload.sessionId);
    }

    if (payload.consultationId) {
      formData.append("ConsultationId", payload.consultationId);
    }

    formData.append("FormFile", payload.file);

    return this.http.post<AddDocumentResponse>(
      `${this.documentUrl}/add`,
      formData
    );
  }

  UploadDocument(payload: AddDocumentRequestWithConfidential): Observable<UploadDocumentResponse> {

    const formData = new FormData();

    formData.append('CaseId', payload.caseId);
    formData.append('File', payload.file, payload.file.name);
    formData.append('IsConfidential', String(payload.isConfidential));

    return this.http.post<UploadDocumentResponse>(
      `${this.documentUrl}/upload`,
      formData
    );
  }

  GetDocumentsByCaseId(caseId: string): Observable<CaseDocumentListResponse> {
    return this.http.get<CaseDocumentListResponse>(
      `${this.documentUrl}/case/${caseId}`
    );
  }

  DeleteDocument(documentId: string): Observable<DeleteDocumentResponse> {
    return this.http.delete<DeleteDocumentResponse>(
      `${this.documentUrl}/delete/${documentId}`
    );
  }

  ExportDocument(payload: ExportDocumentRequest): Observable<ExportDocumentResponse> {
    return this.http.post<ExportDocumentResponse>(
      `${this.documentUrl}/export`,
      payload
    );
  }
}