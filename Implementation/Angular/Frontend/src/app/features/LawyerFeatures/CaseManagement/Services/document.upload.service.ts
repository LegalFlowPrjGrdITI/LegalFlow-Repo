import { HttpClient } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { Observable } from 'rxjs';
import { Response } from '../../../../core/models/Response/response-result';
import { environment } from '../../../../environments/environment';
import { UploadedDocument } from '../Models/upload-document.model';

@Injectable({
  providedIn: 'root',
})
export class DocumentUploadService {
  private http = inject(HttpClient);
  private readonly apiUrl = `${environment.BACK_API_URL}Document`; // Replace with your endpoint URL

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

      // Pass GUIDs matching your C# Guid properties (Ensure your model provides valid GUIDs)
      formData.append(`Files[${index}].CategoryId`, doc.category); // Add categoryId property to UploadedDocument
      formData.append(`Files[${index}].CaseId`, doc.relatedCase); // Add caseId property to UploadedDocument

      // Convert confidentiality string/boolean as required
      const isConfidential = doc.confidentialityLevel !== 'عام';
      formData.append(`Files[${index}].IsConfidential`, String(isConfidential));
    });

    return this.http.post<Response<string>>(`${this.apiUrl}/add-documents-by-lawyer`, formData);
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
