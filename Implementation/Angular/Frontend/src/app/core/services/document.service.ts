import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { environment } from "../../environments/environment";
import { AddDocumentResponse, AddDocumentRequest } from "../models/Document/AddDocumentResAndReq";
import { Observable } from "rxjs";

@Injectable({
  providedIn: "root"
})
export class DocumentService {
  private documentUrl = `${environment.BACK_API_URL}document`;

  constructor(private http: HttpClient) {}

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




    UploadDocument(payload: AddDocumentRequest): Observable<UploadDocumentResponse> {

    const formData = new FormData();

    formData.append('CaseId', payload.caseId);
    formData.append('File', payload.file, payload.file.name);
    // formData.append('IsConfidential', String(payload.isConfidential));

    return this.http.post<UploadDocumentResponse>(
      `${this.documentUrl}/upload`,
      formData
    );
  }


}




export interface UploadDocumentRequest {
  caseId: string;
  file: File;
  isConfidential: boolean;
}

export interface UploadDocumentResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}