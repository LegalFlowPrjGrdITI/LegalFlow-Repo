import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Response } from '../../../../core/models/Response/response-result';
import { environment } from '../../../../environments/environment';
import { DocumentAnalysisDTO } from '../Models/DocumentAnalysisDTO.model';

@Injectable({
  providedIn: 'root',
})
export class DocumentAnalysisService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.BACK_API_URL + 'DocumentAnalysis'; // استبدل بالرابط الخاص بـ API Backend

  analyzeDocument(
    file: File,
    categoryId: string,
    lawyerPrompt: string,
  ): Observable<Response<DocumentAnalysisDTO>> {
    const formData = new FormData();
    formData.append('formFile', file);
    formData.append('categoryId', categoryId);
    formData.append('lawyerPrompt', lawyerPrompt);

    return this.http.post<Response<DocumentAnalysisDTO>>(`${this.baseUrl}/analyze`, formData);
  }
}
