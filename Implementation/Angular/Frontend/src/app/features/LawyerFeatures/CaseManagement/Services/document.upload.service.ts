import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { Response } from '../../../../core/models/Response/response-result';
import { environment } from '../../../../environments/environment';
import { UploadedDocument } from '../Models/upload-document.model';
import { Observable, catchError, throwError } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class DocumentUploadService {
  private http = inject(HttpClient);
  private readonly apiUrl = `${environment.BACK_API_URL}Document`;

  // Reactive state management using Angular Signals
  documents = signal<UploadedDocument[]>([]);
  errorBanner = signal<string | null>(null);

  // Send pending documents to the backend API
  uploadDocumentsToApi(): Observable<Response<string>> {
    const formData = new FormData();
    const currentDocs = this.documents();

    currentDocs.forEach((doc, index) => {
      // Bind properties using array index notation matching the C# DTO
      formData.append(`Files[${index}].FormFile`, doc.file);
      formData.append(`Files[${index}].FileName`, doc.fileName);

      // Pass GUIDs matching your C# Guid properties
      formData.append(`Files[${index}].CategoryId`, doc.category);
      formData.append(`Files[${index}].CaseId`, doc.relatedCase);

      // Convert confidentiality string/boolean as required
      const isConfidential = doc.confidentialityLevel !== 'عام';
      formData.append(`Files[${index}].IsConfidential`, String(isConfidential));
    });

    // استخدام Endpoint الصحيح مع المتغير المعرف سابقاً
    return this.http
      .post<Response<string>>(`${this.apiUrl}/add-documents-by-lawyer`, formData)
      .pipe(
        catchError((error: HttpErrorResponse) => {
          let errorMessage = 'حدث خطأ غير متوقع أثناء الرفع.';

          // 1. التعامل مع استجابات HTML (مثل 404 Not Found أو 500 Internal Error)
          if (typeof error.error === 'string' && error.error.includes('<!DOCTYPE html>')) {
            if (error.status === 404) {
              errorMessage = 'مسار الرفع غير موجود على الخادم (404 Not Found).';
            } else {
              errorMessage = `حدث خطأ في الاتصال بالخادم (${error.status}).`;
            }
          }
          // 2. التعامل مع استجابات JSON القادمة من الـ API أو FileUploadBehavior
          else if (error.error && typeof error.error === 'object') {
            errorMessage = error.error.message || error.error.title || errorMessage;
          } 
          else if (typeof error.error === 'string') {
            errorMessage = error.error;
          }

          return throwError(() => new Error(errorMessage));
        })
      );
  }

  // CRUD Operations
  addFiles(files: FileList | File[]) {
    const newDocs: UploadedDocument[] = Array.from(files).map((file, idx) => ({
      id: Date.now().toString() + idx,
      file,
      fileName: file.name,
      fileSizeMB: parseFloat((file.size / (1024 * 1024)).toFixed(1)),
      fileType: this.getFileType(file.name),
      status: 'pending',
      progress: 0,
      title: file.name.replace(/\.[^/.]+$/, ''),
      description: '',
      category: 'عام',
      relatedCase: 'غير محدد',
      tags: [],
      confidentialityLevel: 'عام',
    }));

    this.documents.update((docs) => [...docs, ...newDocs]);
  }

  updateDocument(id: string, updatedFields: Partial<UploadedDocument>) {
    this.documents.update((docs) =>
      docs.map((doc) => (doc.id === id ? { ...doc, ...updatedFields } : doc)),
    );
  }

  deleteDocument(id: string) {
    this.documents.update((docs) => docs.filter((doc) => doc.id !== id));
  }

  clearError() {
    this.errorBanner.set(null);
  }

  private getFileType(fileName: string): 'pdf' | 'docx' | 'jpg' | 'png' {
    const ext = fileName.split('.').pop()?.toLowerCase();
    if (ext === 'pdf') return 'pdf';
    if (ext === 'docx' || ext === 'doc') return 'docx';
    if (ext === 'png') return 'png';
    return 'jpg';
  }
}