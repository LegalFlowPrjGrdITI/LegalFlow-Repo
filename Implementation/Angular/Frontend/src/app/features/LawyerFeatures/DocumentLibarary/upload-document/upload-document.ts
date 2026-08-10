import { CaseService } from '../../../cases/services/case.service';
import { LawyerCaseDTO } from './../../../cases/models/lawyer.case.dto';
import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideCircleAlert,
  lucideDownload,
  lucideEye,
  lucideFileText,
  lucidePlus,
  lucideRefreshCw,
  lucideTrash2,
  lucideUpload,
  lucideX,
} from '@ng-icons/lucide';

import { Button } from '../../../../shared/ui/button/button';
import { ToastService } from '../../../../shared/ui/toast/toast.service';
import { DocumentCategoryDTO } from '../Models/documentCategory.dto';
import { DocumentUploadService } from '../Services/document.upload.service';
import { DocumentCategoryService } from '../Services/documentCategory.service';

@Component({
  selector: 'app-document-upload',
  standalone: true,
  imports: [CommonModule, FormsModule, NgIcon, Button],
  providers: [
    provideIcons({
      lucideTrash2,
      lucideEye,
      lucideFileText,
      lucideRefreshCw,
      lucideCircleAlert,
      lucidePlus,
      lucideX,
      lucideDownload,
      lucideUpload,
    }),
  ],
  templateUrl: './upload-document.html',
  styleUrl: './upload-document.css',
})
export class DocumentUpload implements OnInit {
  docService = inject(DocumentUploadService);
  docCategoryService = inject(DocumentCategoryService);
  _casesService = inject(CaseService);
  toastService = inject(ToastService);

  isDragging = false;
  newTagInputs: { [key: string]: string } = {};

  isloadingCancel = signal(false);
  isloadingUploadAll = signal(false);

  documentCategories = signal<DocumentCategoryDTO[]>([]);
  cases = signal<LawyerCaseDTO[]>([]);

  ngOnInit() {
    this.loadDocumentCategories();
    this.loadCases();
  }

  // ----------------------------- Load Lawyer Cases -----------------------------
  loadCases() {
    this._casesService.getDashboard(1, 1000).subscribe({
      next: (response) => {
        if (response.succeeded) {
          this.cases.set(
            response.data.map((c) => ({
              id: c.id,
              title: c.title,
              clientName: c.clientName ?? '',
            }))
          );
        } else {
          console.error(response.messages);
        }
      },
      error: (error) => {
        console.error('Error loading cases:', error);
      },
    });
  }
  // ----------------------------- Load document Categories -----------------------------
  loadDocumentCategories() {
    this.docCategoryService.getAllDocumentCategory().subscribe({
      next: (response) => {
        if (response.succeeded) {
          this.documentCategories.set(response.data);
        } else {
          console.error('Failed to load document categories:', response.message);
        }
      },
      error: (error) => {
        console.error('Error loading document categories:', error);
      },
    });
  }

  // Drag and Drop Handling
  onDragOver(event: DragEvent) {
    event.preventDefault();
    this.isDragging = true;
  }

  onDragLeave(event: DragEvent) {
    event.preventDefault();
    this.isDragging = false;
  }

  onDrop(event: DragEvent) {
    event.preventDefault();
    this.isDragging = false;
    if (event.dataTransfer?.files) {
      this.docService.addFiles(event.dataTransfer.files);
    }
  }

  onFileSelect(event: Event) {
    const input = event.target as HTMLInputElement;
    if (input.files?.length) {
      this.docService.addFiles(input.files);
    }
  }

  // uploadAll() {
  //   // Client-side validation check before uploading
  //   const isInvalid = this.docService
  //     .documents()
  //     .some((doc) => !doc.title?.trim() || !doc.category || !doc.relatedCase);

  //   if (isInvalid) {
  //     this.docService.errorBanner.set('يرجى ملء جميع الحقول المطلوبة بشكل صحيح.');
  //     return;
  //   }

  //   this.isloadingUploadAll.set(true);
  //   this.docService.uploadDocumentsToApi().subscribe({
  //     next: (response) => {
  //       console.log('Upload successful:', response);
  //       this.isloadingUploadAll.set(false);
  //     },
  //     error: (err) => {
  //       this.docService.errorBanner.set('حدث خطأ أثناء رفع المستندات إلى الخادم.');
  //       console.error(err);
  //       this.isloadingUploadAll.set(false);
  //     },
  //     complete: () => {
  //       this.isloadingUploadAll.set(false);
  //     },
  //   });
  // }

  uploadAll() {
    this.isloadingUploadAll.set(true);

    this.docService.uploadDocumentsToApi().subscribe({
      next: (response) => {
        this.docService.errorBanner.set(null);
        this.docService.documents.set([]);
        this.toastService.show('تم رفع جميع المستندات بنجاح!', 'success');
      },
      error: (err) => {
        const backendMessage =
          err.error?.message ||
          (typeof err.error === 'string' ? err.error : null) ||
          'حدث خطأ أثناء رفع المستندات إلى الخادم.';

        this.docService.errorBanner.set(backendMessage);
        this.isloadingUploadAll.set(false);

        // إظهار رسالة خطأ
        const errorMsg = err.error?.message || 'حدث خطأ أثناء رفع المستندات.';
        this.toastService.show(errorMsg, 'error', 5000);
      },
      complete: () => {
        this.isloadingUploadAll.set(false);
      },
    });
  }
  cancelAll() {
    // Reset or navigate back
    console.log('Action cancelled');
  }
}
