 import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, catchError, throwError } from 'rxjs';
import { Response } from '../../../../core/models/Response/response-result';
import { environment } from '../../../../environments/environment';
import { DocumentAnalysisDTO } from '../Models/DocumentAnalysisDTO.model';

@Injectable({
  providedIn: 'root',
})
export class DocumentAnalysisService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.BACK_API_URL + 'DocumentAnalysis';

  analyzeDocument(
    file: File,
    categoryId: string,
    lawyerPrompt: string,
  ): Observable<Response<DocumentAnalysisDTO>> {
    const formData = new FormData();
    formData.append('formFile', file);
    formData.append('categoryId', categoryId);
    formData.append('lawyerPrompt', lawyerPrompt);

    return this.http
      .post<Response<DocumentAnalysisDTO>>(`${this.baseUrl}/analyze`, formData)
      .pipe(
        catchError((error: HttpErrorResponse) => {
          let errorMessage = 'حدث خطأ غير متوقع أثناء معالجة المستند.';

          if (error.error) {
            if (typeof error.error === 'object' && error.error.message) {
              errorMessage = error.error.message;
            } else if (typeof error.error === 'string') {
              errorMessage = error.error;
            }
          }

          return throwError(() => new Error(errorMessage));
        })
      );
  }
}